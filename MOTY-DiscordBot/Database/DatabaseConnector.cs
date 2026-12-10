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
        Console.WriteLine(await RemoveNominee(2018477249012));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ExecuteCommand(
        string command, 
        MySqlParameter[]? parameters = null, 
        Func<MySqlDataReader, Task>? readerCallback = null)
    {
        await using MySqlConnection conn = new(_connString);
        await conn.OpenAsync();
        await using MySqlCommand sqlCommand = new(command, conn);
        if (parameters != null) { sqlCommand.Parameters.AddRange(parameters); }
        await using MySqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
        if (readerCallback != null) {
            await readerCallback.Invoke(reader);
        }
    }

    public string DatabaseName => "Primary Database";

    public async Task<bool> AddNominee(ulong userId) {
        bool inserted = false;
        await ExecuteCommand(
            """
            INSERT IGNORE INTO nominees (discordID) VALUES (@id);
            SELECT ROW_COUNT() > 0;
            """,
            [new("@id", userId)],
            async reader => {
                await reader.ReadAsync();
                inserted = reader[0].Equals(1);
            }
        );
        return inserted;
    }

    public async Task<bool> RemoveNominee(ulong userId)
    {
        bool inserted = false;
        await ExecuteCommand(
            """
            DELETE FROM nominees WHERE discordID = @id;
            SELECT ROW_COUNT() > 0;
            """,
            [new("@id", userId)],
            async reader => {
                await reader.ReadAsync();
                inserted = reader[0].Equals(1);
            }
        );
        return inserted;
    }

    public Task<bool> ClearNomineeMods(ulong nomineeId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AddOrReplaceNomineeMod(ulong nomineeId, string modId, ModData modData)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveNomineeMod(ulong nomineeId, string modId)
    {
        throw new NotImplementedException();
    }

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