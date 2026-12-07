using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using FenGen.Forms;
using JetBrains.Annotations;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FenGen;

internal static partial class Misc
{
    private static readonly CSharpParseOptions _parseOptions = new(
        languageVersion: LanguageVersion.Latest,
        documentationMode: DocumentationMode.None,
        SourceCodeKind.Regular);

    // Try to make Roslyn be as non-slow as possible. It's still going to be slow, but hey...
    internal static SyntaxTree ParseTextFast(string text) => CSharpSyntaxTree.ParseText(text, _parseOptions);

    #region Common gen utils

    private static string ToStringGenFriendly(this object? obj)
    {
        return obj is bool boolean ? boolean ? "true" : "false" : obj?.ToString() ?? "";
    }

    internal static string GetTypeName(this object? obj) => obj?.GetType().Name ?? "";

    internal static void WriteListBody<T>(
        CodeWriters.IndentingWriter w,
        List<T> list,
        bool addQuotes = false,
        bool isEnum = false)
    {
        string quote = addQuotes ? "\"" : "";

        w.WL("{");
        for (int i = 0; i < list.Count; i++)
        {
            T item = list[i];
            w.WL(quote + item.ToStringGenFriendly() + quote + ",");
        }
        w.WL("}" + (isEnum ? "" : ";"));
        w.WL();
    }

    internal static void WriteListBody_GameEnum(
    CodeWriters.IndentingWriter w,
    ListOfAllInstancesOfAGivenParamPerGame list,
    bool addQuotes = false,
    bool isEnum = false)
    {
        string quote = addQuotes ? "\"" : "";

        w.WL("{");
        for (int i = 0; i < list.Count; i++)
        {
            GameParamInstance item = list[i];
            w.WL(quote + item.ParamValue + quote + ",");
        }
        w.WL("}" + (isEnum ? "" : ";"));
        w.WL();
    }

    internal static void WriteDictionaryBody(
        CodeWriters.IndentingWriter w,
        List<string> keys,
        List<string> values,
        bool keysQuoted = false,
        bool valuesQuoted = false)
    {
        string keyQuote = keysQuoted ? "\"" : "";
        string valueQuote = valuesQuoted ? "\"" : "";

        w.WL("{");
        for (int i = 0; i < keys.Count; i++)
        {
            string key = keys[i];
            string value = values[i];
            w.WL("{ " + keyQuote + key + keyQuote + ", " + valueQuote + value + valueQuote + " },");
        }
        w.WL("};");
        w.WL();
    }

    private static (string CodeBlock, bool FileScopedNamespace)
    GetCodeBlock(string file, string genAttr)
    {
        string code = File.ReadAllText(file);
        SyntaxTree tree = ParseTextFast(code);

        bool fileScopedNamespace = false;

        var nodes = tree.GetCompilationUnitRoot().DescendantNodesAndSelf();
        foreach (SyntaxNode n in nodes)
        {
            if (n is BaseNamespaceDeclarationSyntax)
            {
                fileScopedNamespace = n is FileScopedNamespaceDeclarationSyntax;
                break;
            }
        }

        var (member, _) = GetAttrMarkedItem(tree, SyntaxKind.ClassDeclaration, genAttr);
        var targetClass = (ClassDeclarationSyntax)member;

        string targetClassString = targetClass.ToString();
        string classDeclLine = targetClassString.Substring(0, targetClassString.IndexOf('{'));

        code = code
            .Substring(0, targetClass.GetLocation().SourceSpan.Start + classDeclLine.Length)
            .TrimEnd() + "\r\n";

        return (code, fileScopedNamespace);
    }

    internal static CodeWriters.IndentingWriter GetWriterForClass(string destFile, string classAttribute)
    {
        (string codeBlock, bool fileScopedNamespace) = GetCodeBlock(destFile, classAttribute);
        var w = new CodeWriters.IndentingWriter(startingIndent: fileScopedNamespace ? 0 : 1, fileScopedNamespace);
        w.AppendRawString(codeBlock);
        w.WL("{");
        return w;
    }

    [PublicAPI]
    internal static bool HasAttribute(MemberDeclarationSyntax member, string attrName)
    {
        SeparatedSyntaxList<AttributeSyntax> attributes;
        if (member.AttributeLists.Count > 0 &&
            (attributes = member.AttributeLists[0].Attributes).Count > 0)
        {
            for (int i = 0; i < attributes.Count; i++)
            {
                if (GetAttributeName(attrName, attributes[i].Name.ToString()))
                {
                    return true;
                }
            }
        }

        return false;
    }

