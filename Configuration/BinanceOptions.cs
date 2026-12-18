namespace BinanceConsoleApp.Configuration;

public sealed class BinanceOptions
{
    public string ApiKey { get; }
    public string ApiSecret { get; }

    public BinanceOptions()
    {
        ApiKey = Environment.GetEnvironmentVariable("BINANCE_API_KEY")
            ?? throw new InvalidOperationException("BINANCE_API_KEY was not found in environment variables or .env file.");

        ApiSecret = Environment.GetEnvironmentVariable("BINANCE_API_SECRET")
            ?? throw new InvalidOperationException("BINANCE_API_SECRET was not found in environment variables or .env file.");
    }
}