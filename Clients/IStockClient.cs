namespace TakeHomeAssessment.Clients
{
    public interface IStockClient
    {
        Task<string> queryStockDataAsync(string symbol, CancellationToken cancellationToken);
    }
}
