using System.Text.Json.Serialization;

namespace TickerFlow.Models;

public class TickerFlowResponse
{
    [JsonPropertyName("results")]
    public List<TickerFlowResult>? Results { get; set; }
}

public class TickerFlowResult
{
    [JsonPropertyName("symbol")]
    public string? Symbol { get; set; }

    [JsonPropertyName("regularMarketPrice")]
    public decimal Price { get; set; }

    [JsonPropertyName("regularMarketTime")]
    public DateTime Date { get; set; }
}