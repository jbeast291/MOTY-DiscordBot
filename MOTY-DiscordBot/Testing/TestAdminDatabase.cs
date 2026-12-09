using System.Reflection.Metadata;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Testing;

public class TestDatabase : IDatabaseAccess
{
    private static bool IsVotingPeriodOngoing()
    {
        return DateTime.Now <= new DateTime(2026, 12, 30);
    }
    
    private static Dictionary<ulong, Nominee> _nominees = new();
    private static Dictionary<ulong, Ballot> _ballots = new();

    public string DatabaseName => "TestDatabase";

    public bool AddNominee(ulong userId)
    {
        return _nominees.TryAdd(userId, new Nominee(userId, null, new List<Mod>(), new List<string>(), 0));
    }

    public bool RemoveNominee(ulong userId)
    {
        return _nominees.Remove(userId);
    }

    public bool SetNomineeMods(ulong nomineeId, Mod[] mods)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        _nominees[nomineeId] = nominee with { Mods = mods };
        return true;
    }

    public bool AddOrReplaceNomineeMod(ulong nomineeId, Mod mod)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        var mods = new List<Mod>(nominee.Mods);

        int existingIndex = mods.FindIndex(m => m.Name == mod.Name || m.Url == mod.Url);
        if (existingIndex >= 0)
        {
            mods[existingIndex] = mod;
            _nominees[nomineeId] = nominee with { Mods = mods };
            return true;
        }
        
        mods.Add(mod);
        _nominees[nomineeId] = nominee with { Mods = mods };
        return true;
    }

    public bool RemoveNomineeMod(ulong nomineeId, Mod mod)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        return nominee.Mods.Remove(mod);
    }

    public bool SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        _nominees[nomineeId] = nominee with { Teams = new List<string>(teams) };
        return true;
    }

    public IReadOnlyCollection<Nominee> ReadAllNominees()
    {
        return _nominees.Values;
    }

    public Nominee? GetNomineeDataIfNominated(ulong userId)
    {
        return _nominees.GetValueOrDefault(userId);
    }

    public IReadOnlyCollection<Ballot> ReadAllBallots()
    {
        return _ballots.Values;
    }

    public Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return Task.FromResult(VoteResult.VotingPeriodOver);
        }
        
        if (!_nominees.ContainsKey(nominee)) return Task.FromResult(VoteResult.NotNominated);
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.FirstChoice != 0;
            _ballots[voter] = ballot with { FirstChoice = nominee };
            
            if (changed)
            {
                return Task.FromResult(VoteResult.ChangedVote);
            }
            
            _ballots[voter] = ballot with { FirstChoice = nominee };
            return Task.FromResult(VoteResult.VotedSuccessfully);
        }
        
        _ballots.Add(voter, new Ballot(voter, nominee, 0, 0));
        return Task.FromResult(VoteResult.VotedSuccessfully);
    }

    public Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return Task.FromResult(VoteResult.VotingPeriodOver);
        }

        if (!_nominees.ContainsKey(nominee)) return Task.FromResult(VoteResult.NotNominated);
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.SecondChoice != 0;
            _ballots[voter] = ballot with { SecondChoice = nominee };
            
            if (changed)
            {
                return Task.FromResult(VoteResult.ChangedVote);
            }
            
            _ballots[voter] = ballot with { SecondChoice = nominee };
            return Task.FromResult(VoteResult.VotedSuccessfully);
        }
        
        _ballots.Add(voter, new Ballot(voter, 0, nominee, 0));
        return Task.FromResult(VoteResult.VotedSuccessfully);
    }

    public Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return Task.FromResult(VoteResult.VotingPeriodOver);
        }
        
        if (!_nominees.ContainsKey(nominee)) return Task.FromResult(VoteResult.NotNominated);
        
        if (_ballots.TryGetValue(voter, out Ballot? ballot))
        {
            bool changed = ballot.ThirdChoice != 0;
            _ballots[voter] = ballot with { ThirdChoice = nominee };
            
            if (changed)
            {
                return Task.FromResult(VoteResult.ChangedVote);
            }
            
            _ballots[voter] = ballot with { ThirdChoice = nominee };
            return Task.FromResult(VoteResult.VotedSuccessfully);
        }
        
        _ballots.Add(voter, new Ballot(voter, 0, 0, nominee));
        return Task.FromResult(VoteResult.VotedSuccessfully);
    }

    public Task<Ballot?> GetBallot(ulong userId)
    {
        return Task.FromResult(_ballots.GetValueOrDefault(userId));
    }
}