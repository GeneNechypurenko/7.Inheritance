/*
    ======================================================================================================================================
                                         ДОМАШНЄ ЗАВДАННЯ 07 тема: успадкування, власні винятки
    ======================================================================================================================================
*/

using Shop;                                           // LoyaltyCard, GoldCard і NotEnoughBonusException — в окремих файлах

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

LoyaltyCard olena = new LoyaltyCard("Олена");
LoyaltyCard[] cards = { olena, new GoldCard("Андрій") };
foreach (LoyaltyCard card in cards)
{
    //  3. Чому для Андрія нараховується 3 %, хоча в циклі змінна card має тип LoyaltyCard?
    card.AddPurchase(12000);
    card.AddPurchase(2500);
    Console.WriteLine(card);                          // перевизначений ToString фактичного типу
}

// ===================================== РІВЕНЬ 2 =====================================

decimal orderTotal = 3000;
Console.Write($"Замовлення на {orderTotal} грн. Скільки бонусів списати? ");
if (!int.TryParse(Console.ReadLine(), out int amount))
{
    Console.WriteLine("Потрібно ввести ціле число");
}
else
{
    try
    {
        olena.Redeem(amount);
        Console.WriteLine($"Списано {amount} бонусів. До сплати: {orderTotal - amount} грн, залишок бонусів: {olena.Bonus}");
    }
    catch (NotEnoughBonusException ex)
    {
        Console.WriteLine($"{ex.Message}. Можна списати не більше {ex.Available}");
    }
    catch (ArgumentOutOfRangeException ex)            // 0 або від'ємне число
    {
        Console.WriteLine(ex.Message);
    }
}

/*
    1. Чому в Bonus set позначено protected, а не private?
    2. Навіщо в GoldCard.AddPurchase викликати base.AddPurchase(sum)?
    3. Чому для Андрія нараховується 3 %, хоча в циклі змінна card має тип LoyaltyCard?
    4. Чому Console.WriteLine(card) виводить ім'я і бонуси, а не Shop.LoyaltyCard?
    5. (Рівень 2) Навіщо у NotEnoughBonusException властивість Available, якщо кількість бонусів уже є в Message?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. 

    2. 

    3. 

    4. 

    5. 

*/
