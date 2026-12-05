/// <summary>
/// Dynamic string produces BBCode to be used in RichTextLabel. Supports inserting in-game icons, stats, localized
/// names etc. via DynamicStringFunctions.
/// </summary>
public class DynamicString
{

    private string _rawString;

    public DynamicString(string rawString)
    {
        _rawString = rawString;
    }

    /// <summary>
    /// Evaluates all the functions and returns plain text containing BBCode for RichTextLabel
    /// </summary>
    public string Evaluate()
    {
        return DynamicStringFunctionEvaluator.EvaluateFunctions(_rawString);
    }
    
    public static implicit operator DynamicString(string from) => new(from);
    
}