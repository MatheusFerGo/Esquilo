namespace Esquilo.SharedKernel;

public sealed record Money
{
    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

    public static Money Of(decimal amount, Currency currency) => new(amount, currency);

    public Money Add(Money other) => new(Amount + other.Amount, Currency);
}
