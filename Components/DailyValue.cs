namespace TakeHomeAssessment.Components
{
    public class DailyValue
    {
        public DateOnly Day { get; set; } //ended up not using this but keeping it in case
        public decimal? Low { get; set; }
        public decimal? High { get; set; }
        public long? Volume { get; set; }
    }
}
