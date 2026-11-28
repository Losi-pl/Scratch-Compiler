using Humanizer;
using OneOf;

namespace ScratchCompiler.Parser.Operations;

public class GetInt : IntArgument
{
    public const string ScratchMouseXCode = "sensing_mousex";
    public const string ScratchMouseYCode = "sensing_mousey";
    
    private OneOf<SystemSources, Variable> _source;
    
    public GetInt(SystemSources source) => _source = source;
    public GetInt(Variable source) => _source = source;

    public bool FromSystem => _source.IsT0;
    public bool FromVariable => _source.IsT1;

    public SystemSources SystemSource => _source.AsT0;
    public Variable Variable => _source.AsT1;
    
    public override string ToString() => $"{{{
        _source switch {
            { IsT0: true, AsT0: var t } => t switch  {
                SystemSources.CostumeNumber => "Costume: Number",
                SystemSources.BackgroundNumber => "Background: Number",
                _ => "Sys: " + t.Humanize(LetterCasing.Title)
            },
            { IsT1: true, AsT1: var t } => t.Name,
            _ => throw new InvalidOperationException()
        }
    }}}";
    
    public enum SystemSources : byte
    {
        CostumeNumber, BackgroundNumber,
        MouseX, MouseY
    }
}