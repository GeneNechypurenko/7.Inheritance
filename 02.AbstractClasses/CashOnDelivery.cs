namespace Shop;

internal sealed class CashOnDelivery : Payment
{
    public CashOnDelivery(decimal amount) : base(amount)
    {
    }

    public override decimal GetFee() => 20 + this.Amount * 2 / 100;   // накладений платіж: 20 грн + 2 % від суми

    public override string ToString() => "Накладений платіж";
}
