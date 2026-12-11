using TakeHomeAssessment.Components;

namespace TakeHomeAssessment.Readers
{
    public interface IStockReader
    {
        List<DailyAverage> Read(string json);
    }
}
