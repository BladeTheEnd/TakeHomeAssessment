namespace TakeHomeAssessment.Components
{
    public class DailyAverage
    {
        public DateOnly Day { get; set; }
        public decimal lowAverage { get; set; }
        public decimal highAverage { get; set; }
        public long Volume { get; set; }
    }
}
