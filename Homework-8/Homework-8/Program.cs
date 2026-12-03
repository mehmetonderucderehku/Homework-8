using System;
using System.Text;

interface IPayable
{
    decimal Amount { get; }
    void Pay();
}

abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }
    public static decimal TotalPaid { get; protected set; }

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment? other)
    {
        if (other == null) return 1;
        return Amount.CompareTo(other.Amount);
    }
}

class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount:F2} ₺ with Credit Card.");
        TotalPaid += Amount;
    }
}

class Cash : Payment
{
    public Cash(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount:F2} ₺ in Cash.");
        TotalPaid += Amount;
    }
}

class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount:F2} ₺ using Mobile Wallet.");
        TotalPaid += Amount;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Payment[] payments = new Payment[]
        {
            new CreditCard(250.50m),
            new Cash(45.00m),
            new MobileWallet(120.75m)
        };

        Array.Sort(payments);

        foreach (Payment payment in payments)
        {
            payment.Pay();
        }

        Console.WriteLine($"Total Paid: {Payment.TotalPaid:F2} ₺");
    }
}