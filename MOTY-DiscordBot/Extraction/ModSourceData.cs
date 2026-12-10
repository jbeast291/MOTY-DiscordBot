using System.Text.Json.Serialization;

namespace MOTY_DiscordBot.Extraction;

[Serializable]
public record ModSourceData
{
    [JsonInclude] public required string Name;
    [JsonInclude] public required string Url;

    public ModSourceData() { }

    public ModSourceData(string name, string url)
    {
        Name = name;
        Url = url;
    }
}