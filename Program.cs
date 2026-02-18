using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using TickerFlow.Services; 
using TickerFlow.UI;
using TickerFlowEmail.Services;
using TickerFlowEmail.Models;

using TickerFlow.Data;
using TickerFlow.Domain;
using TickerFlow.Events;

var checkInterval = TimeSpan.FromMinutes(1);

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


using var dbContext = new EventStoreDbContext();
dbContext.Database.EnsureCreated(); 
var repository = new EventStoreRepository(dbContext);

var startEvent = new MonitoringStartedEvent(symbol, targetSale, targetAcquire, DateTime.Now);
await repository.AppendEventAsync(symbol, startEvent);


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
        // 1. Descobre a ação baseada nos alvos
        string recommendedAction = "HOLD";
        if (data.Price > targetSale) recommendedAction = "VENDER";
        else if (data.Price < targetAcquire) recommendedAction = "COMPRAR";

        // 2. EVENT STORE: Salva o preço lido no SQLite
        var priceEvent = new PriceReadEvent(symbol, data.Price, recommendedAction, DateTime.Now);
        await repository.AppendEventAsync(symbol, priceEvent);

        // 3. A MÁQUINA DO TEMPO: Puxa o histórico e reconstrói o estado
        var history = repository.GetEvents(symbol);
        var monitor = new TickerMonitor();
        monitor.Rehydrate(history);

        // 4. A decisão agora é baseada no estado reconstruído (monitor)
        if (monitor.LastAction != "HOLD")
        {
            Console.WriteLine($"Status mudou para {monitor.LastAction}. Enviando email...");
            emailService.SendAlert(symbol, monitor.CurrentPrice, monitor.LastAction);

            // 5. EVENT STORE: Como mandou e-mail, salva isso na história também!
            var emailEvent = new EmailAlertSentEvent(symbol, monitor.LastAction, monitor.CurrentPrice, emailConfig.RecipientEmail, DateTime.Now);
            await repository.AppendEventAsync(symbol, emailEvent);
        }
        
        TickerFlowUI.InsertyLine(data, monitor.LastAction);
    }
    else
    {
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} | Erro ao obter dados.");
    }

    // A CORREÇÃO DA MATEMÁTICA ESTÁ AQUI:
    var delayTime = checkInterval - stopwatch.Elapsed;
    if (delayTime < TimeSpan.Zero) // Se for MENOR que zero, a gente zera para não dar erro.
    {
        delayTime = TimeSpan.Zero;
    } 
    await Task.Delay(delayTime);
}