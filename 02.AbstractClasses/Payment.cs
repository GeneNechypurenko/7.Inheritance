namespace Shop;

// Абстрактний клас: «просто оплати» не буває — лише оплата карткою, накладений платіж тощо
internal abstract class Payment
{
    public decimal Amount { get; }

    // Конструктор абстрактного класу викликають лише нащадки через base(...), тому protected
    protected Payment(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума має бути більшою за 0");
        }
        this.Amount = amount;
    }

    // Абстрактний метод: без тіла, кожен нащадок зобов'язаний його перевизначити
    public abstract decimal GetFee();

    // Звичайний метод абстрактного класу: однаковий для всіх, але викликає GetFee() конкретного нащадка
    public decimal GetTotal() => this.Amount + this.GetFee();
}