    [PublicAPI]
    internal static (MemberDeclarationSyntax Member, AttributeSyntax Attribute)
    GetAttrMarkedItem(SyntaxTree tree, SyntaxKind syntaxKind, string attrName)
    {
        var attrMarkedItems = new List<MemberDeclarationSyntax>();
        AttributeSyntax? retAttr = null;

        var nodes = tree.GetCompilationUnitRoot().DescendantNodesAndSelf();
        foreach (SyntaxNode n in nodes)
        {
            if (!n.IsKind(syntaxKind)) continue;

            var item = (MemberDeclarationSyntax)n;
            foreach (var attrList in item.AttributeLists)
            {
                foreach (var attr in attrList.Attributes)
                {
                    if (GetAttributeName(attr.Name.ToString(), attrName))
                    {
                        attrMarkedItems.Add(item);
                        retAttr = attr;
                    }
                }
            }
        }

        if (attrMarkedItems.Count > 1)
        {
            ThrowErrorAndTerminate("Multiple uses of attribute '" + attrName + "'.");
        }
        else if (attrMarkedItems.Count == 0)
        {
            ThrowErrorAndTerminate("No uses of attribute '" + attrName + "'.");
        }

        return (attrMarkedItems[0], retAttr!);
    }

    internal sealed class AttrMarkedItem
    {
        internal readonly MemberDeclarationSyntax Member;
        internal readonly List<AttributeSyntax> Attributes = new();

        internal AttrMarkedItem(MemberDeclarationSyntax member)
        {
            Member = member;
        }
    }

    [PublicAPI]
    internal static List<AttrMarkedItem>
    GetAttrMarkedItems(SyntaxTree tree, SyntaxKind syntaxKind, params string[] attrNames)
    {
        var ret = new List<AttrMarkedItem>();

        var nodes = tree.GetCompilationUnitRoot().DescendantNodesAndSelf();
        foreach (SyntaxNode n in nodes)
        {
            if (!n.IsKind(syntaxKind)) continue;

            var item = (MemberDeclarationSyntax)n;
            foreach (var attrList in item.AttributeLists)
            {
                if (attrList.Attributes.Count > 0)
                {
                    var attrMarkedItem = new AttrMarkedItem(item);
                    ret.Add(attrMarkedItem);

                    foreach (var attr in attrList.Attributes)
                    {
                        foreach (string attrName in attrNames)
                        {
                            if (GetAttributeName(attr.Name.ToString(), attrName))
                            {
                                attrMarkedItem.Attributes.Add(attr);
                            }
                        }
                    }
                }
            }
        }

        return ret;
    }

    /// <summary>
    /// Matches an attribute, ignoring the "Attribute" suffix if it exists in either string
    /// </summary>
    /// <param name="name"></param>
    /// <param name="match"></param>
    /// <returns></returns>
    [PublicAPI]
    internal static bool GetAttributeName(string name, string match)
    {
        int index;
        while ((index = match.IndexOf('.')) > -1)
        {
            match = match.Substring(index + 1);
        }

        // We have to handle this quirk where you can leave off the "Attribute" suffix - Roslyn won't handle
        // it for us
        const string attr = "Attribute";

        if (match.EndsWithO(attr)) match = match.Substring(0, match.LastIndexOf(attr, StringComparison.Ordinal));
        if (name.EndsWithO(attr)) name = name.Substring(0, name.LastIndexOf(attr, StringComparison.Ordinal));

        return name == match;
    }

    #endregion

    #region Throw and terminate

