using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using System;
using System.Threading.Tasks;

public class EmailSender : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var mailPassword = Environment.GetEnvironmentVariable("GMAIL_PASSWORD") ?? "ianpzjcuzlytykzs";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Moja Biblioteka", "mojabibliotekacyfrowa@gmail.com"));
        message.To.Add(new MailboxAddress("", email));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
        message.Body = bodyBuilder.ToMessageBody();

        // Używamy SmtpClient z biblioteki MailKit
        using var client = new SmtpClient();

        // Twardy limit 10 sekund - aplikacja już nigdy nie zawiesi się w nieskończoność
        client.Timeout = 10000;

        try
        {
            // Port 465 z wymuszonym SSL świetnie omija blokady w chmurze
            await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync("mojabibliotekacyfrowa@gmail.com", mailPassword);
            await client.SendAsync(message);
        }
        catch (Exception ex)
        {
            // Błąd wyląduje w logach, ale użytkownik nie dostanie błędu 500
            Console.WriteLine($"Błąd wysyłania emaila: {ex.Message}");
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}