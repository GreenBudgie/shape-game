/// <summary>
/// Dynamic string produces BBCode to be used in RichTextLabel. Supports inserting in-game icons, stats, localized
/// names etc. via DynamicStringFunctions.
/// </summary>
public class DynamicString
{

    public readonly string Result;

    public DynamicString(string rawString)
    {
        Result = Evaluate(rawString);
    }

    /// <summary>
    /// Evaluates all the functions and returns plain text containing BBCode for RichTextLabel
    /// </summary>
    private string Evaluate(string rawString)
    {
        return DynamicStringFunctionEvaluator.EvaluateFunctions(rawString);
    }
    
    public static implicit operator DynamicString(string from) => new(from);
    
    public static implicit operator string(DynamicString from) => from.Result;
    
}