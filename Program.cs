using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/shekhrozbek9100_gmail_com", (string? x, string? y) =>
{
    if (!BigInteger.TryParse(x, out var a) ||
        !BigInteger.TryParse(y, out var b) ||
        a <= 0 || b <= 0)
    {
        return Results.Text("NaN");
    }

    var gcd = BigInteger.GreatestCommonDivisor(a, b);
    var lcm = a / gcd * b;

    return Results.Text(lcm.ToString());
});

app.Run();