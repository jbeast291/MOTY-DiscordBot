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
        Console.WriteLine();
        await AddNominee(709094924691439637);
        await AddModToNominee(709094924691439637, "awf9-ahwgfa");
        //Console.WriteLine(await RemoveNominee(709094924691439637));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ExecuteCommand(
        string command, 
        MySqlParameter[]? parameters = null, 
        Func<MySqlDataReader, Task>? readerCallback = null
    ) {
        await using MySqlConnection conn = new(_connString);
        await conn.OpenAsync();
        await using MySqlCommand sqlCommand = new(command, conn);
        if (parameters != null) {
            sqlCommand.Parameters.AddRange(parameters);
        }
        await using MySqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
        if (readerCallback != null) {
            await readerCallback.Invoke(reader);
        }
    }

    private async Task<bool> ExecuteCommandWithModifySuccess(
        string command,
        MySqlParameter[]? parameters = null
    ) {
        bool success = false;
        await ExecuteCommand(
            command + "SELECT ROW_COUNT() > 0;",
            parameters,
            async reader => {
                await reader.ReadAsync();
                success = reader[0].Equals(1);
            });
        return success;
    }

    public string DatabaseName => "Primary Database";

    public async Task<bool> AddNominee(ulong userId)
        => await ExecuteCommandWithModifySuccess(
            "INSERT IGNORE INTO nominees (discordID) VALUES (@id);",
            [new("@id", userId)]
        );

    public async Task<bool> RemoveNominee(ulong userId)
        => await ExecuteCommandWithModifySuccess(
            "DELETE FROM nominees WHERE discordID = @id;",
            [new("@id", userId)]
        );

    public async Task<bool> ClearNomineeMods(ulong nomineeId)
        => await ExecuteCommandWithModifySuccess(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id;",
            [new("@id", nomineeId)]
        );

    public async Task<bool> AddModToNominee(ulong nomineeId, string modId)
        => await ExecuteCommandWithModifySuccess(
            """
            INSERT IGNORE INTO userMods (nomineeDiscordID, modID)
            VALUES (@id, @modID);
            """, [
                new("@id", nomineeId),
                new("@modID", modId),
            ]
        );

    public async Task<bool> RemoveModFromNominee(ulong nomineeId, string modId)
        => await ExecuteCommandWithModifySuccess(
            "DELETE FROM userMods WHERE nomineeDiscordID = @id AND modID = @modId;", [
                new("@id", nomineeId),
                new("@modID", modId)
            ]
        );

    public Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams)
    {
        throw new NotImplementedException();
    }

    public Task AddOrSetModData(string modId, ModData data)
    {
        throw new NotImplementedException();
    }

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