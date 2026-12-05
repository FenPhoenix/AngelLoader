using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static FenGen.Misc;

namespace FenGen;

internal static class Games
{
    internal static GameSourceEnum FillGamesEnum(string file) => ReadGameSourceEnum(file);

    internal static void Generate(string mainGenDestFile) => WriteGameSupportMainGen(mainGenDestFile);

    private static bool ConstantEnabled(string value)
    {
        try
        {
            string propsFile = Path.Combine(Core.ALSolutionPath, "Directory.Build.props");
            if (!File.Exists(propsFile)) return false;

            XmlDocument xml = new();
            xml.Load(propsFile);

            XmlNodeList enableT1RTags = xml.GetElementsByTagName("EnableT1R");
            if (enableT1RTags.Count == 0) return false;

            string[] values = enableT1RTags[0].InnerText.Split(';');
            return values.FirstOrDefault(x => x == value) != null;
        }
        catch
        {
            return false;
        }
    }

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
            SyntaxNode? targetClass = IsClassWithIdentifier(cds, GenAttributes.FenGenGame);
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

                const int reqArgCount = 3;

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
                    GetStringParamValue(attribute, 2)));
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

        string code;
        if (ConstantEnabled("ENABLE_T1R_GAME_SOURCE"))
        {
            List<string> codeLines = File.ReadAllLines(file).ToList();
            outer: for (int i = 0; i < codeLines.Count; i++)
            {
                string lineT = codeLines[i].Trim();
                if (lineT == "#if ENABLE_T1R_GAME_SOURCE")
                {
                    codeLines.RemoveAt(i);
                    i--;
                    for (int subI = i; subI < codeLines.Count; subI++)
                    {
                        lineT = codeLines[i].Trim();
                        if (lineT == "#endif")
                        {
                            codeLines.RemoveAt(i);
                            i--;
                            break outer;
                        }
                    }
                }
            }
            code = string.Join(Environment.NewLine, codeLines);
        }
        else
        {
            code = File.ReadAllText(file);
        }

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
                    if (gameAttr.ArgumentList == null)
                    {
                        ThrowErrorAndTerminate(nameof(GenAttributes.FenGenGame) + " had no args - must have at least one");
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
        CodeWriters.IndentingWriter w = GetWriterForClass(destFile, GenAttributes.FenGenGameSupportMainGenDestClass);

        List<string> gameNames = Cache.GamesEnum.GameIndexEnumNames;

        GameInfo gameInfo = new(Cache.GamesEnum);

        w.WL("#region Autogenerated game support code");
        w.WL();

        w.WL("public const int SupportedGameCount = " + Cache.GamesEnum.GameIndexEnumNames.Count + ";");

        foreach (ListOfAllInstancesOfAGivenParamPerGame list in Cache.GamesEnum.ListsOfAllInstancesOfAGivenParamPerGame)
        {
            if (ParamTypeShouldHaveCountWriteout(list.Param.ParamType))
            {
                w.WL("public const int " + list.Param.CountName + " = " + list.Count(x => ParamValueCountsAsTrue(list.Param.ParamType, x)) + ";");
            }
        }

        w.WL();

        w.WL("public static readonly string[] SupportedGameNames =");
        WriteListBody(w, Cache.GamesEnum.GameIndexEnumNames, addQuotes: true);

        w.WL("public enum " + gameInfo.GameIndexName + " : " + Cache.GamesEnum.EnumType);
        WriteListBody(w, gameNames, isEnum: true);

        w.WL("#region General");
        w.WL();

        #region GameToGameIndex

        w.WL("/// <summary>");
        w.WL("/// Converts a " + gameInfo.GameName + " to a " + gameInfo.GameIndexName + ". *Narrowing conversion, so make sure the game has been checked for convertibility first!");
        w.WL("/// </summary>");
        w.WL("/// <param name=\"" + gameInfo.GameNameVarCase + "\"></param>");
        w.WL("private static " + gameInfo.GameIndexName + " " + gameInfo.GameToGameIndexFuncName + "(" + gameInfo.GameName + " " + gameInfo.GameNameVarCase + ") => " + gameInfo.GameNameVarCase + " switch");
        w.WL("{");
        for (int i = 0; i < gameNames.Count; i++)
        {
            string prefix = i < gameNames.Count - 1 ? gameInfo.GameName + "." + gameNames[i] : "_";
            w.WL(prefix + " => " + gameInfo.GameIndexName + "." + gameNames[i] + ",");
        }
        w.WL("};");
        w.WL();

        #endregion

        #region GameIndexToGame

        w.WL("/// <summary>");
        w.WL("/// Converts a " + gameInfo.GameIndexName + " to a " + gameInfo.GameName + ". Widening conversion, so it will always succeed.");
        w.WL("/// </summary>");
        w.WL("/// <param name=\"" + gameInfo.GameIndexNameVarCase + "\"></param>");
        w.WL("public static " + gameInfo.GameName + " " + gameInfo.GameIndexName + "To" + gameInfo.GameName + "(" + gameInfo.GameIndexName + " " + gameInfo.GameIndexNameVarCase + ") => " + gameInfo.GameIndexNameVarCase + " switch");
        w.WL("{");
        for (int i = 0; i < gameNames.Count; i++)
        {
            string prefix = i < gameNames.Count - 1 ? gameInfo.GameIndexName + "." + gameNames[i] : "_";
            w.WL(prefix + " => " + gameInfo.GameName + "." + gameNames[i] + ",");
        }
        w.WL("};");
        w.WL();

        #endregion

        w.WL("public static bool " + GameIsKnownAndSupportedFuncName + "(" + gameInfo.GameName + " " + gameInfo.GameNameVarCase + ") =>");
        w.IncrementIndent();
        w.WL(gameInfo.GameNameVarCase);
        w.IncrementIndent();
        for (int i = 0; i < Cache.GamesEnum.NotKnownAndSupportedEnumNames.Count; i++)
        {
            string prefix = i == 0 ? "is" : "and";
            string suffix = i == Cache.GamesEnum.NotKnownAndSupportedEnumNames.Count - 1 ? ";" : "";
            w.WL(prefix + " not " + gameInfo.GameName + "." + Cache.GamesEnum.NotKnownAndSupportedEnumNames[i] + suffix);
        }
        w.DecrementIndent();
        w.DecrementIndent();
        w.WL();

        WriteConvertsToFunction(w, gameInfo, "KnownAndSupported", GameIsKnownAndSupportedFuncName);

        w.WL("#endregion");
        w.WL();

        foreach (ListOfAllInstancesOfAGivenParamPerGame list in Cache.GamesEnum.ListsOfAllInstancesOfAGivenParamPerGame)
        {
            string arrayName = "_" + list.Param.ParamName + "_Array";
            WriteParamSection(w, list, gameInfo, arrayName);
        }

        w.WL("#endregion");

        w.CloseClassAndNamespace();

        File.WriteAllText(destFile, w.ToString());
    }
}
