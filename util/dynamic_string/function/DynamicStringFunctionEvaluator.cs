using System;
using System.Text.RegularExpressions;

public static partial class DynamicStringFunctionEvaluator
{

    [GeneratedRegex(@"\{([^{}]+)\}")]
    private static partial Regex CompiledFunctionDetectionRegex();
    
    [GeneratedRegex(@"(?'function'\w+)(?::(?'parameter'\w+))?(?:=(?'text'.+))?")]
    private static partial Regex CompiledFunctionParseRegex();
    
    private static readonly Regex FunctionDetectionRegex = CompiledFunctionDetectionRegex();
    private static readonly Regex FunctionParseRegex = CompiledFunctionParseRegex();
    
    /// <summary>
    /// Evaluates all functions inside rawString recursively, starting from the innermost ones.
    /// </summary>
    /// <returns>Result string after all functions were evaluated</returns>
    public static string EvaluateFunctions(string rawString)
    {
        var matches = FunctionDetectionRegex.Matches(rawString);
        if (matches.Count == 0)
        {
            return rawString;
        }

        var processedString = FunctionDetectionRegex.Replace(
            rawString,
            match => EvaluateFunction(match.Groups[0].Value)
        );
        
        return EvaluateFunctions(processedString);
    }
    
    private static string EvaluateFunction(string rawFunction)
    {
        var match = FunctionParseRegex.Match(rawFunction);
        if (!match.Success)
        {
            throw new Exception($"Cannot parse function: {rawFunction}");
        }

        var functionGroup = match.Groups["function"];
        if (!functionGroup.Success)
        {
            throw new Exception($"Function name cannot be parsed: {rawFunction}");
        }

        var name = functionGroup.Value;
        
        var function = DynamicStringFunctionRegistry.GetFunctionByName(name);
        var parameter = ExtractParameter(rawFunction, function, match);
        var text = ExtractText(rawFunction, function, match);
        return function.Evaluate(parameter, text);
    }

    private static string? ExtractParameter(string rawFunction, DynamicStringFunction function, Match match)
    {
        var parameterGroup = match.Groups["parameter"];
        if (!function.HasParameter)
        {
            if (parameterGroup.Success)
            {
                throw new Exception(
                    $"Function {function.Name} is parameterless, but parameter is passed: {rawFunction}"
                );
            }

            return null;
        }
        
        if (!parameterGroup.Success)
        {
            throw new Exception($"Function {function.Name} requires a parameter, but it is not passed: {rawFunction}");
        }

        return parameterGroup.Value;
    }
    
    private static string? ExtractText(string rawFunction, DynamicStringFunction function, Match match)
    {
        var textGroup = match.Groups["text"];
        if (!function.HasParameter)
        {
            if (textGroup.Success)
            {
                throw new Exception($"Function {function.Name} should not contain text, but it does: {rawFunction}");
            }

            return null;
        }
        
        if (!textGroup.Success)
        {
            throw new Exception($"Function {function.Name} requires text, but it is not passed: {rawFunction}");
        }

        return textGroup.Value;
    }
}