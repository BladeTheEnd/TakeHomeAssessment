using TakeHomeAssessment.Clients;
using TakeHomeAssessment.Readers;
using TakeHomeAssessment.Components;


namespace TakeHomeAssessment.Services
{
    public class StockService
    {
        //supply intefaces
        private readonly IStockClient _stockClient;
        private readonly IStockReader _stockReader;
        public StockService(IStockClient stockClient, IStockReader stockReader)
        {
            _stockClient = stockClient;
            _stockReader = stockReader;
        }

        public async Task<List<DailyAverage>> GetDailySummariesAsync(string symbol, CancellationToken cancellationToken)
        {
            string json = await _stockClient.queryStockDataAsync(symbol, cancellationToken);

            List<DailyAverage> summaries = _stockReader.Read(json);

            return summaries;
        }
    }
}
