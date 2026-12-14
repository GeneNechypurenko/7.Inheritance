namespace Shop;

internal class Product
{
    public string Name { get; }
    public int Stock { get; private set; }

    public Product(string name, int stock)
    {
        this.Name = name;
        this.Stock = stock;
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за 0");   // стандартний виняток підходить
        }
        if (quantity > this.Stock)
        {
            throw new OutOfStockException(this.Name, this.Stock, quantity);   // ситуація магазину — власний виняток
        }
        this.Stock -= quantity;
    }
}
