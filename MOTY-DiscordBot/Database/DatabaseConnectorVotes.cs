using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Database;

public partial class DatabaseConnector
{
    private async Task<int> GetNomineeScore(ulong userId) {
        int totalScore = 0;
        await ExecuteCommand(
            """
            With ranked_votes as (
                SELECT
                    vote,
                    ROW_NUMBER() OVER (
                        PARTITION BY voterDiscordID, vote
                        ORDER BY time DESC
                    ) AS rowNumber
                FROM votes
                WHERE nomineeDiscordID = @id
            )
            SELECT
                SUM(
                    CASE vote
                        WHEN 'first'  THEN 3
                        WHEN 'second' THEN 2
                        WHEN 'third'  THEN 1
                    END
                ) AS totalScore
            FROM ranked_votes
            WHERE rowNumber = 1
            ORDER BY totalScore DESC;
            """, [ new("@id", userId) ],
            async reader => {
                await reader.ReadAsync();
                totalScore = reader.GetInt32("totalScore");
            }
        );
        return totalScore;
    }

    public async Task<IReadOnlyCollection<NomineeScores>> GetAllNomineeScores() {
        List<NomineeScores> nomineeScores = new();
        await ExecuteCommand(
            """
            With ranked_votes as (
                SELECT
                    nomineeDiscordID,
                    vote,
                    ROW_NUMBER() OVER (
                        PARTITION BY voterDiscordID, vote
                        ORDER BY time DESC
                        ) AS rowNumber
                FROM votes
            )
            SELECT
                nomineeDiscordID,
                SUM(
                    CASE vote
                        WHEN 'first'  THEN 3
                        WHEN 'second' THEN 2
                        WHEN 'third'  THEN 1
                    END
                ) AS totalScore,
                COUNT(CASE WHEN vote = 'first'  THEN 1 END) AS firstVotes,
                COUNT(CASE WHEN vote = 'second' THEN 1 END) AS secondVotes,
                COUNT(CASE WHEN vote = 'third'  THEN 1 END) AS thirdVotes
            FROM ranked_votes
            WHERE rowNumber = 1
            GROUP BY nomineeDiscordID
            ORDER BY totalScore DESC;
            """,
            readerCallback: async reader => {
                while (await reader.ReadAsync()) {
                    nomineeScores.Add(new NomineeScores(
                        reader.GetUInt64("nomineeDiscordID"),
                        reader.GetInt32("totalScore"),
                        reader.GetInt32("firstVotes"),
                        reader.GetInt32("secondVotes"),
                        reader.GetInt32("thirdVotes")
                    ));
                }
            }
        );
        return nomineeScores;
    }

    public async Task<IReadOnlyCollection<Ballot>> ReadAllBallots()
    {
        List<Ballot> ballots = new();
        await ExecuteCommand(
            """
            WITH ranked_votes AS (
                SELECT
                    voterDiscordID,
                    nomineeDiscordID,
                    vote,
                    ROW_NUMBER() OVER (
                        PARTITION BY voterDiscordID, vote
                        ORDER BY time DESC
                    ) AS rowNumber
                FROM votes
            )
            SELECT
                voterDiscordID,
                MAX(CASE WHEN vote = 'first'  THEN nomineeDiscordID END) AS latestFirst,
                MAX(CASE WHEN vote = 'second' THEN nomineeDiscordID END) AS latestSecond,
                MAX(CASE WHEN vote = 'third'  THEN nomineeDiscordID END) AS latestThird
            FROM ranked_votes
            WHERE rowNumber = 1
            GROUP BY voterDiscordID;
            """,
            readerCallback: async reader => {
                while (await reader.ReadAsync()) {
                    ballots.Add(new Ballot(
                        reader.GetUInt64("voterDiscordID"),
                        reader.GetUInt64Nullable("latestFirst") ?? 0,
                        reader.GetUInt64Nullable("latestSecond") ?? 0,
                        reader.GetUInt64Nullable("latestThird") ?? 0
                    ));
                }
            }
        );
        return ballots;
    }

    // DO NOT CHANGE THESE NAMES WITHOUT UPDATING THE TABLES
    private enum SQLVoteType {
        first,
        second,
        third
    }

    private async Task<VoteResult> CastVote(ulong voter, ulong nominee, SQLVoteType type)
    {
        //TODO: VoteResult.Changed or whatever
        if(!IsVotingPeriodOngoing()) return VoteResult.VotingPeriodOver;
        if(!(await IsNominee(nominee))) return VoteResult.NotNominated;
        await ExecuteCommand(
            """
            INSERT INTO votes (nomineeDiscordID, voterDiscordID, vote)
            VALUES (@nomineeDiscordID, @voterDiscordID, @voteType);
            """, [
                new("@nomineeDiscordID", nominee),
                new("@voterDiscordID", voter),
                new("@voteType", type.ToString())
            ]
        );
        return VoteResult.VotedSuccessfully;
    }

    public async Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee)
        => await CastVote(voter, nominee, SQLVoteType.first);

    public async Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee)
        => await CastVote(voter, nominee, SQLVoteType.second);

    public async Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee)
        => await CastVote(voter, nominee, SQLVoteType.third);

    public async Task<Ballot?> GetBallot(ulong userId) {
        Ballot? ballot = null;
        await ExecuteCommand(
            """
            WITH ranked_votes AS (
                SELECT
                    nomineeDiscordID,
                    vote,
                    ROW_NUMBER() OVER (
                        PARTITION BY vote
                        ORDER BY time DESC
                    ) AS rowNumber
                FROM votes
                WHERE voterDiscordID = @id
            )
            SELECT
                MAX(CASE WHEN vote = 'first'  THEN nomineeDiscordID END) AS latestFirst,
                MAX(CASE WHEN vote = 'second' THEN nomineeDiscordID END) AS latestSecond,
                MAX(CASE WHEN vote = 'third'  THEN nomineeDiscordID END) AS latestThird
            FROM ranked_votes
            WHERE rowNumber = 1;
            """, [ new("@id", userId) ],
            async reader => {
                if(await reader.ReadAsync());
                ballot = new Ballot(
                    userId,
                    reader.GetUInt64Nullable("latestFirst") ?? 0,
                    reader.GetUInt64Nullable("latestSecond") ?? 0,
                    reader.GetUInt64Nullable("latestThird") ?? 0
                );
            }
        );
        return ballot;
    }

    private static bool IsVotingPeriodOngoing() 
        => DateTime.Now <= new DateTime(2026, 12, 30);
}