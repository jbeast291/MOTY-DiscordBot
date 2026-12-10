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
        await AddModToNominee(709094924691439637, "someid");
        await SetNomineeTeams(709094924691439637, ["TRP", "BTW"]);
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

    private async Task<bool> ExecuteCommandCheckSuccess(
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
        => await ExecuteCommandCheckSuccess(
            "INSERT IGNORE INTO nominees (discordID) VALUES (@id);",
            [new("@id", userId)]
        );

    public async Task<bool> RemoveNominee(ulong userId)
        => await ExecuteCommandCheckSuccess(
            "DELETE FROM nominees WHERE discordID = @id;",
            [new("@id", userId)]
        );

    public async Task<bool> ClearModsFromNominee(ulong nomineeId)
        => await ExecuteCommandCheckSuccess(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id;",
            [new("@id", nomineeId)]
        );

    public async Task<bool> AddModToNominee(ulong nomineeId, string modId)
        => await ExecuteCommandCheckSuccess(
            "INSERT IGNORE INTO userMods (nomineeDiscordID, modID)VALUES (@id, @modID);", [
                new("@id", nomineeId),
                new("@modID", modId),
            ]
        );

    public async Task<bool> RemoveModFromNominee(ulong nomineeId, string modId)
        => await ExecuteCommandCheckSuccess(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id AND modID = @modId;", [
                new("@id", nomineeId),
                new("@modID", modId)
            ]
        );

    public async Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams) {
        if (teams.Count == 0) {
            return await ExecuteCommandCheckSuccess(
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
        return await ExecuteCommandCheckSuccess(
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

    public Task<IReadOnlyCollection<Nominee>> ReadAllNominees()
    {
        throw new NotImplementedException();
    }

    public Task<Nominee?> GetNomineeDataIfNominated(ulong userId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<Ballot>> ReadAllBallots()
    {
        throw new NotImplementedException();
    }

    public Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public Task<Ballot?> GetBallot(ulong userId)
    {
        throw new NotImplementedException();
    }
}