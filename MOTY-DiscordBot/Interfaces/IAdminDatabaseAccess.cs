using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IAdminDatabaseAccess
{
    bool AddNominee(ulong userId);
    bool RemoveNominee(ulong userId);
    bool SetNomineeMods(ulong userId, string[] mods);
    bool SetNomineeTeams(ulong userId, string[] teams);
    IReadOnlyCollection<Nominee> ReadAllNominees();
    Nominee? FetchNomineeData(ulong userId);
    IReadOnlyCollection<Ballot> ReadAllBallots();
}