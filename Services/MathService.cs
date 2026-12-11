namespace TakeHomeAssessment.Services
{
    public static class MathService
    {
        public static decimal AveragePrice(IEnumerable<decimal?> prices)
        {
            decimal? average = prices.Average();

            return Math.Round(average.Value, 4);
        }

        public static long TotalVolume(IEnumerable<long?> volumes)
        {
            return volumes.Sum() ?? 0;
        }
    }
}
