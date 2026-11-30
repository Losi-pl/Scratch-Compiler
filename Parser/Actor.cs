using System.Text.Json.Nodes;
using ScratchCompiler.Parser.Functions.Motion;

namespace ScratchCompiler.Parser;

public class Actor: Target
{
    internal Actor(JsonObject json) : base(json)
    {
        {
            var x = json["x"]?.GetValue<double>() ?? double.NaN;
            var y = json["y"]?.GetValue<double>() ?? double.NaN;
            DefaultPosition = (x, y);
        }
        DefaultSize = json["size"]?.GetValue<double>() ?? double.NaN;
        DefaultDirection = json["direction"]?.GetValue<double>() ?? double.NaN;
        LayerOrder = json["layerOrder"]?.GetValue<uint>() ?? 0;
        DefaultRotationMode = SetRotationStyle.ModesMap[json["rotationStyle"]!.GetValue<string>()];
    }
    
    public (double x, double y) DefaultPosition { get; }
    public double DefaultSize { get; }
    public double DefaultDirection { get; }
    public uint LayerOrder { get; }
    public SetRotationStyle.Modes DefaultRotationMode { get; }
}