namespace ChudoObuv.Services
{
    public static class PriceCalculator
    {
        private const decimal DiscountRate = 0.25m;

        public static (DateTime StartDate, DateTime EndDate) GetPreviousCalendarMonthRange(DateTime calculationDate)
        {
            DateTime firstDayCurrentMonth = new DateTime(calculationDate.Year, calculationDate.Month, 1);
            DateTime prevMonthStart = firstDayCurrentMonth.AddMonths(-1);
            DateTime prevMonthEnd = firstDayCurrentMonth.AddDays(-1);
            return (prevMonthStart, prevMonthEnd);
        }

        public static decimal CalculatePriceWithDiscount(decimal basePrice, bool hasOrdersInPreviousMonth)
        {
            if (hasOrdersInPreviousMonth)
            {
                return basePrice;
            }

            decimal discounted = basePrice * (1m - DiscountRate);
            return Math.Round(discounted, 2, MidpointRounding.AwayFromZero);
        }
    }
}
