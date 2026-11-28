using System.Text.Json.Nodes;
using ScratchCompiler.Parser.Operations;
using ScratchCompiler.Parser.Operations.Sensing;

namespace ScratchCompiler.Parser;

public abstract class Argument
{
    public static Argument? Parse(JsonObject json, JsonObject list)
    {
        var opcode = json["opcode"]!.GetValue<string>();
        switch (opcode)
        {
            case GetString.ScratchCode:
                return new GetString(GetString.SystemSources.Username);
            case CostumeData.ScratchCostumeCode:
            {
                var source = json.GetField("NUMBER_NAME");
                return source switch
                {
                    "number" => new GetInt(GetInt.SystemSources.CostumeNumber),
                    "name" => new GetString(GetString.SystemSources.CostumeName),

                    _ => throw new NotSupportedException()
                };
            }
            case CostumeData.ScratchBackgroundCode:
            {
                var source = json.GetField("NUMBER_NAME");
                return source switch
                {
                    "number" => new GetInt(GetInt.SystemSources.BackgroundNumber),
                    "name" => new GetString(GetString.SystemSources.BackgroundName),

                    _ => throw new NotSupportedException()
                };
            }
            case JoinString.ScratchCode:
            {
                var str1 = json.GetGeneralInput(list, "STRING1");
                var str2 = json.GetGeneralInput(list, "STRING2");
                return new JoinString(str1, str2);
            }
        }
        if(FloatArgument.Parse(json, list) is { } fArg)
            return fArg;
        if(LogicArgument.Parse(json, list) is { } bArg)
            return bArg;
        return null;
    }
}

public abstract class LogicArgument : Argument
{
    public new static LogicArgument? Parse(JsonObject json, JsonObject list)
    {
        var opcode = json["opcode"]!.GetValue<string>();
        switch (opcode)
        {
            case GetBool.ScratchOnlineCode:
                return new GetBool(GetBool.SystemSourcesMap[opcode]);
            case IsTouching.ScratchCode:
            {
                // ReSharper disable StringLiteralTypo
                var target = json.GetInputReference("TOUCHINGOBJECTMENU", list).GetField("TOUCHINGOBJECTMENU");
                // ReSharper restore StringLiteralTypo
                return new IsTouching(target switch
                {
                    "_mouse_" => IsTouching.Targets.Mouse,
                    "_edge_" => IsTouching.Targets.Edge,
                    _ => throw new NotSupportedException($"Unknown target \"{target}\"")
                });
            }
            case AndOperator.ScratchCode:
            {
                var a = json.GetLogicInput(list, "OPERAND1");
                var b = json.GetLogicInput(list, "OPERAND2");
                return new AndOperator(a, b);
            }
            case OrOperator.ScratchCode:
            {
                var a = json.GetLogicInput(list, "OPERAND1");
                var b = json.GetLogicInput(list, "OPERAND2");
                return new OrOperator(a, b);
            }
            case IsTouchingColor.ScratchCode:
            {
                var color = json.GetColor("COLOR");
                return new IsTouchingColor(color);
            }
            case ColorTouchingColor.ScratchCode:
            {
                var a = json.GetColor("COLOR");
                var b = json.GetColor("COLOR2");
                return new ColorTouchingColor(a, b);
            }
        }

        return null;
    }
}

public abstract class FloatArgument : Argument
{
    public new static FloatArgument? Parse(JsonObject json, JsonObject list)
    {
        var opcode = json["opcode"]!.GetValue<string>();
        switch (opcode)
        {
            case GetDouble.ScratchXPosCode or GetDouble.ScratchYPosCode or 
                GetDouble.ScratchRotationCode or GetDouble.ScratchSizeCode or 
                GetDouble.ScratchVolumeCode or GetDouble.ScratchTimerCode:
                return new GetDouble(GetDouble.SystemSourcesMap[opcode]);
            case AddOperator.ScratchCode:
            {
                var a = json.GetFloatInput(list, "NUM1");
                var b = json.GetFloatInput(list, "NUM2");
                return new AddOperator(a, b);
            }
            case SubtractOperator.ScratchCode:
            {
                var a = json.GetFloatInput(list, "NUM1");
                var b = json.GetFloatInput(list, "NUM2");
                return new SubtractOperator(a, b);
            }
            case MultiplyOperator.ScratchCode:
            {
                var a = json.GetFloatInput(list, "NUM1");
                var b = json.GetFloatInput(list, "NUM2");
                return new MultiplyOperator(a, b);
            }
            case DivideOperator.ScratchCode:
            {
                var a = json.GetFloatInput(list, "NUM1");
                var b = json.GetFloatInput(list, "NUM2");
                return new DivideOperator(a, b);
            }
            case RandomNumber.ScratchCode:
            {
                var from = json.GetFloatInput(list, "FROM");
                var to = json.GetFloatInput(list, "TO");
                return new RandomNumber(from, to);
            }
            case Round.ScratchCode:
            {
                var val = json.GetFloatInput(list, "NUM");
                return new Round(val);
            }
            case Modulo.ScratchName:
            {
                var dividend = json.GetFloatInput(list, "NUM1");
                var divisor = json.GetFloatInput(list, "NUM2");
                return new Modulo(dividend, divisor);
            }
            case MathFunc.ScratchCode:
            {
                var @operator = json.GetField("OPERATOR");
                var value = json.GetFloatInput(list, "NUM");
                return new MathFunc(MathFunc.OperationMap[@operator], value);
            }
        }
        return IntArgument.Parse(json, list);
    }
}
public abstract class IntArgument : FloatArgument
{
    public new static IntArgument? Parse(JsonObject json, JsonObject list)
    {
        var opcode = json["opcode"]!.GetValue<string>();
        switch (opcode)
        {
            case CostumeData.ScratchBackgroundCode or CostumeData.ScratchCostumeCode:
            {
                var rez = Argument.Parse(json, list);
                return rez as IntArgument ?? throw new InvalidOperationException();
            }
            case GetInt.ScratchMouseXCode: return new GetInt(GetInt.SystemSources.MouseX);
            case GetInt.ScratchMouseYCode: return new GetInt(GetInt.SystemSources.MouseY);
        }
        return null;
    }
}