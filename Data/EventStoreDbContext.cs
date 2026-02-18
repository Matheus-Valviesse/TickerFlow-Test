using Microsoft.EntityFrameworkCore;

namespace TickerFlow.Data;

public class EventStoreDbContext : DbContext
{
    public DbSet<StoredEvent> Eventos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=tickerflow_events.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StoredEvent>().HasKey(e => e.Id);
        modelBuilder.Entity<StoredEvent>().HasIndex(e => e.AggregateId); 
    }
}