using System.ComponentModel.DataAnnotations;

namespace ZooShopApi.Models;

/// <summary>Данные для добавления нового товара.</summary>
public class CreateProductRequest
{
    /// <summary>Название товара (от 2 до 100 символов, должно быть уникальным).</summary>
    /// <example>Игрушка для кошек</example>
    [Required(ErrorMessage = "Укажите название товара")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Название — от 2 до 100 символов")]
    public string Name { get; set; } = "";

    /// <summary>Категория (группа) товара в каталоге.</summary>
    /// <example>Игрушки</example>
    [Required(ErrorMessage = "Укажите категорию")]
    public string Category { get; set; } = "";

    /// <summary>Цена за единицу, руб. (от 1 до 1 000 000).</summary>
    /// <example>250</example>
    [Range(1, 1_000_000, ErrorMessage = "Цена — от 1 до 1 000 000")]
    public decimal Price { get; set; }

    /// <summary>Остаток на складе, шт. (от 0 до 100 000).</summary>
    /// <example>30</example>
    [Range(0, 100_000, ErrorMessage = "Остаток на складе — от 0 до 100 000")]
    public int Stock { get; set; }
}
