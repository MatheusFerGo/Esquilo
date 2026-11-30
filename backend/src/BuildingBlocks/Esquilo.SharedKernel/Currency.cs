namespace Esquilo.SharedKernel;

public sealed record Currency
{
    private Currency(string code) => Code = code;

    public string Code { get; }

    public static Currency Brl { get;} = new("BRL");
}
