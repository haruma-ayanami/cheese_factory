namespace cheese_factory.Helpers;

public static class ValidationHelper
{
    public static bool IsFilled(string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }
}
