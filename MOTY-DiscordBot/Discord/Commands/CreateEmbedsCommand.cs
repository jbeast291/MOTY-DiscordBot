using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class CreateEmbedsCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("generate_moty_embeds", "Creates all embeds in the current channel.")]
    public async Task RunCommand()
    {
        await DeferAsync();
        
        foreach (var nominee in database.ReadAllNominees())
        {
            var user = await Context.Client.GetUserAsync(nominee.UserId);
            var userName = user.GlobalName;
            
            // TODO: Add mod names, team names, profile picture, and more to embed
            var embed = new EmbedBuilder()
                .WithTitle(userName)
                .WithDescription("PLACEHOLDER.")
                .WithColor(Color.Teal)
                .Build();

            // TODO: these buttons are a bit too large 
            var components = new ComponentBuilder()
                .WithButton("Vote first choice 🥇", style: ButtonStyle.Success, customId: $"vote1st:{nominee.UserId}")
                .WithButton("Vote second choice 🥈", style: ButtonStyle.Primary, customId: $"vote2nd:{nominee.UserId}")
                .WithButton("Vote third choice 🥉", style: ButtonStyle.Secondary, customId: $"vote3rd:{nominee.UserId}")
                .Build();
            
            await Context.Channel.SendMessageAsync(
                embed: embed,
                components: components
            );
        }
        
        await ModifyOriginalResponseAsync(msg =>
        {
            msg.Content = "Ballot created";
        });
    }
    
    // TODO: Give feedback on if you changed an existing vote, and remind user on their current votes
    [ComponentInteraction("vote1st:*")]
    public async Task Vote1stAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;
        
        var user = await Context.Client.GetUserAsync(nomineeId);

        database.CastFirstChoiceVote(voterId, nomineeId);
        await RespondAsync($"Selected {user.Mention} as your first place vote", ephemeral: true);
    }
    
    [ComponentInteraction("vote2nd:*")]
    public async Task Vote2ndAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;
        
        var user = await Context.Client.GetUserAsync(nomineeId);

        database.CastSecondChoiceVote(voterId, nomineeId);
        await RespondAsync($"Selected {user.Mention} as your second place vote", ephemeral: true);
    }
    
    [ComponentInteraction("vote3rd:*")]
    public async Task Vote3rdAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;
        
        var user = await Context.Client.GetUserAsync(nomineeId);

        database.CastThirdChoiceVote(voterId, nomineeId);
        await RespondAsync($"Selected {user.Mention} as your third place vote", ephemeral: true);
    }
}