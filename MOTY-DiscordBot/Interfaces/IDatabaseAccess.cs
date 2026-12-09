using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IAdminDatabaseAccess
{
    void AddNominee(ulong userId);
    void RemoveNominee(ulong userId);
    void SetNomineeMods(ulong userId, string[] mods);
    void SetNomineeTeams(ulong userId, string[] teams);
    Nominee[] ReadAllNominees();
    Nominee FetchNomineeData(ulong userId);
    Ballot[] ReadAllBallots();
}