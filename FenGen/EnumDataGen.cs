using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static FenGen.Misc;

namespace FenGen;

internal static class EnumDataGen
{
    internal static void Generate(string destFile)
    {
        var enumDataList = ReadSourceFiles();
        WriteDestFile(enumDataList, destFile);
    }

    private sealed class EnumData
    {
        internal readonly string Name;
        internal readonly List<string> ItemNames = new();
        internal bool GenerateCount;
        internal int CountPlusOrMinus;
        internal bool GenerateNames;
        internal bool GenerateEnumeratedArrayMethod;

        public EnumData(string name) => Name = name;
    }

    private static List<EnumData> ReadSourceFiles()
    {
        var ret = new List<EnumData>();

        List<string> sourceFiles = Cache.TypeSourceFiles;

        foreach (string sourceFile in sourceFiles)
        {
            string code = File.ReadAllText(sourceFile);
            SyntaxTree tree = ParseTextFast(code);

            List<AttrMarkedItem> attrMarkedItems = GetAttrMarkedItems(
                tree,
                SyntaxKind.EnumDeclaration,
                GenAttributes.FenGenEnumCount,
                GenAttributes.FenGenEnumNames,
                GenAttributes.FenGenEnumumeratedArray);

            foreach (AttrMarkedItem attrMarkedItem in attrMarkedItems)
            {
                var enumMember = (EnumDeclarationSyntax)attrMarkedItem.Member;
                var enumData = new EnumData(enumMember.Identifier.ToString());

                foreach (var enumSyntaxMember in enumMember.Members)
                {
                    enumData.ItemNames.Add(enumSyntaxMember.Identifier.ToString());
                }

                foreach (AttributeSyntax attr in attrMarkedItem.Attributes)
                {
                    if (GetAttributeName(attr.Name.ToString(), GenAttributes.FenGenEnumCount))
                    {
                        enumData.GenerateCount = true;
                        if (attr.ArgumentList is { Arguments.Count: 1 })
                        {
                            string tempStr = attr.ArgumentList.Arguments[0].ToString();
                            if (int.TryParseInvariant(tempStr, out int result))
                            {
                                enumData.CountPlusOrMinus = result;
                            }
                        }
                    }
                    else if (GetAttributeName(attr.Name.ToString(), GenAttributes.FenGenEnumNames))
                    {
                        enumData.GenerateNames = true;
                    }
                    else if (GetAttributeName(attr.Name.ToString(), GenAttributes.FenGenEnumumeratedArray))
                    {
                        enumData.GenerateEnumeratedArrayMethod = true;
                    }
                }

                ret.Add(enumData);
            }
        }

        // Write in a deterministic order to prevent spurious changes in the generated code if it happens to get
        // the source enums in a different order.
        ret = ret.OrderBy(x => x.Name).ToList();

        return ret;
    }

    private static void WriteDestFile(List<EnumData> enumDataList, string destFile)
    {
        var w = GetWriterForClass(destFile, GenAttributes.FenGenEnumDataDestClass);

        foreach (var enumData in enumDataList)
        {
            if (enumData.GenerateCount)
            {
                w.WL("public const int " + enumData.Name + "Count = " + (enumData.ItemNames.Count + enumData.CountPlusOrMinus).ToStrInv() + ";");
            }
            if (enumData.GenerateNames)
            {
                w.WL("public static readonly string[] " + enumData.Name + "Names =");
                w.WL("{");
                for (int itemNameI = 0; itemNameI < enumData.ItemNames.Count; itemNameI++)
                {
                    string itemName = enumData.ItemNames[itemNameI];
                    w.WL("\"" + itemName + "\",");
                }
                w.WL("};");
            }
        }

        w.WL();
        w.WL("// We want to be able to assign items to an enum-specified index in an array, while also still receiving a");
        w.WL("// compile-time error if the item count is not exactly as specified. This is the closest we can get short of");
        w.WL("// writing a custom analyzer. It incurs two array allocations instead of one (the one you pass in and the one");
        w.WL("// you get back), but the time cost is minimal (300µs first time, 0-to-a-rounding-error thereafter).");
        w.WL();
        w.WL("// All enums are cast to int because that's the largest type that can be an array index, so no need to go");
        w.WL("// larger.");

        WriteEnumeratedArrayMethod(w, Cache.GamesEnum.GameIndexName);

        foreach (var enumData in enumDataList)
        {
            if (enumData.GenerateEnumeratedArrayMethod)
            {
                WriteEnumeratedArrayMethod(w, enumData.Name);
            }
        }

        w.CloseClassAndNamespace();

        File.WriteAllText(destFile, w.ToString());
    }

    internal static void WriteEnumeratedArrayMethod(CodeWriters.IndentingWriter w, string enumName)
    {
        w.WL();
        w.WL("internal static TValue[] GetEnumeratedArray<TValue>((" + enumName + ", TValue)[] inArray)");
        w.WL("{");
        w.WL("TValue[] retArray = new TValue[inArray.Length];");
        w.WL("for (int i = 0; i < inArray.Length; i++)");
        w.WL("{");
        w.WL("(" + enumName + " key, TValue value) = inArray[i];");
        w.WL("retArray[(int)key] = value;");
        w.WL("}");
        w.WL("return retArray;");
        w.WL("}");
    }
}
