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

    public async Task StartAsync(CancellationToken stoppingToken)
    {
        await DatabaseSetup.InitializeDatabase(cmd => ExecuteCommand(cmd));
        await AddNominee(709094924691439637);
        await AddOrSetModData("someid", new ModData("Terrain Patcher", "tp.jbeast.cloud", true));
        await AddOrSetModData("someid2", new ModData("Terrain Patcher 2", "tp2.jbeast.cloud", true));
        await AddModToNominee(709094924691439637, "someid");
        await AddModToNominee(709094924691439637, "someid2");
        await SetNomineeTeams(709094924691439637, ["TRP", "BTW", "COTV"]);
        await GetNomineeDataIfNominated(709094924691439637);
        await ReadAllNominees();
        //Console.WriteLine(await RemoveNominee(709094924691439637));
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
        if (teams.Count == 0) {
            return await ExecuteCommandCheckModified(
                "DELETE FROM userTeams WHERE nomineeDiscordID = @id;",
                [new("@id", nomineeId)]
            );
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
        return await ExecuteCommandCheckModified(
            $"""
             INSERT IGNORE INTO userTeams (nomineeDiscordID, teamName)
             VALUES
                 {insertValues};

             DELETE FROM userTeams WHERE nomineeDiscordID = @id AND teamName NOT IN ({allowedNames});
             """,
            parameters
        );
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
                    int nicknameOverrideOrdinal = reader.GetOrdinal("nicknameOverride");
                    string? nickname;
                    if (!reader.IsDBNull(nicknameOverrideOrdinal)) {
                        nickname = reader.GetString("nicknameOverride");
                    } else {
                        nickname = null;
                    }
                    IReadOnlyList<string> teams = await GetNomineeTeams(userId);
                    IReadOnlyDictionary<string, ModData> mods = await GetNomineeMods(userId);
                    nominees.Add(new Nominee(userId, nickname, mods, teams, 0));
                }
            }
        );
        return nominees;
    }

    public async Task<Nominee?> GetNomineeDataIfNominated(ulong userId) {
        if (!(await IsNominated(userId))) return null;

        IReadOnlyList<string> teams = await GetNomineeTeams(userId);
        IReadOnlyDictionary<string, ModData> mods = await GetNomineeMods(userId);
        return new Nominee(userId, null, mods, teams, 0);
    }

    private async Task<bool> IsNominated(ulong userId)
    {
        bool isNominee = false;
        await ExecuteCommand(
            """
            SELECT teamName
            FROM userTeams
            WHERE nomineeDiscordID = @id;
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
            FROM userMods as uM
                JOIN mods as m
                ON m.modID = uM.modID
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

    public async Task<IReadOnlyCollection<Ballot>> ReadAllBallots()
    {
        return new List<Ballot>();
    }

    public async Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee)
    {
        return VoteResult.VotingPeriodOver;
    }

    public async Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee)
    {
        return VoteResult.VotingPeriodOver;
    }

    public async Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        return VoteResult.VotingPeriodOver;
    }

    public async Task<Ballot?> GetBallot(ulong userId)
    {
        return null;
    }

    private static bool IsVotingPeriodOngoing()
    {
        return DateTime.Now <= new DateTime(2026, 12, 30);
    }
}