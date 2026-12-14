namespace Shop;

// Власний виняток — нащадок Exception; назва закінчується на Exception
internal class OutOfStockException : Exception
{
    // Дані для обробника: скільки товару реально є на складі
    public int Available { get; }

    // Повідомлення передаємо в конструктор Exception — звідти його поверне властивість Message
    public OutOfStockException(string productName, int available, int requested)
        : base($"Недостатньо «{productName}» на складі: є {available}, потрібно {requested}")
    {
        this.Available = available;
    }
}
