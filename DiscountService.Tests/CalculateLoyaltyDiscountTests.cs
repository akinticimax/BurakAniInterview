namespace DiscountService.Tests
{
    using Api.Services;
    using FluentAssertions;

    [TestFixture]
    public class CalculateLoyaltyDiscountTests
    {
        [Test]
        public void CalculateDiscount_When_VipUser_And_Mod10()
        {
            //Arrange
            var orderTotal = 100;
            var totalOrderCount = 10;

            //Act
            var service = new DiscountService();

            var result = service.CalculateLoyaltyDiscount(orderTotal, totalOrderCount, true);

            //Assert
            result.Should().Be(20);
        }

        [Test]
        public void CalculateDiscount_When_VipUser_OverOrderCount()
        {
            //Arrange
            var orderTotal = 100;
            var totalOrderCount = 25;

            //Act
            var service = new DiscountService();

            var result = service.CalculateLoyaltyDiscount(orderTotal, totalOrderCount, true);

            //Assert
            result.Should().Be(15);
        }

        [Test]
        public void CalculateDiscount_When_VipUser_And_OrderTotalNegative()
        {
            //Arrange
            var orderTotal = -100;
            var totalOrderCount = 25;

            //Act
            var service = new DiscountService();

            var result = service.CalculateLoyaltyDiscount(orderTotal, totalOrderCount, true);

            //Assert
            result.Should().Be(0);
        }
    }
}