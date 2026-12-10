#if ENABLE_T1R
//#define TESTING

using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace AL_Common;

public static partial class Common
{
    public static (bool Success, string Title, string Author, Dictionary<string, string>? Description)
    GetCampaignInfo(StreamReaderCustom.SRC_Wrapper sr, bool getDescription)
    {
        var fail = (false, "", "", (Dictionary<string, string>?)null);

        string title = "";
        string author = "";
        Dictionary<string, string>? descriptionDict = null;

        try
        {
            string jsonText = sr.Reader.ReadToEnd();

            JObject jo = JObject.Parse(jsonText);

            JToken? titleToken = jo.SelectToken("title");
            if (titleToken != null)
            {
                title = titleToken.ToString();
            }
            JToken? authorToken = jo.SelectToken("author");
            if (authorToken != null)
            {
                author = authorToken.ToString();
            }

            if (getDescription)
            {
                descriptionDict =
                    jo
                    .SelectToken("description")?
                    .ToObject<Dictionary<string, string>>() ?? null;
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
