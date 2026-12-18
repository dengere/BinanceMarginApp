
using DotNetEnv;
using BinanceConsoleApp.Configuration;

Env.Load();

var binanceOptions = new BinanceOptions();
Console.WriteLine($"API Key yüklendi: {binanceOptions.ApiKey[..4]}****");