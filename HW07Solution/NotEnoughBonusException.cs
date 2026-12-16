namespace Shop;

// Рівень 2
internal class NotEnoughBonusException : Exception
{
    //  5. (Рівень 2) Навіщо у NotEnoughBonusException властивість Available, якщо кількість бонусів уже є в Message?
    public decimal Available { get; }

    public NotEnoughBonusException(decimal available, decimal requested)
        : base($"Недостатньо бонусів: є {available}, потрібно {requested}")
    {
        this.Available = available;
    }
}
