namespace Esquilo.SharedKernel.UnitTests;

public sealed class MoneyTests
{
    [Fact]
    public void Add_SameCurrency_ReturnsSum()
    {
        var first = Money.Of(10.50m, Currency.Brl);
        var second = Money.Of(4.25m, Currency.Brl);

        var result = first.Add(second);

        result.Should().Be(Money.Of(14.75m, Currency.Brl));
    }
}
