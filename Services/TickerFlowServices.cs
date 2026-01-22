using System.Net.Http.Json;
using TickerFlow.Models;

namespace TickerFlow.Services;

public class TickerFlowService
{
    private readonly HttpClient _httpClient;

    public TickerFlowService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<TickerFlowResult?> GetTickerFlowDataAsync(string symbol)
    {
        try
        {
            var url = $"https://brapi.dev/api/quote/{symbol}";

            var response = await _httpClient.GetFromJsonAsync<TickerFlowResponse>(url);
            
            return response?.Results?.FirstOrDefault();
        }
        catch (HttpRequestException httpEx)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"[ERRO DE REDE] Falha ao conectar na API: {httpEx.Message}");
            Console.ResetColor();
            return null;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"[ERRO CRÍTICO] Algo deu errado: {ex.Message}");
            Console.ResetColor();
            return null;
        }
    }
}