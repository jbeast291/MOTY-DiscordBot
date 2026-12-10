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

    public Task<bool> IsNominee(ulong userId)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> AddNominee(ulong userId)
    {
        return _nominees.TryAdd(userId, new Nominee(userId, null, new Dictionary<string, ModData>(), new List<string>(), 0));
    }

    public async Task<bool> RemoveNominee(ulong userId)
    {
        return _nominees.Remove(userId);
    }

    public async Task<bool> ClearModsFromNominee(ulong nomineeId)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        bool hadAny = nominee.Mods.Count > 0;
        _nominees[nomineeId] = nominee with { Mods = new Dictionary<string, ModData>()};
        return hadAny;
    }

    public async Task<bool> AddModToNominee(ulong nomineeId, string modId)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        var mods = new Dictionary<string, ModData>(nominee.Mods);
        _nominees[nomineeId] = nominee with { Mods = mods }; 
        
        return true;
    }

    public async Task<bool> RemoveModFromNominee(ulong nomineeId, string modId)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        var mods = new Dictionary<string, ModData>(nominee.Mods);
        var result = mods.Remove(modId);
        _nominees[nomineeId] = nominee with { Mods = mods }; 
        
        return result;
    }

    public async Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams)
    {
        if (!_nominees.TryGetValue(nomineeId, out Nominee? nominee))
        {
            return false;
        }

        _nominees[nomineeId] = nominee with { Teams = new List<string>(teams) };
        return true;
    }

    public async Task AddOrSetModData(string modId, ModData data)
    {
        var newNominees = new Dictionary<ulong, Nominee>(_nominees);

        foreach (var nominee in _nominees.Values)
        {
            if (!nominee.Mods.ContainsKey(modId))
                continue;

            var newMods = new Dictionary<string, ModData>(nominee.Mods)
            {
                [modId] = data
            };

            newNominees[nominee.UserId] = nominee with { Mods = newMods };
        }

        _nominees = newNominees;
    }

    public async Task<IReadOnlyCollection<Nominee>> ReadAllNominees()
    {
        return _nominees.Values;
    }

    public async Task<Nominee?> GetNomineeDataIfNominated(ulong userId)
    {
        return _nominees.GetValueOrDefault(userId);
    }

    public async Task<IReadOnlyCollection<Ballot>> ReadAllBallots()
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

    public async Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee)
    {
        if (!IsVotingPeriodOngoing())
        {
            return VoteResult.VotingPeriodOver;
        }
        
        if (!_nominees.ContainsKey(nominee)) return VoteResult.NotNominated;
        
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

    public async Task<Ballot?> GetBallot(ulong userId)
    {
        return _ballots.GetValueOrDefault(userId);
    }
}