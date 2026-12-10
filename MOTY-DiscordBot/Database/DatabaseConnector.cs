using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;
using MySqlConnector;

namespace MOTY_DiscordBot.Database;

public class DatabaseConnector : IHostedService, IDatabaseAccess
{
    private string _connString;

    public DatabaseConnector(IOptions<DatabaseConfig> options)
    {
        DatabaseConfig _config = options.Value;
        _connString = $"Server={_config.Host};" +
                      $"Port={_config.Port};" +
                      $"Database={_config.Database};" +
                      $"User ID={_config.User};" +
                      $"Password={_config.Password};";
    }

    public async Task StartAsync(CancellationToken stoppingToken) {
        await DatabaseSetup.InitializeDatabase(cmd => ExecuteCommand(cmd));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ExecuteCommand(
        string command, 
        ICollection<MySqlParameter>? parameters = null, 
        Func<MySqlDataReader, Task>? readerCallback = null
    ) {
        await using MySqlConnection conn = new(_connString);
        await conn.OpenAsync();
        await using MySqlCommand sqlCommand = new(command, conn);
        if (parameters != null) {
            foreach (MySqlParameter param in parameters) {
                sqlCommand.Parameters.Add(param);
            }
        }
        await using MySqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
        if (readerCallback != null) {
            await readerCallback.Invoke(reader);
        }
    }

    private async Task<bool> ExecuteCommandCheckModified(
        string command,
        ICollection<MySqlParameter>? parameters = null
    ) {
        bool success = false;
        await ExecuteCommand(
            command + "\nSELECT ROW_COUNT() > 0;",
            parameters,
            async reader => {
                await reader.ReadAsync();
                success = reader[0].Equals(1);
            });
        return success;
    }

    public string DatabaseName => "Primary Database";

    public async Task<bool> AddNominee(ulong userId)
        => await ExecuteCommandCheckModified(
            "INSERT IGNORE INTO nominees (discordID) VALUES (@id);",
            [ new("@id", userId) ]
        );

    public async Task<bool> RemoveNominee(ulong userId)
        => await ExecuteCommandCheckModified(
            "DELETE FROM nominees WHERE discordID = @id;",
            [ new("@id", userId) ]
        );

    public async Task<bool> ClearModsFromNominee(ulong nomineeId)
        => await ExecuteCommandCheckModified(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id;",
            [ new("@id", nomineeId) ]
        );

    public async Task<bool> AddModToNominee(ulong nomineeId, string modId)
        => await ExecuteCommandCheckModified(
            "INSERT IGNORE INTO userMods (nomineeDiscordID, modID)VALUES (@id, @modID);", [
                new("@id", nomineeId),
                new("@modID", modId),
            ]
        );

    public async Task<bool> RemoveModFromNominee(ulong nomineeId, string modId)
        => await ExecuteCommandCheckModified(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id AND modID = @modId;", [
                new("@id", nomineeId),
                new("@modID", modId)
            ]
        );

    public async Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams) {
        bool isNominated = await IsNominee(nomineeId);
        
        if (teams.Count == 0) {
            await ExecuteCommand(
                "DELETE FROM userTeams WHERE nomineeDiscordID = @id;",
                [new("@id", nomineeId)]
            );
            return isNominated;
        }

        List<MySqlParameter> parameters = new(teams.Count + 1);
        List<string> valuePlaceholders = new(teams.Count);
        List<string> teamPlaceholders = new(teams.Count);
        int index = 0;
        foreach(string team in teams) {
            string paramName = $"@team{index++}";
            valuePlaceholders.Add($"(@id, {paramName})");
            teamPlaceholders.Add(paramName);
            parameters.Add(new MySqlParameter(paramName, team));
        }

        string insertValues = string.Join(",\n\t",valuePlaceholders);
        string allowedNames = string.Join(", ", teamPlaceholders);

        parameters.Add(new("@id", nomineeId));
        await ExecuteCommand(
            $"""
             INSERT IGNORE INTO userTeams (nomineeDiscordID, teamName)
             VALUES
                 {insertValues};

             DELETE FROM userTeams WHERE nomineeDiscordID = @id AND teamName NOT IN ({allowedNames});
             """,
            parameters
        );
        return isNominated;
    }

    public async Task AddOrSetModData(string modId, ModData data)
        => await ExecuteCommand(
            """
            INSERT INTO mods (modID, modName, modLink, isTeamProject)
            VALUES (@modID, @modName, @modLink, @isTeamProject)
            ON DUPLICATE KEY UPDATE
                modName = VALUES(modName),
                modLink = VALUES(modLink),
                isTeamProject = VALUES(isTeamProject);
            """, [
                new("@modID", modId),
                new("@modName", data.Name),
                new("@modLink", data.Url),
                new("@isTeamProject", data.TeamProject),
            ]
        );

    public async Task<IReadOnlyCollection<Nominee>> ReadAllNominees() {
        List<Nominee> nominees = new();
        await ExecuteCommand(
            "SELECT ALL discordID, nicknameOverride FROM nominees",
            readerCallback: async reader => {
                while (await reader.ReadAsync()) {
                    ulong userId = reader.GetUInt64("DiscordID");
                    string? nickname = reader.GetStringNullable("nicknameOverride");
                    IReadOnlyList<string> teams = await GetNomineeTeams(userId);
                    IReadOnlyDictionary<string, ModData> mods = await GetNomineeMods(userId);
                    nominees.Add(new Nominee(userId, nickname, mods, teams, 0));
                }
            }
        );
        return nominees;
    }

    public async Task<Nominee?> GetNomineeDataIfNominated(ulong userId) {
        if (!(await IsNominee(userId))) return null;
        IReadOnlyList<string> teams = await GetNomineeTeams(userId);
        IReadOnlyDictionary<string, ModData> mods = await GetNomineeMods(userId);
        int totalScore = await GetNomineeScore(userId);
        return new Nominee(userId, null, mods, teams, totalScore);
    }

    public async Task<bool> IsNominee(ulong userId)
    {
        bool isNominee = false;
        await ExecuteCommand(
            """
            SELECT discordID
            FROM nominees
            WHERE discordID = @id;
            """, [ new("@id", userId) ],
            reader => Task.FromResult(isNominee = reader.HasRows)
        );
        return isNominee;
    }

    private async Task<IReadOnlyList<string>> GetNomineeTeams(ulong userId) {
        List<string> teams = new();
        await ExecuteCommand(
            """
            SELECT teamName
            FROM userTeams
            WHERE nomineeDiscordID = @id;
            """, [ new("@id", userId) ],
            async reader => {
                while (await reader.ReadAsync()) {
                    teams.Add(reader.GetString("teamName"));
                }
            }
        );
        return teams;
    }

    private async Task<IReadOnlyDictionary<string, ModData>> GetNomineeMods(ulong userId) {
        Dictionary<string, ModData> Mods = new();
        await ExecuteCommand(
            """
            SELECT
                m.modID,
                m.modName,
                m.modLink,
                m.isTeamProject
            FROM userMods uM
                JOIN mods m USING (modID)
            WHERE uM.nomineeDiscordID = @id;
            """, [ new("@id", userId) ],
            async reader => {
                while (await reader.ReadAsync()) {
                    string modId = reader.GetString("modID");
                    ModData data = new(
                        reader.GetString("modName"),
                        reader.GetString("modLink"),
                        reader.GetBoolean("isTeamProject")
                    );
                    Mods.Add(modId, data);
                }
            }
        );
        return Mods;
    }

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