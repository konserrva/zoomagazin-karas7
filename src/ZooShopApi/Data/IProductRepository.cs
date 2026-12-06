using ZooShopApi.Models;

namespace ZooShopApi.Data;

/// <summary>Хранилище товаров.</summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(
        int id, CancellationToken cancellationToken = default);

    Task<Product> AddAsync(
        Product product, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id, CancellationToken cancellationToken = default);

    /// <summary>Сколько всего товаров в хранилище.</summary>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>Одна страница товаров (номер страницы — с 1).</summary>
    Task<IReadOnlyList<Product>> GetPageAsync(
        int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Список различных категорий товаров.</summary>
    Task<IReadOnlyList<string>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);
}
