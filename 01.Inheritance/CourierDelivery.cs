namespace Shop;

// Нащадок: кур'єрська доставка — це та сама доставка, тільки до дверей
internal class CourierDelivery : Delivery
{
    public string Address { get; }

    // base(city) викликає конструктор Delivery — він виконується раніше за тіло цього конструктора
    public CourierDelivery(string city, string address) : base(city)
    {
        this.Address = address;
    }

    // Тариф відділення (base.GetCost) + доплата кур'єру
    public override decimal GetCost(decimal orderTotal) => base.GetCost(orderTotal) + 120;

    public override string ToString() => $"Кур'єр, {this.City}, {this.Address}";
}
