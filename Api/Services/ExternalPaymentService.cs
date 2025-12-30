using Api.Services.Interfaces;
using System.Text;

namespace Api.Services;

public class ExternalPaymentService : IExternalPaymentService
{
    public async Task<string> ProcessPaymentAsync(decimal amount, string cardNumber)
    {
        var client = new HttpClient(); //TODO: Typed Client olacak.
        client.Timeout = TimeSpan.FromSeconds(30);
        
        var payload = $"{{\"amount\":{amount},\"card\":\"{cardNumber}\"}}";
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        
        var response = await client.PostAsync("https://payment-gateway.example.com/api/process", content);

        var result = await response.Content.ReadAsStringAsync();
        
        return result;
    }

}

