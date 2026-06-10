using System.Globalization;

namespace cheese_factory.Helpers;

public static class MoneyHelper
{
    public static string FormatRub(decimal? value)
    {
        return value?.ToString("C", CultureInfo.GetCultureInfo("ru-RU")) ?? string.Empty;
    }
}
