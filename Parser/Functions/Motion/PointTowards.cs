using System.Text.Json.Nodes;
using Humanizer;
using OneOf;

namespace ScratchCompiler.Parser.Functions.Motion;

public class PointTowards : Function
{
    public const string ScratchCode = "motion_pointtowards";


    public readonly OneOf<Target, Actor> Direction;
    private PointTowards(Target target) => Direction = target;
    private PointTowards(Actor actor) => Direction = actor;
    
    [FunctionParser(ScratchCode)] // ReSharper disable once UnusedMember.Local
    private static PointTowards Parse(JsonObject json, JsonObject list, Parser.Target _) {
        var @ref = json.GetInputReference("TOWARDS", list);
        var target = @ref.GetField("TOWARDS");
        if (target == "_mouse_")
            return new(Target.Mouse);
        var actor = SyntaxTree.Current.project.Actors.FirstOrDefault(a => a.Name == target) ??
                    throw new InvalidOperationException($"Actor {target} not found");
        return new(actor);
    }
    
    public override string ToString() => $"Point towards {Direction switch {
        { IsT0: true, AsT0: var mode} => $"[{mode.Humanize()} Position]",
        { IsT1: true, AsT1: var actor } => $"{{{actor.Name}}}",
        _ => throw new InvalidOperationException()
    }};";
    
    public enum Target
    {
        Mouse
    }
}