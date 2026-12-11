using Microsoft.AspNetCore.Mvc;
using TakeHomeAssessment.Services;
using TakeHomeAssessment.Components;
using System.Net;
using System.Text.RegularExpressions;

namespace TakeHomeAssessment.Controllers
{
    [ApiController]
    [Route("api/stocks")]
    public class StockController : ControllerBase
    {
        private readonly StockService _stockService;

        public StockController(StockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet("{symbol}")]
        public async Task<IActionResult> GetDailyStockData(string symbol, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return Problem(
                    statusCode: 400,
                    detail: "An empty stock ticker was entered. Please enter a valid stock ticker.");
            }

            //most comprehensive I could find
            symbol = symbol.Trim().ToUpperInvariant();

            if (!Regex.IsMatch(symbol, @"^[A-Z0-9.^=\-]{1,40}$") ||
                !symbol.Any(char.IsAsciiLetterOrDigit))
            {
                return Problem(
                    statusCode: 400,
                    detail: "Stock ticker is not in a valid format. Please enter a valid stock ticker.");
            }

            try
            {
                List<DailyAverage> results = await _stockService.GetDailySummariesAsync(symbol, cancellationToken);

                if (results.Count == 0)
                {
                    return Problem(
                        statusCode: 404,
                        detail: "No stock data was found.");
                }

                return Ok(results);
            }

            catch (HttpRequestException exception)
            {

                if (exception.StatusCode == HttpStatusCode.NotFound)
                {
                    return Problem(
                        statusCode: 404,
                        detail: "Stock ticker was not found.");
                }

                if (exception.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    return Problem(
                        statusCode: 429,
                        detail: "Too many requests. Please try again later.");
                }

                return Problem(
                    statusCode: 502,
                    detail: "Unable to retrieve stock data from the provider.");
            }
            catch (OperationCanceledException exception)
            {
                return Problem(
                    statusCode: 504,
                    detail: "The stock provider request timed out.");
            }
            catch (InvalidDataException exception)
            {
                return Problem(
                    statusCode: 502,
                    detail: "The stock provider returned invalid data.");
            }
        }
    }
}