/// <summary>
/// Functions are a way to insert some data into string: icons or localized text from different game mechanics.
/// Functions always have a name, usually contain a single (and no more) parameter and can work with text.
///
/// <p>{name:parameter=text}</p>
///
/// Examples:
/// <ul>
/// <li>Function with no parameters: {enemy}</li>
/// <li>Function with parameter: {stat:damage}</li>
/// <li>Function with parameter and text: {color:orange=this text is orange}</li>
/// </ul>
/// </summary>
public abstract class DynamicStringFunction
{

    public DynamicStringFunction()
    {
        DynamicStringFunctionRegistry.RegisterFunction(this);
    }
    
    public abstract string Name { get; }
    public abstract bool HasParameter { get; }
    public abstract bool HasText { get; }

    /// <summary>
    /// Evaluates the function and returns text containing BBCode for RichTextLabel.
    /// It is valid to evaluate into text containing other functions.
    /// </summary>
    public abstract string Evaluate(string? parameter, string? text);

}