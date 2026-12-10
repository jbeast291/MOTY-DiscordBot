namespace MOTY_DiscordBot.Data;

public record NomineeScores(ulong UserId, int totalScore, int firstVotes, int secondVotes, int thirdVotes);