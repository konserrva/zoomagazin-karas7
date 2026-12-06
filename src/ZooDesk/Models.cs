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

// Ответ сервера с кодом 400: список ошибок проверки по каждому полю
public class ValidationProblem
{
    public string? Title { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
