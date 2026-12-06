using ZooShopApi.Models;

namespace ZooShopApi.Data;

/// <summary>Хранилище товаров в памяти (до подключения базы данных).</summary>
public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _items = new()
    {
        new() { Id = 1, Name = "Сухой корм для собак «Pro Dog» 15 кг",
                Category = "Корма", Price = 3490m, Stock = 24 },
        new() { Id = 2, Name = "Наполнитель для кошачьего туалета 10 л",
                Category = "Гигиена", Price = 650m, Stock = 40 },
        new() { Id = 3, Name = "Поводок-рулетка 5 м",
                Category = "Аксессуары", Price = 890m, Stock = 15 },
    };

    // Второй индекс: поиск по номеру без перебора списка (практическая работа №7)
    private readonly Dictionary<int, Product> _byId = new();

    // Сколько тестовых товаров добавить для замеров (практическая работа №7)
    private const int SeedCount = 10_000;

    private static readonly string[] Categories =
    {
        "Корма", "Гигиена", "Аксессуары", "Игрушки",
        "Лежанки", "Аквариумистика", "Ветеринария", "Клетки и переноски",
    };

    private readonly object _sync = new();
    private int _nextId = 4;

    public InMemoryProductRepository()
    {
        for (int i = 1; i <= SeedCount; i++)
        {
            _items.Add(new Product
            {
                Id = _nextId++,
                Name = $"Тестовый товар {i:D5}",
                Category = Categories[i % Categories.Length],
                Price = 100 + (i * 37) % 5000,
                Stock = (i * 13) % 200,
            });
        }

        // Словарь строится один раз после заполнения списка
        foreach (Product item in _items)
            _byId[item.Id] = item;
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            IReadOnlyList<Product> copy = _items.ToList();
            return Task.FromResult(copy);
        }
    }

    public Task<Product?> GetByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(
                _byId.TryGetValue(id, out Product? item) ? item : null);
        }
    }

    public Task<Product> AddAsync(
        Product product, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            product.Id = _nextId++;
            _items.Add(product);
            _byId[product.Id] = product;   // поддерживаем словарь
            return Task.FromResult(product);
        }
    }

    public Task<bool> DeleteAsync(
        int id, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            int removed = _items.RemoveAll(p => p.Id == id);
            _byId.Remove(id);   // поддерживаем словарь
            return Task.FromResult(removed > 0);
        }
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_items.Count);
        }
    }

    public Task<IReadOnlyList<Product>> GetPageAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            // Сортировка обязательна: без неё страницы «перемешиваются»
            IReadOnlyList<Product> items = _items
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return Task.FromResult(items);
        }
    }

    public Task<IReadOnlyList<string>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            IReadOnlyList<string> categories = _items
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            return Task.FromResult(categories);
        }
    }
}
