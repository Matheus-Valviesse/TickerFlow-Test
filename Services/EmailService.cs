using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TickerFlowEmail.Models;

namespace TickerFlowEmail.Services;

public class EmailService
{
    private readonly EmailConfig _config;

    public EmailService(EmailConfig config)
    {
        _config = config;
    }

    public void SendAlert(string symbol, decimal price, string action)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_config.SenderName, _config.SenderEmail));
            message.To.Add(new MailboxAddress("Investidor", _config.RecipientEmail));
            
            message.Subject = $"ALERTA DE {action}: {symbol}";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = $"O ativo {symbol} atingiu R$ {price}.\nRecomendação: {action} agora!";
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.Connect(_config.SmtpServer, _config.SmtpPort, SecureSocketOptions.StartTls);
                client.Authenticate(_config.SenderEmail, _config.Password);
                client.Send(message);
                client.Disconnect(true);
            }
            
            Console.WriteLine($"[EMAIL] Enviado com sucesso para {_config.RecipientEmail}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EMAIL ERRO] Falha ao enviar: {ex.Message}");
        }
    }
}