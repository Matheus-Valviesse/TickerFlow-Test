using System.Text.Json;
using TickerFlow.Events;

namespace TickerFlow.Data;

public class EventStoreRepository
{
    private readonly EventStoreDbContext _context;

    public EventStoreRepository(EventStoreDbContext context)
    {
        _context = context;
    }

    public async Task AppendEventAsync(string aggregateId, IEvent @event)
    {

        var storedEvent = new StoredEvent
        {
            Id = Guid.NewGuid(),
            AggregateId = aggregateId, 
            EventType = @event.GetType().Name, 
            Data = JsonSerializer.Serialize(@event, @event.GetType()), 
            Timestamp = @event.OccurredOn
        };

        _context.Eventos.Add(storedEvent);
        await _context.SaveChangesAsync();
    }

    public List<IEvent> GetEvents(string aggregateId)
    {
        var storedEvents = _context.Eventos
            .Where(e => e.AggregateId == aggregateId)
            .OrderBy(e => e.Timestamp)
            .ToList();

        var history = new List<IEvent>();

      
        foreach (var se in storedEvents)
        {
   
            IEvent? deserializedEvent = se.EventType switch
            {
                nameof(MonitoringStartedEvent) => JsonSerializer.Deserialize<MonitoringStartedEvent>(se.Data),
                nameof(PriceReadEvent) => JsonSerializer.Deserialize<PriceReadEvent>(se.Data),
                nameof(EmailAlertSentEvent) => JsonSerializer.Deserialize<EmailAlertSentEvent>(se.Data),
                _ => null 
            };

            if (deserializedEvent != null)
            {
                history.Add(deserializedEvent);
            }
        }

        return history;
    }
}