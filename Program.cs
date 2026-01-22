using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using TickerFlow.Services; 
using TickerFlow.UI;
using TickerFlowEmail.Services;
using TickerFlowEmail.Models;

var checkInterval = TimeSpan.FromMinutes(4);

if (args.Length < 3)
{
    Console.WriteLine("Use: dotnet run <ATIVO> <VENDA> <COMPRA>");
    return;
}

string symbol = args[0].ToUpper();
decimal targetSale = decimal.Parse(args[1], CultureInfo.InvariantCulture);
decimal targetAcquire = decimal.Parse(args[2], CultureInfo.InvariantCulture);

var config = new ConfigurationBuilder()
  .SetBasePath(Directory.GetCurrentDirectory())
  .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
  .Build();

var emailConfig = config.GetSection("EmailSettings").Get<EmailConfig>();

if (emailConfig == null)
{
    Console.WriteLine("Erro: Configuração de email não encontrada no appsettings.json");
    return;
}

TickerFlowUI.StartTable(symbol, targetSale, targetAcquire);

var tickerFlowService = new TickerFlowService();
var emailService = new EmailService(emailConfig);

Console.WriteLine($"--- Monitorando {symbol} ---");
Console.WriteLine($"Venda se > {targetSale} | Compra se < {targetAcquire}");
Console.WriteLine("--------------------------------------------------");

while (true)
{
    var stopwatch = Stopwatch.StartNew();

    var data = await tickerFlowService.GetTickerFlowDataAsync(symbol);

    if (data != null)
    {
        string currentAction = "HOLD";

        if (data.Price > targetSale) 
            currentAction = "VENDER";

        else if (data.Price < targetAcquire) 
            currentAction = "COMPRAR";

        if (currentAction != "HOLD" )
        {
            Console.WriteLine($"Status mudou para {currentAction}. Enviando email...");
            emailService.SendAlert(symbol, data.Price, currentAction);
        }
        
        TickerFlowUI.InsertyLine(data, currentAction);
    }
    else
    {
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} | Erro ao obter dados.");
    }

    var delayTime = checkInterval - stopwatch.Elapsed;
    if (delayTime > TimeSpan.Zero) delayTime = TimeSpan.Zero;
    await Task.Delay(delayTime);
}