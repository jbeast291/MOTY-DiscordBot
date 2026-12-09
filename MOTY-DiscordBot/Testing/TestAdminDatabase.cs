using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Testing;

public class TestDatabase : IAdminDatabaseAccess, IVotingControls
{
    public void AddNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public void RemoveNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public void SetNomineeMods(ulong userId, string[] mods)
    {
        throw new NotImplementedException();
    }

    public void SetNomineeTeams(ulong userId, string[] teams)
    {
        throw new NotImplementedException();
    }

    public Nominee[] ReadAllNominees()
    {
        throw new NotImplementedException();
    }

    public Nominee FetchNomineeData(ulong userId)
    {
        throw new NotImplementedException();
    }

    public Ballot[] ReadAllBallots()
    {
        throw new NotImplementedException();
    }

    public VoteResult CastFirstChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public VoteResult CastSecondChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public VoteResult CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        throw new NotImplementedException();
    }

    public Ballot GetBallot(ulong userId)
    {
        throw new NotImplementedException();
    }
}