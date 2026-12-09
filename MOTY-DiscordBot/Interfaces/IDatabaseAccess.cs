using MOTY_DiscordBot.Records;

namespace MOTY_DiscordBot.Interfaces;

public interface IAdminDatabaseAccess
{
    void SetVotingChannel(ulong guild, ulong channel);
    void AddNominee(ulong userId);
    void RemoveNominee(ulong userId);
    void SetNomineeTeams(ulong userId, string[] teams);
    Nominee[] ReadAllNominees();
    void CreateAllEmbeds();
    Ballot[] ReadAllBallots();
}