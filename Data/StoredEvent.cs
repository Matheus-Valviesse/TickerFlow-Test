namespace TickerFlow.Data;

public class StoredEvent
{
    public Guid Id { get; set; } 

    public string AggregateId { get; set; } = string.Empty;

    public string EventType { get; set; } = string.Empty;

    public string Data { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}
