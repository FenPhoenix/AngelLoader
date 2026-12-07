#if ENABLE_T1R
//#define TESTING

using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AL_Common;

public static partial class Common
{
    public static (bool Success, string Title, string Author, Dictionary<string, string>? Description)
    GetCampaignInfo(Stream stream, bool getDescription)
    {
        string title = "";
        string author = "";
        Dictionary<string, string>? descriptionDict = null;

        var fail = (false, "", "", (Dictionary<string, string>?)null);

        try
        {
            using JsonDocument document = JsonDocument.Parse(stream);
            JsonElement root = document.RootElement;
            try
            {
                if (root.TryGetProperty("title", out JsonElement titleElement) &&
                    titleElement.ValueKind == JsonValueKind.String)
                {
                    title = titleElement.GetString() ?? "";
                }
            }
            catch
            {
                title = "";
            }

            try
            {
                if (root.TryGetProperty("author", out JsonElement authorElement) &&
                    authorElement.ValueKind == JsonValueKind.String)
                {
                    author = authorElement.GetString() ?? "";
                }
            }
            catch
            {
                author = "";
            }

            if (getDescription)
            {
                try
                {
                    if (root.TryGetProperty("description", out JsonElement descriptionElement) &&
                        descriptionElement.ValueKind == JsonValueKind.Object)
                    {
                        foreach (JsonProperty item in descriptionElement.EnumerateObject())
                        {
                            if (item.Value.ValueKind == JsonValueKind.String)
                            {
                                descriptionDict ??= new();
                                descriptionDict[item.Name] = item.Value.GetString() ?? "";
                            }
                        }
                    }
                }
                catch
                {
                    descriptionDict = null;
                }
            }
        }
        catch
        {
            return fail;
        }

#if TESTING
        System.Diagnostics.Trace.WriteLine(title);
        System.Diagnostics.Trace.WriteLine(author);
        if (descriptionDict != null)
        {
            foreach (KeyValuePair<string, string> item in descriptionDict)
            {
                System.Diagnostics.Trace.WriteLine(item.Key + ": " + item.Value);
            }
        }
#endif

        if (title.IsEmpty() && author.IsEmpty() &&
            (!getDescription || descriptionDict == null || descriptionDict.Count == 0))
        {
            return fail;
        }

        return (true, title, author, descriptionDict);
    }
}
#endif
