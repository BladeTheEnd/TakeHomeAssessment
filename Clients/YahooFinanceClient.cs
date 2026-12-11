namespace TakeHomeAssessment.Clients
{
    public class YahooFinanceClient : IStockClient
    {
        //allow for supplied client
        private readonly HttpClient _httpClient;

        public YahooFinanceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> queryStockDataAsync(string symbol, CancellationToken cancellationToken)
        {
            string url = $"v8/finance/chart/{symbol}?interval=15m&range=1mo"; //need to specify 1 month range

            HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

            //cant find all error codes yahoo may throw at this stage, this should catch all non success
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
    }
}
