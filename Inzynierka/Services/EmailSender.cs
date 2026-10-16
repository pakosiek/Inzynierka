using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

// Implementuje wysyłanie wiadomości e-mail przez zewnętrzne API Brevo.
public class EmailSender : IEmailSender
{
    private static readonly HttpClient client = new HttpClient();

    // Buduje osobne dla każdego wywołania żądanie e-mail i wysyła je do odbiorcy przez API Brevo.
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Pobieramy klucz API Brevo ze zmiennych środowiskowych Rendera
        var apiKey = Environment.GetEnvironmentVariable("BREVO_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Brak konfiguracji BREVO_API_KEY.");
        }

        var url = "https://api.brevo.com/v3/smtp/email";

        // Tworzymy strukturę żądania wymaganą przez API Brevo
        var payload = new
        {
            sender = new { name = "Moja Biblioteka", email = "mojabibliotekacyfrowa@gmail.com" }, // Adres nadawcy musi być zweryfikowany w Brevo.
            to = new[] { new { email = email } },
            subject = subject,
            htmlContent = htmlMessage
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        request.Headers.Add("api-key", apiKey);

        using var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorResponse = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Brevo nie wysłało wiadomości (HTTP {(int)response.StatusCode}): {errorResponse}");
        }
    }
}
