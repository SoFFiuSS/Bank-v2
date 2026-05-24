class BankCard
{
    public string CardNumber { get; private set; }
    public decimal Balance { get; private set; }

    public BankCard(string cardNumber, decimal startBalance)
    {
        CardNumber = cardNumber;
        Balance = startBalance;
    }

    public void AddMoney(decimal money)
    {
        if (money > 0)
        {
            Balance += money;
            Console.WriteLine($"Add balance to {CardNumber} with {money} $");
        }
    }

    public void RemoveMoney(decimal money)
    {
        decimal amountToWithdraw = Math.Abs(money);

        if (amountToWithdraw == 0)
        {
            Console.WriteLine("Сумма для снятия должна быть больше нуля.");
            return;
        }
        if (Balance >= amountToWithdraw)
        {
            Balance -= amountToWithdraw;
            Console.WriteLine($"Remove {amountToWithdraw} $ from {CardNumber}");
        }
        else
        {
            Console.WriteLine($"Error: Not enough balance on {CardNumber}. Current balance: {Balance} $");
        }
    }

    public void RandomNumberCard()
    {
        Random random = new Random();
        int part1 = random.Next(100, 1000);
        int part2 = random.Next(100, 1000);
        CardNumber = $"{part1}-{part2}";
        Console.WriteLine($"\n[System] New card number generated: {CardNumber}");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Card Number: {CardNumber}");
        Console.WriteLine($"Balance: {Balance} $");
        Console.WriteLine(new string('-', 20)); 
    }
}

class Program
{
    static void Main(string[] args)
    {
        BankCard card1 = new BankCard("123-456", 100);
        card1.ShowInfo();

        card1.AddMoney(50);
        card1.ShowInfo();

        card1.RemoveMoney(-150);
        card1.ShowInfo();

        card1.RandomNumberCard();
        card1.ShowInfo();
    }
}