    // Needed because on Framework, Environment.Exit() is not marked with a [DoesNotReturn] attribute itself.
#pragma warning disable CS8763 // A method marked [DoesNotReturn] should not return.
    [ContractAnnotation("=> halt")]
    [DoesNotReturn]
    internal static void ThrowErrorAndTerminate(string message)
    {
        Trace.WriteLine("FenGen: " + message + "\r\nTerminating FenGen.");
        MessageBox.Show(message + "\r\n\r\nExiting.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Environment.Exit(-999);
    }

    [ContractAnnotation("=> halt")]
    [DoesNotReturn]
    internal static void ThrowErrorAndTerminate(Exception ex)
    {
        Trace.WriteLine("FenGen: " + ex + "\r\nTerminating FenGen.");
        using (var f = new ExceptionBox(ex.ToString())) f.ShowDialog();
        Environment.Exit(-999);
    }
#pragma warning restore CS8763

    #endregion

    /// <summary>
    /// Returns an array of type <typeparamref name="T"/> with all elements initialized to non-null.
    /// Because even with the whole nullable reference types ballyhoo,
    /// you still get nulls-by-default in arrays with nary a warning whatsoever.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="length"></param>
    internal static T[] InitializedArray<T>(int length) where T : new()
    {
        T[] ret = new T[length];
        for (int i = 0; i < length; i++)
        {
            ret[i] = new T();
        }
        return ret;
    }

    internal static void WriteXml(XmlDocument xml)
    {
        List<string> lines;
        using (var strW = new StringWriter())
        {
            var settings = new XmlWriterSettings { Encoding = Encoding.UTF8, OmitXmlDeclaration = true };
            using (var xmlWriter = XmlWriter.Create(strW, settings))
            {
                xml.Save(xmlWriter);
            }

            lines = strW
                .ToString()
                .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                .ToList();
        }

        // Remove consecutive whitespace lines (leaving only one-in-a-row at most).
        // This gets rid of the garbage left behind from removing the old nodes (whitespace lines).
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].IsWhiteSpace())
            {
                for (int j = i + 1; j < lines.Count; j++)
                {
                    if (lines[j].IsWhiteSpace())
                    {
                        lines.RemoveAt(j);
                        j--;
                        i--;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        using var sw = new StreamWriter(Core.ALProjectFile, append: false, Encoding.UTF8);
        for (int i = 0; i < lines.Count; i++)
        {
            if (i == lines.Count - 1)
            {
                sw.Write(lines[i]);
            }
            else
            {
                sw.WriteLine(lines[i]);
            }
        }
    }

    /*
    @NET5: Modern .NETs can potentially elide fully qualified type paths in their designer generated code
    This might only happen with global usings? Not sure.
    Anyway, we abstract all type name checks to account for either having the prefix or not, otherwise a lot of
    bloat would fail to be removed if the types had no qualifiers.
    */
    internal static string RemoveTypeQualifier(this string str, string qualifier)
    {
        if (!qualifier.EndsWithO(".")) qualifier += ".";
        return str.StartsWithO(qualifier) ? str.Substring(qualifier.Length) : str;
    }

    internal static bool TypeEquals(this string str, string qualifier, string typeName)
    {
        if (!qualifier.EndsWithO(".")) qualifier += ".";
        return str == typeName || str == qualifier + typeName;
    }
    internal static bool TypeStartsWith(this string str, string qualifier, string typeName)
    {
        if (!qualifier.EndsWithO(".")) qualifier += ".";
        return str.StartsWithO(typeName) || str.StartsWithO(qualifier + typeName);
    }

    internal static string RemoveThis(this string str)
    {
        return str.StartsWithO("this.") ? str.Substring(5) : str;
    }

    #region TryParse Invariant

    extension(float)
    {
        /// <summary>
        /// Calls <see langword="float"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Float"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="float"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out float result)
        {
            if (float.TryParse(s, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    extension(double)
    {
        /// <summary>
        /// Calls <see langword="double"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Float"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="double"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out double result)
        {
            if (double.TryParse(s, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    extension(int)
    {
        /// <summary>
        /// Calls <see langword="int"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Integer"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="int"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out int result)
        {
            if (int.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    extension(uint)
    {
        /// <summary>
        /// Calls <see langword="uint"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Integer"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="uint"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out uint result)
        {
            if (uint.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    extension(long)
    {
        /// <summary>
        /// Calls <see langword="long"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Integer"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="long"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out long result)
        {
            if (long.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    extension(ulong)
    {
        /// <summary>
        /// Calls <see langword="ulong"/>.TryParse(<paramref name="s"/>, <see cref="NumberStyles.Integer"/>, <see cref="NumberFormatInfo.InvariantInfo"/>, out <see langword="ulong"/> <paramref name="result"/>);
        /// </summary>
        /// <param name="s">A string representing a number to convert.</param>
        /// <param name="result"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryParseInvariant(string s, out ulong result)
        {
            if (ulong.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
            {
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }
    }

    #endregion

    internal static string GetStringParamValue(AttributeSyntax attrSyntax, int argIndex)
    {
        ExpressionSyntax arg0Exp = attrSyntax.ArgumentList!.Arguments[argIndex].Expression;

        if (arg0Exp is InvocationExpressionSyntax ies &&
            ies.ChildNodes().First() is IdentifierNameSyntax ins)
        {
            if (ins.Identifier.ToString() == "nameof")
            {
                SyntaxNode? argSyntax = ies.ChildNodes().FirstOrDefault(static x => x is ArgumentListSyntax);
                if (argSyntax is ArgumentListSyntax { Arguments.Count: 1 } als)
                {
                    return als.Arguments[0].Expression.ToString();
                }
            }
        }

        return ((LiteralExpressionSyntax)arg0Exp).Token.ValueText;
    }

    internal static bool GetBoolParamValue(AttributeSyntax attrSyntax, int argIndex)
    {
        return
            (bool)((LiteralExpressionSyntax)attrSyntax.ArgumentList!.Arguments[argIndex].Expression).Token
            .Value!;
    }

    internal const string GameIsKnownAndSupportedFuncName = "GameIsKnownAndSupported";
    internal const string ConvertsToKnownAndSupportedFuncName = "ConvertsToKnownAndSupported";

    internal static void WriteArrayAndGetter(
        CodeWriters.IndentingWriter w,
        GameInfo gameInfo,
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
        w.WL("public static " + typeName + " " + getterName + "(" + gameInfo.GameIndexName + " index) => " + arrayName + "[(" + Cache.GamesEnum.EnumType + ")index];");
        w.WL();
        if (addRegion)
        {
            w.WL("#endregion");
            w.WL();
        }
    }

    internal static void WriteGetterForGameNonIndex(
        CodeWriters.IndentingWriter w,
        GameInfo gameInfo,
        string getterName)
    {
        w.WL("public static bool " + getterName + "(" + gameInfo.GameName + " " + gameInfo.GameNameVarCase + ") =>");
        w.IncrementIndent();
        w.WL(gameInfo.GameNameVarCase + "." + ConvertsToKnownAndSupportedFuncName + "(out " + gameInfo.GameIndexName + " " + gameInfo.GameIndexNameVarCase + ") &&");
        w.WL(getterName + "(" + gameInfo.GameIndexNameVarCase + ");");
        w.DecrementIndent();
        w.WL();
    }

    internal static void WriteConvertsToFunction(
        CodeWriters.IndentingWriter w,
        GameInfo gameInfo,
        string convertsToSuffix,
        string getterName)
    {
        w.WL("public static bool ConvertsTo" + convertsToSuffix + "(this " + gameInfo.GameName + " " + gameInfo.GameNameVarCase + ", out " + gameInfo.GameIndexName + " " + gameInfo.GameIndexNameVarCase + ")");
        w.WL("{");
        w.WL("if (" + getterName + "(" + gameInfo.GameNameVarCase + "))");
        w.WL("{");
        w.WL(gameInfo.GameIndexNameVarCase + " = " + gameInfo.GameToGameIndexFuncName + "(" + gameInfo.GameNameVarCase + ");");
        w.WL("return true;");
        w.WL("}");
        w.WL("else");
        w.WL("{");
        w.WL(gameInfo.GameIndexNameVarCase + " = default;");
        w.WL("return false;");
        w.WL("}");
        w.WL("}");
        w.WL();
    }

    internal static void WriteConvertsToKnownButNotFunction(
        CodeWriters.IndentingWriter w,
        GameInfo gameInfo,
        string convertsToSuffix,
        string getterName)
    {
        w.WL("public static bool ConvertsToKnownButNot" + convertsToSuffix + "(this " + gameInfo.GameName + " " + gameInfo.GameNameVarCase + ", out " + gameInfo.GameIndexName + " " + gameInfo.GameIndexNameVarCase + ")");
        w.WL("{");
        w.WL("if (" + GameIsKnownAndSupportedFuncName + "(" + gameInfo.GameNameVarCase + ") && !" + getterName + "(" + gameInfo.GameNameVarCase + "))");
        w.WL("{");
        w.WL(gameInfo.GameIndexNameVarCase + " = " + gameInfo.GameToGameIndexFuncName + "(" + gameInfo.GameNameVarCase + ");");
        w.WL("return true;");
        w.WL("}");
        w.WL("else");
        w.WL("{");
        w.WL(gameInfo.GameIndexNameVarCase + " = default;");
        w.WL("return false;");
        w.WL("}");
        w.WL("}");
        w.WL();
    }

    internal static void WriteBoolSection(
        CodeWriters.IndentingWriter w,
        GameInfo gameInfo,
        string arrayName,
        string getterName,
        string convertsToSuffix,
        ListOfAllInstancesOfAGivenParamPerGame boolsList)
    {
        w.WL("#region " + getterName);
        w.WL();
        WriteArrayAndGetter(w, gameInfo, arrayName, getterName, boolsList, addQuotes: false, addRegion: false);
        WriteGetterForGameNonIndex(w, gameInfo, getterName);
        WriteConvertsToFunction(w, gameInfo, convertsToSuffix, getterName);
        WriteConvertsToKnownButNotFunction(w, gameInfo, convertsToSuffix, getterName);
        w.WL("#endregion");
        w.WL();
    }

    internal static bool ConstantEnabled(string tag, string value)
    {
        try
        {
            string propsFile = Path.Combine(Core.ALSolutionPath, "Directory.Build.props");
            if (!File.Exists(propsFile)) return false;

            XmlDocument xml = new();
            xml.Load(propsFile);

            XmlNodeList enableT1RTags = xml.GetElementsByTagName(tag);
            if (enableT1RTags.Count == 0) return false;

            string[] values = enableT1RTags[0].InnerText.Split(';');
            return values.FirstOrDefault(x => x == value) != null;
        }
        catch
        {
            return false;
        }
    }
}
