using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Testing;

public class TestDatabase : IDatabaseAccess
{
    private static Dictionary<ulong, Nominee> _nominees = new();
    private static Dictionary<ulong, Ballot> _ballots = new();

    public string DatabaseName => "TestDatabase";

    public bool AddNominee(ulong userId)
    {
        return _nominees.TryAdd(userId, new Nominee(userId, null, null, null, 0));
    }

    public bool RemoveNominee(ulong userId)
    {
        return _nominees.Remove(userId);
    }

    public bool SetNomineeMods(ulong userId, string[] mods)
    {
        if (!_nominees.TryGetValue(userId, out Nominee? nominee))
        {
            return false;
        }

        _nominees[userId] = nominee with { Mods = mods };
        return true;
    }

    public bool SetNomineeTeams(ulong userId, string[] teams)
    {
        if (!_nominees.TryGetValue(userId, out Nominee? nominee))
        {
            return false;
        }

        _nominees[userId] = nominee with { Mods = teams };
        return true;
    }

    public IReadOnlyCollection<Nominee> ReadAllNominees()
    {
        return _nominees.Values;
    }

    public Nominee? FetchNomineeData(ulong userId)
    {
        return _nominees.GetValueOrDefault(userId);
    }

    public IReadOnlyCollection<Ballot> ReadAllBallots()
    {
        return _ballots.Values;
    }

    public VoteResult CastFirstChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return VoteResult.VotingPeriodOver;
        }
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.FirstChoice != 0;
            _ballots[voter] = ballot with { FirstChoice = nominee };
            
            if (changed)
            {
                return VoteResult.ChangedVote;
            }
            
            _ballots[voter] = ballot with { FirstChoice = nominee };
            return VoteResult.VotedSuccessfully;
        }
        
        _ballots.Add(voter, new Ballot(voter, nominee, 0, 0));
        return VoteResult.VotedSuccessfully;
    }

    public VoteResult CastSecondChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return VoteResult.VotingPeriodOver;
        }
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.SecondChoice != 0;
            _ballots[voter] = ballot with { SecondChoice = nominee };
            
            if (changed)
            {
                return VoteResult.ChangedVote;
            }
            
            _ballots[voter] = ballot with { SecondChoice = nominee };
            return VoteResult.VotedSuccessfully;
        }
        
        _ballots.Add(voter, new Ballot(voter, 0, nominee, 0));
        return VoteResult.VotedSuccessfully;
    }

    public VoteResult CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return VoteResult.VotingPeriodOver;
        }
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.ThirdChoice != 0;
            _ballots[voter] = ballot with { ThirdChoice = nominee };
            
            if (changed)
            {
                return VoteResult.ChangedVote;
            }
            
            _ballots[voter] = ballot with { ThirdChoice = nominee };
            return VoteResult.VotedSuccessfully;
        }
        
        _ballots.Add(voter, new Ballot(voter, 0, 0, nominee));
        return VoteResult.VotedSuccessfully;
    }

    private bool IsVotingPeriodOngoing()
    {
        return DateTime.Now <= new DateTime(2026, 12, 30);
    }

    public Ballot? GetBallot(ulong userId)
    {
        return _ballots.GetValueOrDefault(userId);
    }
}