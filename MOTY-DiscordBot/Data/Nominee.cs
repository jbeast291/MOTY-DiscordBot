namespace MOTY_DiscordBot.Data;

// the ILists should ideally be IReadonlyCollections but for testing purposes this was way more convenient
// same goes for the dictionary
public record Nominee(ulong UserId, string? Nickname, IReadOnlyDictionary<string,
    ModData> Mods, IReadOnlyList<string> Teams, int Points);