namespace MOTY_DiscordBot;

public static class IDParser
{
    public static bool TryParseModId(string modurl, out string id)
        => TryParseNexusModsId(modurl, out id) ||
           TryParseGithubId(modurl, out id);

    //https://www.nexusmods.com/subnautica/mods/4431
    private static bool TryParseNexusModsId(string nexusModsUrl, out string id)
    {
        id = string.Empty;
        try {
            if (!nexusModsUrl.Contains("nexusmods", StringComparison.InvariantCultureIgnoreCase)) return false;
            string[] path = nexusModsUrl.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (path.Length < 5) return false;
            if (!int.TryParse(path[^1], out var modId)) return false;
            string gameName = path[^3];
            if (string.IsNullOrEmpty(gameName)) return false;
            id = $"nexus:{gameName}:{modId}";
            return true;
        } catch (Exception e) {
            Console.WriteLine($"Exception thrown while parsing mod URL (URL: '{nexusModsUrl}'):\n" + e);
            return false;
        }
    }

    //https://github.com/Esper89/Subnautica-TerrainPatcher
    private static bool TryParseGithubId(string githubUrl, out string id)
    {
        id = string.Empty;
        try {
            if (!githubUrl.Contains("github", StringComparison.InvariantCultureIgnoreCase)) return false;
            string[] path = githubUrl.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (path.Length < 4) return false;
            string userName = path[2];
            string repository = path[3];
            id = $"github:{userName}:{repository}";
            return true;
        } catch (Exception e) {
            Console.WriteLine($"Exception thrown while parsing mod URL (URL: '{githubUrl}'):\n" + e);
            return false;
        }
    }
}