using TickerFlow.Events;

namespace TickerFlow.Domain;

public class TickerMonitor
{
    // O estado atual do nosso monitoramento
    public string Symbol { get; private set; } = string.Empty;
    public decimal CurrentPrice { get; private set; }
    public decimal TargetSale { get; private set; }
    public decimal TargetAcquire { get; private set; }
    public string LastAction { get; private set; } = "HOLD";
    public DateTime LastUpdated { get; private set; }

    // --------------------------------------------------------
    // A MÁQUINA DO TEMPO (Rehydrate)
    // --------------------------------------------------------
    // Esse método recebe a lista de todos os eventos que aconteceram no passado
    // e vai aplicando um por um para reconstruir o estado atual.
    public void Rehydrate(IEnumerable<IEvent> history)
    {
        foreach (var @event in history)
        {
            Apply(@event);
        }
    }

    // --------------------------------------------------------
    // O MOTOR DA MÁQUINA (Apply)
    // --------------------------------------------------------
    // Aqui dizemos como cada evento específico altera o estado da classe.
    private void Apply(IEvent @event)
    {
        // O C# tem esse switch moderno (Pattern Matching) que é perfeito para Event Sourcing
        switch (@event)
        {
            // Se o evento foi "O monitoramento começou"...
            case MonitoringStartedEvent started:
                Symbol = started.Symbol;
                TargetSale = started.TargetSale;
                TargetAcquire = started.TargetAcquire;
                LastUpdated = started.OccurredOn;
                break;

            // Se o evento foi "Um novo preço foi lido"...
            case PriceReadEvent priceRead:
                CurrentPrice = priceRead.CurrentPrice;
                LastAction = priceRead.RecommendedAction;
                LastUpdated = priceRead.OccurredOn;
                break;

            // Se o evento foi "O email de alerta foi enviado"...
            case EmailAlertSentEvent emailSent:
                // Aqui nós poderíamos marcar uma flag tipo "EmailJaEnviadoHoje = true"
                // para não ficar fazendo spam na caixa de entrada do usuário!
                LastUpdated = emailSent.OccurredOn;
                break;
        }
    }
}