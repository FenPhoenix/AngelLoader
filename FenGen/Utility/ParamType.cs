using System;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FenGen;

internal enum ParamType
{
    String,
    Bool,
}

internal static partial class Misc
{
    internal static ParamType GetParamType(string paramType)
    {
        return
            paramType is "string" or "String" ? ParamType.String :
            paramType is "bool" or "Boolean" ? ParamType.Bool :
            throw new Exception("Param type not being handled in " + nameof(GetParamType) + "()");
    }

    internal static string ParamTypeToString(ParamType paramType) => paramType switch
    {
        ParamType.String => "string",
        ParamType.Bool => "bool",
        _ => throw new Exception("Param type not being handled in " + nameof(ParamTypeToString) + "()"),
    };

    internal static string AttributeParamToString(ParamType paramType, AttributeSyntax attribute, int index) => paramType switch
    {
        ParamType.String => GetStringParamValue(attribute, index),
        ParamType.Bool => GetBoolParamValue(attribute, index) ? "true" : "false",
        _ => throw new Exception("Param type not being handled in " + nameof(AttributeParamToString) + "()"),
    };

    internal static void WriteParamSection(
        CodeWriters.IndentingWriter w,
        ListOfAllInstancesOfAGivenParamPerGame list,
        GameInfo gameInfo,
        string arrayName)
    {
        switch (list.Param.ParamType)
        {
            case ParamType.Bool:
            {
                WriteBoolSection(w, gameInfo, arrayName, list.Param.GetterName, list.Param.ConvertSuffix, list);
                break;
            }
            case ParamType.String:
                WriteArrayAndGetter(w, gameInfo, arrayName, list.Param.GetterName, list);
                break;
            default:
                throw new Exception("Param type not being handled in " + nameof(WriteParamSection) + "()");
        }
    }

    internal static bool ParamValueCountsAsTrue(ParamType paramType, GameParamInstance gameParamInstance)
    {
        return paramType switch
        {
            ParamType.Bool => gameParamInstance.ParamValue == "true",
            _ => false,
        };
    }

    internal static bool ParamTypeShouldHaveCountWriteout(ParamType paramType)
    {
        return paramType == ParamType.Bool;
    }
}
