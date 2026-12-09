namespace MOTY_DiscordBot.Data;

public record Ballot(ulong Owner, ulong FirstChoice, ulong SecondChoice, ulong ThirdChoice);