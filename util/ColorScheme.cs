using System.Collections.Generic;

public static class ColorScheme
{
    
    public static readonly Color Red = new("#EF5B5B");
    public static readonly Color LightGreen = new("#36F16A");
    public static readonly Color LightBlue = new("#39A0ED");
    public static readonly Color Blue = new("#2E68E5");
    public static readonly Color Purple = new("#8A6BBE");
    public static readonly Color LightBlueGreen = new("#36F1CD");
    public static readonly Color Orange = new("#FF9F4F");
    public static readonly Color DarkOrange = new("#2A1F17");
    public static readonly Color Yellow = new("#F4E87C");

    public static readonly Dictionary<string, Color> Colors = new()
    {
        { "red", Red },
        { "light_green", LightGreen },
        { "light_blue", LightBlue },
        { "blue", Blue },
        { "purple", Purple },
        { "light_blue_green", LightBlueGreen },
        { "orange", Orange },
        { "dark_orange", DarkOrange },
        { "yellow", Yellow }
    };

}
