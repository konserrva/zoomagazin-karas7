namespace ZooShopApi.Models;

/// <summary>Одна страница списка и сведения о нём.</summary>
/// <typeparam name="T">Тип записей на странице.</typeparam>
public class PagedResult<T>
{
    /// <summary>Записи текущей страницы.</summary>
    public List<T> Items { get; set; } = new();

    /// <summary>Сколько всего записей в хранилище.</summary>
    public int Total { get; set; }

    /// <summary>Номер текущей страницы (с 1).</summary>
    public int Page { get; set; }

    /// <summary>Размер страницы.</summary>
    public int PageSize { get; set; }
}
