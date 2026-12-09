namespace MOTY_DiscordBot;

public static class ModUtils
{
    public static bool TryParseNexusModId(string nexusModsUrl, out string id)
    {
        id = string.Empty;
        try
        {
            if (!nexusModsUrl.Contains("nexusmods", StringComparison.InvariantCultureIgnoreCase)) return false;
            var path = nexusModsUrl.Split('/');
            if (path.Length < 2) return false;
            if (!int.TryParse(path[^1], out var modId)) return false;
            string gameName = path[^2];
            if (string.IsNullOrEmpty(gameName)) return false;
            id = $"nexus:{gameName}:{modId}";
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Exception thrown while parsing mod URL (URL: '{nexusModsUrl}'):\n" + e);
            return false;
        }
    }
}