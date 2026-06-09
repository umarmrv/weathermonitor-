using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using monitorweather;

List<City> cities = new List<City> {
    new City(1, "Dushanbe", 38.5598, 68.7870),
    new City(2, "Khujand", 40.2826, 69.6222),
    new City(3, "Tashkent", 41.2995, 69.2401),
    new City(4, "Samarkand", 39.6542, 66.9597),
    new City(5, "Istanbul", 41.0082, 28.9784)
};

var services = new ServiceCollection()
    .AddLogging(configure =>
    {
        configure.AddConsole().SetMinimumLevel(LogLevel.Debug);
    })
    .AddHttpClient("weatherexplorer", client => {
        // Указываем реальный базовый адрес API
        client.BaseAddress = new Uri("https://api.open-meteo.com/");
        client.Timeout = TimeSpan.FromSeconds(30);
        client.DefaultRequestHeaders.Add("User", "WeatherExplorer");
    })
    .Services
    .AddSingleton<IWeatherService, WeatherService>()
    .BuildServiceProvider();

using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(10)); 

var logger = services.GetRequiredService<ILogger<Program>>();
var weatherService = services.GetRequiredService<IWeatherService>();

try
{
    logger.LogInformation("Started to download city information...");
    
    City targetCity = cities[1]; 
    City targetCity2 = cities[2];
    City targetCity3 = cities[3];
    City targetCity4 = cities[4];


   Task<IEnumerable<string>> res1 = weatherService.GetForecastAsync(targetCity, 3 , cts.Token);
   Task<IEnumerable<string> > res2   = weatherService.GetForecastAsync(targetCity2,3,  cts.Token);
   Task<IEnumerable<string>> res3 = weatherService.GetForecastAsync(targetCity3, 3, cts.Token);
   Task<IEnumerable<string>> res4 = weatherService.GetForecastAsync(targetCity4, 3, cts.Token);

        
   var results = await Task.WhenAll(res1, res2, res3, res4);

   foreach (var result in results)  // дар иинча linq  истифода бурданам даркор буд 
   {
      result.ToList().ForEach(Console.WriteLine);  //  инчаба шахрхоро мебурорад неки номаш номалум 
     
   }
   
   
    // IEnumerable<string> forecast = await weatherService.GetForecastAsync(targetCity, 3, cts.Token);
    //
    // logger.LogInformation("--- FORECAST FOR {City} ---", targetCity.Name);
    // foreach (var line in forecast)
    // {
    //     Console.WriteLine(line);
    // }
}
catch (WeatherFetchException ex)
{
    logger.LogError($"Custom Exception caught: {ex.Message}. URL: {ex.FailedUrl}");
    if (ex.InnerException != null)
    {
        logger.LogError($"Original error: {ex.InnerException.Message}");
    }
}
catch (OperationCanceledException)
{
    logger.LogError("The operation timed out or was canceled by the user.");
}
catch (Exception ex)
{
    logger.LogError(ex, "An unexpected error occurred.");
}