using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static FenGen.Misc;

namespace FenGen;

internal static class Games
{
    internal static GameSourceEnum FillGamesEnum(string file) => ReadGameSourceEnum(file);

    internal static void Generate(string mainGenDestFile) => WriteGameSupportMainGen(mainGenDestFile);

    private static void FillSourceParamData(GameSourceEnum gameSourceEnum)
    {
        string file = Cache.AttributesSourceFile;
        string code = File.ReadAllText(file);
        SyntaxTree tree = ParseTextFast(code);

        SyntaxNode[] nodes = tree.GetCompilationUnitRoot().DescendantNodesAndSelf().ToArray();
        foreach (SyntaxNode n in nodes)
        {
            if (!n.IsKind(SyntaxKind.ClassDeclaration)) continue;

            ClassDeclarationSyntax cds = (ClassDeclarationSyntax)n;
            SyntaxNode? targetClass = IsClassWithIdentifier(cds, "FenGenGameAttribute");
            if (targetClass == null) continue;

            SyntaxNode? parameterList = targetClass.DescendantNodes().FirstOrDefault(x => x is ParameterListSyntax);
            if (parameterList == null) continue;

            ParameterListSyntax pls = (ParameterListSyntax)parameterList;

            IEnumerable<ParameterSyntax> paramNodes = pls.ChildNodes().Where(x => x is ParameterSyntax).Cast<ParameterSyntax>();

            foreach (ParameterSyntax paramNode in paramNodes)
            {
                if (paramNode.Type == null) continue;

                var attrLists = paramNode.AttributeLists;
                if (attrLists.Count == 0)
                {
                    throw new Exception("A param is missing its attribute in the game attribute class constructor");
                }

                AttributeListSyntax attributeList = attrLists[0];
                if (attributeList.Attributes.Count == 0)
                {
                    throw new Exception("A param is missing its attribute in the game attribute class constructor");
                }

                AttributeSyntax attribute = attributeList.Attributes[0];

                if (!GetAttributeName(attribute.Name.ToString(), GenAttributes.FenGenGameParam))
                {
                    throw new Exception("All params must have exactly one " + GenAttributes.FenGenGameParam + " attribute and no others");
                }

                const int reqArgCount = 4;

                if (attribute.ArgumentList is not { Arguments.Count: reqArgCount })
                {
                    ThrowErrorAndTerminate(nameof(GenAttributes.FenGenGameParam) + " had other than " + reqArgCount + " args");
                }

                string countName = attribute.ArgumentList.Arguments[0].ToString();

                gameSourceEnum.SourceParams.Add(
                new GameParam(
                    GetParamType(paramNode.Type.ToString()),
                    paramNode.Identifier.ToString(),
                    GetStringParamValue(attribute, 0),
                    GetStringParamValue(attribute, 1),
                    GetStringParamValue(attribute, 2),
                    GetStringParamValue(attribute, 3)));
            }
            return;
        }

        return;

        static SyntaxNode? IsClassWithIdentifier(ClassDeclarationSyntax cds, string identifier)
        {
            IEnumerable<SyntaxToken> tokens = cds.DescendantTokens();
            foreach (SyntaxToken token in tokens)
            {
                if (token.IsKind(SyntaxKind.IdentifierToken) && GetAttributeName(token.ValueText, identifier))
                {
                    return token.Parent;
                }
            }

            return null;
        }
    }

    private static GameSourceEnum ReadGameSourceEnum(string file)
    {
        GameSourceEnum ret = new();

        FillSourceParamData(ret);

        string code = File.ReadAllText(file);
        SyntaxTree tree = ParseTextFast(code);

        var d = GetAttrMarkedItem(tree, SyntaxKind.EnumDeclaration, GenAttributes.FenGenGameEnum);
        var gameEnum = (EnumDeclarationSyntax)d.Member;
        ret.EnumType = gameEnum.BaseList?.Types.Count > 0
            ? gameEnum.BaseList.Types[0].Type.ToString()
            : "int";
        AttributeSyntax gameEnumAttr = d.Attribute;
        if (gameEnumAttr.ArgumentList == null || gameEnumAttr.ArgumentList.Arguments.Count == 0)
        {
            ThrowErrorAndTerminate(nameof(GenAttributes.FenGenGameEnum) + " had 0 args");
        }

        ret.GameIndexName = ((LiteralExpressionSyntax)gameEnumAttr.ArgumentList!.Arguments[0].Expression).Token.ValueText;

        ret.Name = gameEnum.Identifier.ToString().Trim();

        foreach (GameParam item in ret.SourceParams)
        {
            ret.ListsOfAllInstancesOfAGivenParamPerGame.Add(new ListOfAllInstancesOfAGivenParamPerGame(item));
        }

        for (int i = 0; i < gameEnum.Members.Count; i++)
        {
            var member = gameEnum.Members[i];
            string memberName = member.Identifier.ToString();
            ret.GameEnumNames.Add(memberName);
            if (!HasAttribute(member, GenAttributes.FenGenIgnore))
            {
                ret.GameIndexEnumNames.Add(memberName);

                AttributeSyntax? gameAttr = member
                    .AttributeLists[0]
                    .Attributes
                    .FirstOrDefault(static x => x.Name.ToString() == GenAttributes.FenGenGame);

                if (gameAttr != null)
                {
                    const int reqArgCount = 10;

                    if (gameAttr.ArgumentList is not { Arguments.Count: reqArgCount })
                    {
                        ThrowErrorAndTerminate(nameof(GenAttributes.FenGenGame) + " had other than " + reqArgCount + " args");
                    }

                    for (int paramI = 0; paramI < ret.SourceParams.Count; paramI++)
                    {
                        GameParam paramItem = ret.SourceParams[paramI];
                        string paramValue = AttributeParamToString(paramItem.ParamType, gameAttr, paramI);
                        ret.ListsOfAllInstancesOfAGivenParamPerGame[paramI].Add(new GameParamInstance(paramValue));
                    }
                }
            }
            else
            {
                ret.NotKnownAndSupportedEnumNames.Add(memberName);
            }
        }

        return ret;
    }

