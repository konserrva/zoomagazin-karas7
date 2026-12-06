namespace ZooShopApi.Models;

/// <summary>Товар зоомагазина.</summary>
public class Product
{
    /// <summary>Номер товара (назначает сервер).</summary>
    public int Id { get; set; }

    /// <summary>Название товара.</summary>
    public string Name { get; set; } = "";

    /// <summary>Категория (группа) товара.</summary>
    public string Category { get; set; } = "";

    /// <summary>Цена за единицу, руб.</summary>
    public decimal Price { get; set; }

    /// <summary>Остаток на складе, шт.</summary>
    public int Stock { get; set; }
}
