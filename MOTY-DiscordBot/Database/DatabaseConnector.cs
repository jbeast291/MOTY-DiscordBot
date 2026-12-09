using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;
using MySqlConnector;

namespace MOTY_DiscordBot.Database;

public class DatabaseConnector : BackgroundService, IDatabaseAccess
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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ExecuteCommand(
            """
            CREATE TABLE IF NOT EXISTS nominees(
                discordID BIGINT PRIMARY KEY,
                mods MEDIUMTEXT,
                teams MEDIUMTEXT
            );
            
            CREATE TABLE IF NOT EXISTS votes(
                nomineeDiscordID BIGINT NOT NULL,
                voterDiscordID BIGINT NOT NULL,
                vote ENUM('first', 'second', 'third') NOT NULL,
                time DATETIME NULL DEFAULT current_time()
            );
            """,
            stoppingToken
        );
    }

    public async Task ExecuteCommand(string command, CancellationToken stoppingToken)
    {
        await using var conn = new MySqlConnection(_connString);
        await conn.OpenAsync(stoppingToken);

        await using var sqlCommand = new MySqlCommand(command, conn);
        await using var reader = await sqlCommand.ExecuteReaderAsync(stoppingToken);
    }

    public string DatabaseName => "Primary Database";
    
    public bool AddNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public bool RemoveNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public bool SetNomineeMods(ulong nomineeId, Mod[] mods)
    {
        throw new NotImplementedException();
    }

    public bool AddOrReplaceNomineeMod(ulong nomineeId, Mod mod)
    {
        throw new NotImplementedException();
    }

    public bool RemoveNomineeMod(ulong nomineeId, Mod mod)
    {
        throw new NotImplementedException();
    }

    public bool SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyCollection<Nominee> ReadAllNominees()
    {
        throw new NotImplementedException();
    }

    public Nominee? GetNomineeDataIfNominated(ulong userId)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyCollection<Ballot> ReadAllBallots()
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