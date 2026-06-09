using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json;


namespace monitorweather;



public class WeatherResponse
{
    [JsonPropertyName("daily")]
    public DailyWeather? Daily { get; set; }
}

public class DailyWeather
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public List<double>? TemperatureMax { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public List<double>? TemperatureMin { get; set; }

    [JsonPropertyName("precipitation_sum")]
    public List<double>? PrecipitationSum { get; set; }
    
    [JsonPropertyName("wind_speed_10m_max")] 
    public List<double>? WindSpeedMax { get; set; }
    
    
}











