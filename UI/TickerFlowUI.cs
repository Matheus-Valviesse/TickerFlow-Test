using Spectre.Console; 
using TickerFlow.Models;

namespace TickerFlow.UI;

public class TickerFlowUI
{
      private static Table _table = new Table();

    public static void StartTable(string asset, decimal targetSale, decimal targetAcquire)
    {
        
        AnsiConsole.Clear();
        AnsiConsole.Write(new FigletText(asset).Color(Color.Cyan1));
        
        AnsiConsole.MarkupLine($"[bold]Monitorando:[/] [yellow]{asset}[/]");
        AnsiConsole.MarkupLine($"[bold]Alvo Venda:[/]  [green]R$ {targetSale}[/]");
        AnsiConsole.MarkupLine($"[bold]Alvo Compra:[/] [red]R$ {targetAcquire}[/]");
        AnsiConsole.WriteLine(); 

        
        _table.Border(TableBorder.Rounded);
        _table.AddColumn("Time");
        _table.AddColumn("Asset");
        _table.AddColumn("Price");
        _table.AddColumn("Reference");
    }

    public static void InsertyLine(TickerFlowResult data, string reference)
    {
        
        string colorPrice = "white";
        string colorRec = "grey";

        if (reference == "COMPRAR") 
        {
            colorPrice = "green"; 
            colorRec = "bold green invert"; 
        }
        else if (reference == "VENDER") 
        {
            colorPrice = "red"; 
            colorRec = "bold red invert"; 
        }
        
        _table.AddRow(
            DateTime.Now.ToString("HH:mm:ss"),
            $"[bold]{data.Symbol}[/]",
            $"[{colorPrice}]R$ {data.Price}[/]",
            $"[{colorRec}] {reference} [/]"
        );

        AnsiConsole.Clear(); 
        
        AnsiConsole.Write(_table);
    }
}
