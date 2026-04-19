using ClassLibrary1;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void NoBooks_ZeroAmount_ReturnsZeroDiscount()
        {
            // 0 книг и 0 рублей = скидка 0%
            double percent = Class1.CalculateDiscountPercent(0, 0);
            Assert.Equal(0, percent);
        }

        [Fact]
        public void ThreeBooks_ZeroAmount_ReturnsFivePercent()
        {
            // 3 книги дают 5%, сумма 0 не добавляет %
            double percent = Class1.CalculateDiscountPercent(3, 0);
            Assert.Equal(5, percent);
        }

        [Fact]
        public void TenBooks_ZeroAmount_ReturnsFifteenPercent()
        {
            // 10 книг дают 15%, сумма 0 не добавляет %
            double percent = Class1.CalculateDiscountPercent(10, 0);
            Assert.Equal(15, percent);
        }

        [Fact]
        public void OneBook_ThousandRubles_ReturnsTwoPercent()
        {
            // 1 книга → 0% за книги, 1000 руб → 2% за сумму (1000/500 = 2)
            double percent = Class1.CalculateDiscountPercent(1, 1000);
            Assert.Equal(2, percent);
        }

        [Fact]
        public void FinalAmount_ThreeBooks_ThousandRubles_ReturnsCorrect()
        {
            // 3 книги (5%) + 1000 руб (2%) = 7% скидка
            // Скидка в рублях: 1000 * 0.07 = 70
            // Итого к оплате: 1000 - 70 = 930
            double final = Class1.CalculateFinalAmount(3, 1000);
            Assert.Equal(930, final);
        }
    }
}
