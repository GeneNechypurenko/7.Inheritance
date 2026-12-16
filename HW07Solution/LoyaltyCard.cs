namespace Shop;

// Рівень 1 (Redeem — рівень 2)
internal class LoyaltyCard
{
    public string Owner { get; }

    //  1. Чому в Bonus set позначено protected, а не private?
    public decimal Bonus { get; protected set; }

    public LoyaltyCard(string owner)
    {
        this.Owner = owner;
    }

    public virtual void AddPurchase(decimal sum)
    {
        this.Bonus += sum / 100;                      // 1 %
    }

    //  4. Чому Console.WriteLine(card) виводить ім'я і бонуси, а не Shop.LoyaltyCard?
    public override string ToString() => $"{this.Owner}: {this.Bonus} бонусів";

    // Рівень 2
    public void Redeem(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Кількість бонусів має бути більшою за 0");
        }
        if (amount > this.Bonus)
        {
            throw new NotEnoughBonusException(this.Bonus, amount);
        }
        this.Bonus -= amount;
    }
}
