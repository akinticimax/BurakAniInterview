namespace Api.Services.Interfaces
{
    public interface IExternalPaymentService
    {
        Task<string> ProcessPaymentAsync(decimal amount, string cardNumber);
    }
}
