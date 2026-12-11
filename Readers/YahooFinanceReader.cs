using TakeHomeAssessment.Components;
using TakeHomeAssessment.Services;

using System.Text.Json;


namespace TakeHomeAssessment.Readers
{
    public class YahooFinanceReader : IStockReader
    {
        public List<DailyAverage> Read(string json)
        {
            var dailyAverages = new List<DailyAverage>();

            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);

                JsonElement chart = doc.RootElement.GetProperty("chart"); //top level
                JsonElement error = chart.GetProperty("error");

                if (error.ValueKind != JsonValueKind.Null)
                {
                    string? code = error.GetProperty("code").GetString();
                    string? description = error.GetProperty("description").GetString();

                    if (string.Equals(code, "Not Found", StringComparison.InvariantCultureIgnoreCase))
                    {
                        throw new InvalidDataException("Stock ticker was not found or is invalid.");
                    }
                    else
                    {
                        throw new InvalidDataException($"Code: {code}. Description: {description}.");
                    }
                }

                JsonElement result = chart.GetProperty("result");

                if (result.ValueKind == JsonValueKind.Null || result.GetArrayLength() == 0)
                {
                    throw new InvalidDataException("No stock data was provided for the given ticker.");
                }

                JsonElement stockData = result[0];
                string? timeZoneName = stockData.GetProperty("meta").GetProperty("exchangeTimezoneName").GetString();

                //handles nulls on its own, also will likely always be eastern but checking
                if(!TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneName, out TimeZoneInfo? zone))
                {
                    throw new InvalidDataException("Yahoo Finance returned an invalid Timezone.");
                }

                JsonElement timestamps = stockData.GetProperty("timestamp");

                if (timestamps.ValueKind == JsonValueKind.Null || timestamps.GetArrayLength() == 0)
                {
                    throw new InvalidDataException("Yahoo Finance did not provide any timestamps.");
                }

                long[] timestampArray = timestamps.Deserialize<long[]>();

                JsonElement indicators = stockData.GetProperty("indicators");

                JsonElement quotes = indicators.GetProperty("quote");

                if (quotes.ValueKind == JsonValueKind.Null || quotes.GetArrayLength() == 0)
                {
                    throw new InvalidDataException("Yahoo Finance did not provide any daily numerical values.");
                }

                JsonElement finalQuote = quotes[0];

                //allegedly these individual values can be null
                decimal?[]? lows = finalQuote.GetProperty("low").Deserialize<decimal?[]>();
                decimal?[]? highs = finalQuote.GetProperty("high").Deserialize<decimal?[]>();
                long?[]? volumes = finalQuote.GetProperty("volume").Deserialize<long?[]>();

                if (lows == null || highs == null || volumes == null)
                {
                    throw new InvalidDataException("Yahoo Finance returned null sections for low, high, or volume.");
                }

                if (lows.Length != timestampArray.Length || highs.Length != timestampArray.Length || volumes.Length != timestampArray.Length)
                {
                    throw new InvalidDataException("Length of timestamp array does not line up with all data arrays.");
                }

                Dictionary<DateOnly, List<DailyValue>> dayToValues = new Dictionary<DateOnly, List<DailyValue>>();

                for (int i = 0; i < timestampArray.Length; i++)
                {
                    DateTimeOffset unixConversion = DateTimeOffset.FromUnixTimeSeconds(timestampArray[i]);
                    DateOnly day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(unixConversion, zone).DateTime);
                    decimal? low = lows[i];
                    decimal? high = highs[i];
                    long ?volume = volumes[i];

                    DailyValue dailyValue = new DailyValue();
                    dailyValue.High = high;
                    dailyValue.Low = low;
                    dailyValue.Volume = volume;

                    if (dayToValues.ContainsKey(day)) dayToValues[day].Add(dailyValue);
                    else dayToValues.Add(day, new List<DailyValue> { dailyValue });
                }

                foreach (var kvp in dayToValues.OrderBy(x => x.Key))
                {
                    DailyAverage dailyAverage = new DailyAverage();
                    dailyAverage.Day = kvp.Key;
                    dailyAverage.highAverage = MathService.AveragePrice(kvp.Value.Select(x => x.High));
                    dailyAverage.lowAverage = MathService.AveragePrice(kvp.Value.Select(x => x.Low));
                    dailyAverage.Volume = MathService.TotalVolume(kvp.Value.Select(x => x.Volume));
                    dailyAverages.Add(dailyAverage);
                }
            }
            catch (JsonException e)
            {
                throw new InvalidDataException("Failed to parse JSON returned by Yahoo Finance.");
            }

            return dailyAverages;
        }
    }
}
