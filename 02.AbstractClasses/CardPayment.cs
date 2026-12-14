namespace Shop;

// sealed — від цього класу успадкувати не можна
internal sealed class CardPayment : Payment
{
    public CardPayment(decimal amount) : base(amount)
    {
    }

    public override decimal GetFee() => 0;            // оплата карткою на сайті — без комісії для покупця

    public override string ToString() => "Картка";
}
