namespace ZooShopApi.Models;

/// <summary>Товар в списке: только поля, нужные для таблицы (без остатка на складе).</summary>
public class ProductListItem
{
    /// <summary>Номер товара.</summary>
    public int Id { get; set; }

    /// <summary>Название товара.</summary>
    public string Name { get; set; } = "";

    /// <summary>Категория (группа) товара.</summary>
    public string Category { get; set; } = "";

    /// <summary>Цена за единицу, руб.</summary>
    public decimal Price { get; set; }
}
