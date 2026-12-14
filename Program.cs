using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var email = "aizhan_bexatova_gmail_com";

static bool IsNatural(string? s)
{
    if (string.IsNullOrEmpty(s))
    {
        return false;
    }

    foreach (var c in s)
    {
        if (!char.IsAsciiDigit(c))
            return false;
    }

    BigInteger number = BigInteger.Parse(s);
    return number > 0;
}

static BigInteger GetNok(BigInteger x, BigInteger y)
{
    return x / BigInteger.GreatestCommonDivisor(x, y) * y;
}

app.MapGet($"/{email}", (string? x, string? y) => {
    if (!IsNatural(x) || !IsNatural(y))
        return "NaN";

    BigInteger a = BigInteger.Parse(x!);
    BigInteger b = BigInteger.Parse(y!);

    return GetNok(a, b).ToString();
});

var port = Environment.GetEnvironmentVariable("PORT");
app.Run("http://0.0.0.0:" + port);
