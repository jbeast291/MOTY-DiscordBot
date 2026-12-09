namespace MOTY_DiscordBot.Data;

public record Nominee(ulong UserId, string? Nickname, string[]? Mods, string[]? Teams, int Points);