namespace ClassLibrary1
{
    public static class Class1
    {
        public static double CalculateDiscountPercent(int bookCount, double totalAmount)
        {
            if (bookCount < 0) bookCount = 0;
            if (totalAmount < 0) totalAmount = 0;

            double percent = 0;

            // скидка за количество книг
            if (bookCount >= 10)
                percent = 15;
            else if (bookCount >= 5)
                percent = 10;
            else if (bookCount >= 3)
                percent = 5;

            // доп скидка 1% за каждые полные 500 рублей
            int bonusPercent = (int)(totalAmount / 500);
            percent += bonusPercent;

            // ограничение: скидка не более 100%
            return percent > 100 ? 100 : percent;
        }

        //скидка в рублях
        public static double CalculateDiscountAmount(int bookCount, double totalAmount)
        {
            double percent = CalculateDiscountPercent(bookCount, totalAmount);
            return totalAmount * percent / 100.0;
        }

        public static double CalculateFinalAmount(int bookCount, double totalAmount)
        {
            return totalAmount - CalculateDiscountAmount(bookCount, totalAmount);
        }
    }
}
