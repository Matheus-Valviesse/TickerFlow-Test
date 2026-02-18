namespace TickerFlow.Events;

public interface IEvent 
{
    DateTime OccurredOn { get; }
}

public record MonitoringStartedEvent(
    string Symbol, 
    decimal TargetSale, 
    decimal TargetAcquire, 
    DateTime OccurredOn) : IEvent;

public record PriceReadEvent(
    string Symbol, 
    decimal CurrentPrice, 
    string RecommendedAction, 
    DateTime OccurredOn) : IEvent;

public record EmailAlertSentEvent(
    string Symbol, 
    string SuggestedAction, 
    decimal PriceAtMoment,
    string RecipientEmail,
    DateTime OccurredOn) : IEvent;