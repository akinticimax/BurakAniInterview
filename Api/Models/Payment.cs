namespace Api.Models;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public decimal Amount { get; set; }
    public int Status { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string CardNumber { get; set; }

    public void MaskSensitiveData()
    {
        var maskedCardNumber = new string(CardNumber.Substring(0, 6) + ('*', CardNumber.Length - 4) + CardNumber.Substring(CardNumber.Length - 4));

        CardNumber = maskedCardNumber;
    }
}

