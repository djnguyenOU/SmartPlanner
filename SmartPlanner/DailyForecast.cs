namespace SmartPlanner;

// Represents one forecast day and evaluates it against the user's preferences
public class DailyForecast
{
    // Properties
    public string Date { get; set; }
    public double MaxTemp { get; set; }
    public double MinTemp { get; set; }
    public int PrecipChance { get; set; }
    public double MaxWind { get; set; }
    public string Result { get; set; }
    public string Reason { get; set; }

    // Constructor
    public DailyForecast(string date, double maxTemp, double minTemp, int precipChance, double maxWind)
    {
        Date = date;
        MaxTemp = maxTemp;
        MinTemp = minTemp;
        PrecipChance = precipChance;
        MaxWind = maxWind;
        Result = "Not Evaluated";
        Reason = "";
    }

    // Short date for display, e.g. "2026-12-08" -> "Dec 8"
    public string ShortDate => DateTime.Parse(Date).ToString("MMM d");

    // Decision rules:
    //   Recommended     = high temp in range AND rain OK AND wind OK
    //   Not Recommended = any condition is far outside the preference
    //                     (temp off by more than 10F OR rain over by more than 20%
    //                      OR wind over by more than 10 mph)
    //   Acceptable      = everything else (only slightly outside a preference)
    public void Evaluate(double minPref, double maxPref, int maxRain, double maxWindPref)
    {
        bool tempOk = MaxTemp >= minPref && MaxTemp <= maxPref;
        bool rainOk = PrecipChance <= maxRain;
        bool windOk = MaxWind <= maxWindPref;

        bool tempFarOff = MaxTemp < minPref - 10 || MaxTemp > maxPref + 10;
        bool rainFarOff = PrecipChance > maxRain + 20;
        bool windFarOff = MaxWind > maxWindPref + 10;

        if (tempOk && rainOk && windOk)
        {
            Result = "Recommended";
            Reason = "all conditions are within your preferences.";
        }
        else if (tempFarOff || rainFarOff || windFarOff)
        {
            Result = "Not Recommended";
            Reason = BuildReason(minPref, maxPref, maxRain, maxWindPref);
        }
        else
        {
            Result = "Acceptable";
            Reason = BuildReason(minPref, maxPref, maxRain, maxWindPref);
        }
    }

    // Lists every condition that missed the user's preference,
    // saying whether each one is slightly or well outside the limit
    private string BuildReason(double minPref, double maxPref, int maxRain, double maxWindPref)
    {
        string reason = "";

        if (MaxTemp < minPref)
            reason += $"high of {MaxTemp:F1}F is {(MaxTemp < minPref - 10 ? "well" : "slightly")} below your minimum of {minPref:F0}F; ";
        else if (MaxTemp > maxPref)
            reason += $"high of {MaxTemp:F1}F is {(MaxTemp > maxPref + 10 ? "well" : "slightly")} above your maximum of {maxPref:F0}F; ";

        if (PrecipChance > maxRain)
            reason += $"rain chance of {PrecipChance}% is {(PrecipChance > maxRain + 20 ? "well" : "slightly")} over your limit of {maxRain}%; ";

        if (MaxWind > maxWindPref)
            reason += $"wind of {MaxWind:F1} mph is {(MaxWind > maxWindPref + 10 ? "well" : "slightly")} over your limit of {maxWindPref:F0} mph; ";

        return reason.TrimEnd(' ', ';') + ".";
    }
}
