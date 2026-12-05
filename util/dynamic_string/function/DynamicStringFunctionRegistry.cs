using System;
using System.Collections.Generic;

public static class DynamicStringFunctionRegistry
{

    public static void RegisterFunction(DynamicStringFunction function)
    {
        FunctionByName.Add(function.Name, function);
    }
    
    public static DynamicStringFunction GetFunctionByName(string name)
    {
        var function = FunctionByName.GetValueOrDefault(name);
        return function ?? throw new Exception($"Function {name} does not exist");
    }

    private static readonly Dictionary<string, DynamicStringFunction> FunctionByName = [];

}