    private static void WriteGameSupportMainGen(string destFile)
    {
        const string gameIsKnownAndSupportedFuncName = "GameIsKnownAndSupported";
        const string convertsToKnownAndSupportedFuncName = "ConvertsToKnownAndSupported";

        var w = GetWriterForClass(destFile, GenAttributes.FenGenGameSupportMainGenDestClass);

        var gameNames = Cache.GamesEnum.GameIndexEnumNames;

        string gameName = Cache.GamesEnum.Name;
        string gameNameVarCase = gameName.ToVarCase();
        string gameIndexName = Cache.GamesEnum.GameIndexName;
        string gameIndexNameVarCase = gameIndexName.ToVarCase();

        string gameToGameIndexFuncName = gameName + "To" + gameIndexName;

        w.WL("#region Autogenerated game support code");
        w.WL();

        w.WL("public const int SupportedGameCount = " + Cache.GamesEnum.GameIndexEnumNames.Count + ";");

        foreach (ListOfAllInstancesOfAGivenParamPerGame list in Cache.GamesEnum.ListsOfAllInstancesOfAGivenParamPerGame)
        {
            if (list.Param.ParamType == ParamType.Bool)
            {
                w.WL("public const int " + list.Param.CountName + " = " + list.Count(static x => x.ParamValue == "true") + ";");
            }
        }

        w.WL();

        w.WL("public static readonly string[] SupportedGameNames =");
        WriteListBody(w, Cache.GamesEnum.GameIndexEnumNames, addQuotes: true);

        w.WL("public enum " + gameIndexName + " : " + Cache.GamesEnum.EnumType);
        WriteListBody(w, gameNames, isEnum: true);

        w.WL("#region General");
        w.WL();

        #region GameToGameIndex

        w.WL("/// <summary>");
        w.WL("/// Converts a " + gameName + " to a " + gameIndexName + ". *Narrowing conversion, so make sure the game has been checked for convertibility first!");
        w.WL("/// </summary>");
        w.WL("/// <param name=\"" + gameNameVarCase + "\"></param>");
        w.WL("private static " + gameIndexName + " " + gameToGameIndexFuncName + "(" + gameName + " " + gameNameVarCase + ") => " + gameNameVarCase + " switch");
        w.WL("{");
        for (int i = 0; i < gameNames.Count; i++)
        {
            string prefix = i < gameNames.Count - 1 ? gameName + "." + gameNames[i] : "_";
            w.WL(prefix + " => " + gameIndexName + "." + gameNames[i] + ",");
        }
        w.WL("};");
        w.WL();

        #endregion

        #region GameIndexToGame

        w.WL("/// <summary>");
        w.WL("/// Converts a " + gameIndexName + " to a " + gameName + ". Widening conversion, so it will always succeed.");
        w.WL("/// </summary>");
        w.WL("/// <param name=\"" + gameIndexNameVarCase + "\"></param>");
        w.WL("public static " + gameName + " " + gameIndexName + "To" + gameName + "(" + gameIndexName + " " + gameIndexNameVarCase + ") => " + gameIndexNameVarCase + " switch");
        w.WL("{");
        for (int i = 0; i < gameNames.Count; i++)
        {
            string prefix = i < gameNames.Count - 1 ? gameIndexName + "." + gameNames[i] : "_";
            w.WL(prefix + " => " + gameName + "." + gameNames[i] + ",");
        }
        w.WL("};");
        w.WL();

        #endregion

        w.WL("public static bool " + gameIsKnownAndSupportedFuncName + "(" + gameName + " " + gameNameVarCase + ") =>");
        w.IncrementIndent();
        w.WL(gameNameVarCase);
        w.IncrementIndent();
        for (int i = 0; i < Cache.GamesEnum.NotKnownAndSupportedEnumNames.Count; i++)
        {
            string prefix = i == 0 ? "is" : "and";
            string suffix = i == Cache.GamesEnum.NotKnownAndSupportedEnumNames.Count - 1 ? ";" : "";
            w.WL(prefix + " not " + gameName + "." + Cache.GamesEnum.NotKnownAndSupportedEnumNames[i] + suffix);
        }
        w.DecrementIndent();
        w.DecrementIndent();
        w.WL();

        WriteConvertsToFunction("KnownAndSupported", gameIsKnownAndSupportedFuncName);

        w.WL("#endregion");
        w.WL();

        foreach (ListOfAllInstancesOfAGivenParamPerGame list in Cache.GamesEnum.ListsOfAllInstancesOfAGivenParamPerGame)
        {
            switch (list.Param.ParamType)
            {
                case ParamType.Bool:
                {
                    WriteBoolSection(list.Param.ArrayName, list.Param.GetterName, list.Param.ConvertSuffix, list);
                    break;
                }
                case ParamType.String:
                    WriteArrayAndGetter(list.Param.ArrayName, list.Param.GetterName, list);
                    break;
                default:
                    throw new Exception("Param type value not being handled in writer switch block");
            }
        }

        w.WL("#endregion");

        w.CloseClassAndNamespace();

        File.WriteAllText(destFile, w.ToString());

        return;

        #region Local functions

        void WriteArrayAndGetter(
            string arrayName,
            string getterName,
            ListOfAllInstancesOfAGivenParamPerGame items,
            bool addQuotes = true,
            bool addRegion = true)
        {
            string typeName = items.Param.ParamTypeString;
            if (addRegion)
            {
                w.WL("#region " + getterName);
                w.WL();
            }
            w.WL("private static readonly " + typeName + "[] " + arrayName + " =");
            WriteListBody_GameEnum(w, items, addQuotes: addQuotes);
            w.WL("public static " + typeName + " " + getterName + "(" + gameIndexName + " index) => " + arrayName + "[(" + Cache.GamesEnum.EnumType + ")index];");
            w.WL();
            if (addRegion)
            {
                w.WL("#endregion");
                w.WL();
            }
        }

        void WriteGetterForGameNonIndex(string getterName)
        {
            w.WL("public static bool " + getterName + "(" + gameName + " " + gameNameVarCase + ") =>");
            w.IncrementIndent();
            w.WL(gameNameVarCase + "." + convertsToKnownAndSupportedFuncName + "(out " + gameIndexName + " " + gameIndexNameVarCase + ") &&");
            w.WL(getterName + "(" + gameIndexNameVarCase + ");");
            w.DecrementIndent();
            w.WL();
        }

        void WriteConvertsToFunction(
            string convertsToSuffix,
            string getterName)
        {
            w.WL("public static bool ConvertsTo" + convertsToSuffix + "(this " + gameName + " " + gameNameVarCase + ", out " + gameIndexName + " " + gameIndexNameVarCase + ")");
            w.WL("{");
            w.WL("if (" + getterName + "(" + gameNameVarCase + "))");
            w.WL("{");
            w.WL(gameIndexNameVarCase + " = " + gameToGameIndexFuncName + "(" + gameNameVarCase + ");");
            w.WL("return true;");
            w.WL("}");
            w.WL("else");
            w.WL("{");
            w.WL(gameIndexNameVarCase + " = default;");
            w.WL("return false;");
            w.WL("}");
            w.WL("}");
            w.WL();
        }

        void WriteConvertsToKnownButNotFunction(
            string convertsToSuffix,
            string getterName)
        {
            w.WL("public static bool ConvertsToKnownButNot" + convertsToSuffix + "(this " + gameName + " " + gameNameVarCase + ", out " + gameIndexName + " " + gameIndexNameVarCase + ")");
            w.WL("{");
            w.WL("if (" + gameIsKnownAndSupportedFuncName + "(" + gameNameVarCase + ") && !" + getterName + "(" + gameNameVarCase + "))");
            w.WL("{");
            w.WL(gameIndexNameVarCase + " = " + gameToGameIndexFuncName + "(" + gameNameVarCase + ");");
            w.WL("return true;");
            w.WL("}");
            w.WL("else");
            w.WL("{");
            w.WL(gameIndexNameVarCase + " = default;");
            w.WL("return false;");
            w.WL("}");
            w.WL("}");
            w.WL();
        }

        void WriteBoolSection(
            string arrayName,
            string getterName,
            string convertsToSuffix,
            ListOfAllInstancesOfAGivenParamPerGame boolsList)
        {
            w.WL("#region " + getterName);
            w.WL();
            WriteArrayAndGetter(arrayName, getterName, boolsList, addQuotes: false, addRegion: false);
            WriteGetterForGameNonIndex(getterName);
            WriteConvertsToFunction(convertsToSuffix, getterName);
            WriteConvertsToKnownButNotFunction(convertsToSuffix, getterName);
            w.WL("#endregion");
            w.WL();
        }

        #endregion
    }
}
