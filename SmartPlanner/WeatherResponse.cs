namespace SmartPlanner;

// Matches the JSON returned by Open-Meteo:
// { "daily": { "time": [...], "temperature_2m_max": [...], ... } }
public class WeatherResponse
{
    public DailyData? daily { get; set; }
}

public class DailyData
{
    public string[] time { get; set; } = Array.Empty<string>();
    public double[] temperature_2m_max { get; set; } = Array.Empty<double>();
    public double[] temperature_2m_min { get; set; } = Array.Empty<double>();
    public int[] precipitation_probability_max { get; set; } = Array.Empty<int>();
    public double[] wind_speed_10m_max { get; set; } = Array.Empty<double>();
}
