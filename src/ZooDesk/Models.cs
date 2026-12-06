namespace ZooDesk;

// Товар: те же свойства, что у класса Product на сервере
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

// Товар в списке: только поля, которые нужны для таблицы (без остатка)
public class ProductListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
}

// Одна страница списка: записи + общее количество
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

// Ответ сервера с кодом 400: список ошибок проверки по каждому полю
public class ValidationProblem
{
    public string? Title { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
