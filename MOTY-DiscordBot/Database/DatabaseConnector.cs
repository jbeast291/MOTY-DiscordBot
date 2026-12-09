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
        await DatabaseSetup.InitializeDatabase(cmd => ExecuteCommand(cmd, stoppingToken));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ExecuteCommand(string command, CancellationToken stoppingToken)
    {
        await using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync(stoppingToken);

        await using var sqlCommand = new MySqlCommand(command, conn);
        await using var reader = await sqlCommand.ExecuteReaderAsync(stoppingToken);
    }

    public string DatabaseName => "Primary Database";
    
    public Task<bool> AddNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveNominee(ulong userId)
    {
        throw new NotImplementedException();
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