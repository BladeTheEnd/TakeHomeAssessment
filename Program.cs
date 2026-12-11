using TakeHomeAssessment.Clients;
using TakeHomeAssessment.Readers;
using TakeHomeAssessment.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddHttpClient<IStockClient, YahooFinanceClient>(client =>
{
    client.BaseAddress = new Uri("https://query1.finance.yahoo.com/");

    client.Timeout = TimeSpan.FromSeconds(15);

    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
});

builder.Services.AddTransient<IStockReader, YahooFinanceReader>();

builder.Services.AddScoped<StockService>();

var app = builder.Build();

app.UseExceptionHandler();

app.UseDefaultFiles();

app.UseStaticFiles();

app.MapControllers();

app.Run();