namespace Api.Services;

public class DiscountService
{
    public decimal CalculateLoyaltyDiscount(decimal orderTotal, int totalOrderCount, bool isVipCustomer)
    {
        if (orderTotal <= 0)
            return 0;

        decimal discountPercentage = 0;

        if (isVipCustomer)
            discountPercentage += 10;

        switch (totalOrderCount % 20)
        {
            case 5:
                 discountPercentage += 5;
                break;
            case 10:
                 discountPercentage += 10;
                break;
            case 20:
                 discountPercentage += 15;
                break;
            default:
                break;
        }

        discountPercentage = Math.Min(discountPercentage, 25);

        return orderTotal * discountPercentage / 100;
    }
}

