namespace cheese_factory.Helpers;

public static class DateHelper
{
    public static string ToShortRussianDate(DateTime? date)
    {
        return date?.ToString("dd.MM.yyyy") ?? string.Empty;
    }
}
