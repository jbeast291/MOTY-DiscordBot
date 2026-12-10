using System.Text.Json;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Extraction;

public class GameModDataExtractor(IDatabaseAccess database)
{
    public async Task<bool> AddDataToDatabase(string jsonFileModData)
    {
        if (!TryParseJson(jsonFileModData, out var result)) return false;
        foreach (var entry in result)
        {
            ulong nominee = entry.Key;
            await database.AddNominee(nominee);
            foreach (var authorMod in entry.Value.Mods)
            {
                if (!ModUtils.TryParseNexusModId(authorMod.Url, out var id))
                    throw new InvalidDataException("Couldn't parse mod ID from URL: " + authorMod.Url);
                await database.AddOrSetModData(id, new ModData(authorMod.Name, authorMod.Url, false));
                await database.AddModToNominee(entry.Key, id);
            }
        }

        return true;
    }
    
    private bool TryParseJson(string json, out Dictionary<ulong, AuthorSourceData> data)
    {
        Dictionary<ulong, AuthorSourceData>? result;
        try
        {
            result = JsonSerializer.Deserialize<Dictionary<ulong, AuthorSourceData>>(json);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            data = null;
            return false;
        }

        data = result!;
        return result != null;
    }
}