namespace Shop;

// Рівень 1
internal class GoldCard : LoyaltyCard
{
    public GoldCard(string owner) : base(owner)
    {
    }

    public override void AddPurchase(decimal sum)
    {
        //  2. Навіщо в GoldCard.AddPurchase викликати base.AddPurchase(sum)?
        base.AddPurchase(sum);                        // 1 % — як у звичайної картки
        this.Bonus += sum * 2 / 100;                  // + 2 %; set — protected, тому нащадок може змінювати Bonus
    }

    public override string ToString() => $"{base.ToString()} (золота картка)";
}
