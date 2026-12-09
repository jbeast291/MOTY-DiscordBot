namespace MOTY_DiscordBot.Data;

// the ILists should ideally be IReadonlyCollections but for testing purposes this was way more convenient
public record Nominee(ulong UserId, string? Nickname, IList<Mod> Mods, IList<string> Teams, int Points);