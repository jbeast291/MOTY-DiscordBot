using System.Text.Json.Serialization;

namespace MOTY_DiscordBot.Extraction;

[Serializable]
public record AuthorSourceData
{
    [JsonInclude] public string Name;
    [JsonInclude] public string Url;
    [JsonInclude] public List<AuthorSourceData> Mods = [];
    
    public AuthorSourceData() { }

    public AuthorSourceData(string name, string url, List<AuthorSourceData> mods)
    {
        Name = name;
        Url = url;
        Mods = mods;
    }
}