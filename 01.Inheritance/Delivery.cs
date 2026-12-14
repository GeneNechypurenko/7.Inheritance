namespace Shop;

// Базовий клас: доставка у відділення пошти
internal class Delivery
{
    public string City { get; }

    public Delivery(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("Місто не може бути порожнім", nameof(city));
        }
        this.City = city;
    }

    // virtual — нащадок може перевизначити метод; без virtual перевизначити не вийде
    public virtual decimal GetCost(decimal orderTotal) => orderTotal >= 2000 ? 0 : 80;

    // ToString — віртуальний метод класу object, тому тут override
    public override string ToString() => $"Відділення пошти, {this.City}";
}
