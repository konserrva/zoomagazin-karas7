using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ZooShopApi.Data;
using ZooShopApi.Models;

namespace ZooShopApi.Controllers;

/// <summary>Работа с товарами зоомагазина «Карась».</summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private const int MaxPageSize = 200;
    private const string CategoriesCacheKey = "categories";

    private readonly IProductRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository repository,
        IMemoryCache cache,
        ILogger<ProductsController> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    // GET /api/products?page=2&pageSize=50
    /// <summary>Возвращает одну страницу списка товаров.</summary>
    /// <remarks>
    /// Товары отсортированы по названию. В списке нет остатка на складе:
    /// его можно узнать в карточке товара (запрос по номеру).
    /// Размер страницы ограничен 200 записями.
    /// </remarks>
    /// <param name="page">Номер страницы, начиная с 1.</param>
    /// <param name="pageSize">Размер страницы (от 1 до 200).</param>
    /// <response code="200">Страница товаров и общее количество записей.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductListItem>>> GetAll(
        int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        int total = await _repository.CountAsync(cancellationToken);
        IReadOnlyList<Product> items =
            await _repository.GetPageAsync(page, pageSize, cancellationToken);

        var result = new PagedResult<ProductListItem>
        {
            Items = items.Select(p => new ProductListItem
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
            }).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize,
        };
        return Ok(result);
    }

    // GET /api/products/categories
    /// <summary>Возвращает список категорий товаров.</summary>
    /// <remarks>Результат кэшируется на 10 минут.</remarks>
    /// <response code="200">Список категорий.</response>
    [HttpGet("categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCategories(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<string>? categories =
            await _cache.GetOrCreateAsync(CategoriesCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                _logger.LogInformation(
                    "Категории читаются из хранилища (в кэше их не было)");
                return await _repository.GetCategoriesAsync(cancellationToken);
            });

        return Ok(categories);
    }

    // POST /api/products/reset-cache
    /// <summary>Сбрасывает кэш списка категорий.</summary>
    /// <response code="204">Кэш сброшен.</response>
    [HttpPost("reset-cache")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult ResetCache()
    {
        _cache.Remove(CategoriesCacheKey);
        _logger.LogInformation("Кэш категорий сброшен");
        return NoContent();
    }

    // GET /api/products/2
    /// <summary>Возвращает товар по номеру (полная карточка, с остатком).</summary>
    /// <param name="id">Номер товара.</param>
    /// <response code="200">Товар найден.</response>
    /// <response code="404">Товара с таким номером нет.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Product>> GetById(
        int id, CancellationToken cancellationToken)
    {
        // Замер времени поиска по номеру (практическая работа №7)
        var timer = Stopwatch.StartNew();
        Product? item =
            await _repository.GetByIdAsync(id, cancellationToken);
        timer.Stop();
        _logger.LogInformation(
            "Замер: поиск товара {ProductId} занял {Ms:F4} мс",
            id, timer.Elapsed.TotalMilliseconds);

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST /api/products
    /// <summary>Добавляет новый товар.</summary>
    /// <remarks>
    /// Номер (id) назначает сервер. Название и категория обязательны,
    /// цена — от 1 до 1 000 000 руб., остаток — от 0 до 100 000 шт.
    /// Название товара должно быть уникальным.
    /// </remarks>
    /// <param name="request">Данные нового товара.</param>
    /// <response code="201">Добавлено; в ответе — новая запись.</response>
    /// <response code="400">Данные не прошли проверку.</response>
    /// <response code="409">Товар с таким названием уже есть.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Product>> Create(
        CreateProductRequest request, CancellationToken cancellationToken)
    {
        // Бизнес-правило: название товара должно быть уникальным -> 409.
        // Проверяем до сохранения.
        IReadOnlyList<Product> all =
            await _repository.GetAllAsync(cancellationToken);
        bool nameExists = all.Any(p => string.Equals(
            p.Name.Trim(), request.Name.Trim(),
            StringComparison.OrdinalIgnoreCase));
        if (nameExists)
            return Conflict($"Товар с названием «{request.Name}» уже есть");

        var product = new Product
        {
            Name = request.Name,
            Category = request.Category,
            Price = request.Price,
            Stock = request.Stock,
        };

        Product created =
            await _repository.AddAsync(product, cancellationToken);
        _cache.Remove(CategoriesCacheKey);   // категории могли измениться
        _logger.LogInformation("Добавлен товар {ProductId}", created.Id);

        return CreatedAtAction(
            nameof(GetById), new { id = created.Id }, created);
    }

    // DELETE /api/products/2
    /// <summary>Удаляет товар по номеру.</summary>
    /// <param name="id">Номер товара.</param>
    /// <response code="204">Товар удалён.</response>
    /// <response code="404">Товара с таким номером нет.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id, CancellationToken cancellationToken)
    {
        bool deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (deleted)
            _cache.Remove(CategoriesCacheKey);   // категории могли измениться
        return deleted ? NoContent() : NotFound();
    }
}
