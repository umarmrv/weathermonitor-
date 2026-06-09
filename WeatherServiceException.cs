

namespace monitorweather;


public class  WeatherFetchException:Exception
{

    public string FailedUrl{get; set; }




    public WeatherFetchException(string message,  string? failedUrl)
        : base(message)
    {
     
        FailedUrl = failedUrl;
    }
    
    
    public WeatherFetchException(string message,  string? failedUrl, Exception InnerException) : base(message, InnerException)
    {
        FailedUrl = failedUrl;
        
    }
}
