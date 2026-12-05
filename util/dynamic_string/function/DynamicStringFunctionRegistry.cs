using System;
using System.Collections.Generic;

public static class DynamicStringFunctionRegistry
{
    
    private static readonly Dictionary<string, DynamicStringFunction> FunctionByName = [];

    static DynamicStringFunctionRegistry()
    {
        RegisterFunction(new CrystalDynamicStringFunction());
        RegisterFunction(new StatDynamicStringFunction());
        RegisterFunction(new ColorDynamicStringFunction());
    }
        
    public static DynamicStringFunction GetFunctionByName(string name)
    {
        var function = FunctionByName.GetValueOrDefault(name);
        return function ?? throw new Exception($"Function {name} does not exist");
    }

    private static void RegisterFunction(DynamicStringFunction function)
    {
        FunctionByName.Add(function.Name, function);
    }

}