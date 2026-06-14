namespace MathTestGrading.Web.Extensions;

public static class DateTimeExtensions
{
    private static readonly TimeZoneInfo CentralEuropeanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    public static string ToLocalDisplayString(this DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utc, CentralEuropeanTimeZone);
        var abbreviation = CentralEuropeanTimeZone.IsDaylightSavingTime(local) ? "CEST" : "CET";
        return $"{local:yyyy-MM-dd HH:mm} {abbreviation}";
    }
}
