using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public class EmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Pobiera hasło ze zmiennych środowiskowych (na Renderze). 
        // Jeśli go nie znajdzie (np. testujesz lokalnie), użyje hasła po prawej stronie.
        var mailPassword = Environment.GetEnvironmentVariable("GMAIL_PASSWORD") ?? "ianpzjcuzlytykzs";

        var client = new SmtpClient("smtp.gmail.com", 587)
        {
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential("mojabibliotekacyfrowa@gmail.com", mailPassword),
            EnableSsl = true
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress("mojabibliotekacyfrowa@gmail.com", "Moja Biblioteka"),
            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };
        mailMessage.To.Add(email);

        return client.SendMailAsync(mailMessage);
    }
}