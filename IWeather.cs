using monitorweather;



public interface IWeatherService
{

    Task<IEnumerable<string>> GetForecastAsync(City city, int days, CancellationToken cancellation = default);
    
    
}