public static class DynamicStringExtensions
{

    public static string FormatDynamic(this string text)
    {
        return new DynamicString(text);
    }
    
}