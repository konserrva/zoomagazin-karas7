using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZooShopApi.Data;
using ZooShopApi.Models;

namespace ZooShopApi.Controllers;

/// <summary>Работа с товарами зоомагазина «Карась».</summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository repository,
        ILogger<ProductsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET /api/products
    /// <summary>Возвращает список всех товаров.</summary>
    /// <response code="200">Список товаров (может быть пустым).</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(
        CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    // GET /api/products/2
    /// <summary>Возвращает товар по номеру.</summary>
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
        return deleted ? NoContent() : NotFound();
    }
}
