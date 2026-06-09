using System;
using System.Collections.Generic;   
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace monitorweather;

public class WeatherService : IWeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(ILogger<WeatherService> logger, IHttpClientFactory httpClient)
    {
        _httpClientFactory = httpClient;
        _logger = logger;
    }
// бояд ман дар ичо якто метод хамми информация дар бораи 2-3 шахрхо гирифтанаша мекардам охирба фамидам 
    public async Task<IEnumerable<string>> GetForecastAsync(City city, int days, CancellationToken cancellation = default)
    {
        _logger.LogInformation("The weather service has started downloading information for {CityName}...", city.Name);

  
        using HttpClient client = _httpClientFactory.CreateClient("weatherexplorer");

        try
        {
            string lat = city.Latitude.ToString(CultureInfo.InvariantCulture);
            string lon = city.Longitude.ToString(CultureInfo.InvariantCulture);

            string url = $"v1/forecast?latitude={lat}&longitude={lon}&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,wind_speed_10m_max&forecast_days={days}&timezone=auto";
            string json = await client.GetStringAsync(url, cancellation);

            WeatherResponse? response = JsonSerializer.Deserialize<WeatherResponse>(json);

            _logger.LogInformation("JSON information retrieved and deserialized successfully!");

            DailyWeather? daily = response?.Daily;
            
            if (daily?.Time == null || daily.Time.Count == 0)
            {
                throw new WeatherFetchException("Daily forecast data is empty or invalid.", url);
            }

            List<string> forecastLines = new List<string>();
            
            for (int i = 0; i < daily.Time.Count; i++)
            {
                string date = daily.Time[i];
                double maxTemp = daily.TemperatureMax?[i] ?? 0;
                double minTemp = daily.TemperatureMin?[i] ?? 0;
                double rain = daily.PrecipitationSum?[i] ?? 0;
                double wind = daily.WindSpeedMax?[i] ?? 0;

                string line = $"Date: {date} | Temp: {minTemp}°C to {maxTemp}°C | Rain: {rain}mm | Wind: {wind}km/h";
                forecastLines.Add(line);
            }

            return forecastLines;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP Error getting weather forecast for {CityName}", city.Name);
            throw new WeatherFetchException("Error getting weather forecast due to network issues", "open-meteo", ex);
        }
        catch (OperationCanceledException ex) 
        {
            _logger.LogWarning("Weather fetch operation was canceled.");
            throw;
        }
    }
}