using MOTY_DiscordBot.Records;

namespace MOTY_DiscordBot.Interfaces;

public interface IAdminDatabaseAccess
{
    void SetVotingChannel(ulong guild, ulong channel);
    void AddNominee(long userId);
    void RemoveNominee(long userId);
    void SetNomineeTeams(long userId, string[] teams);
    Nominee[] ReadAllNominees();
    void CreateAllEmbeds();
    Ballot[] ReadAllBallots();
}