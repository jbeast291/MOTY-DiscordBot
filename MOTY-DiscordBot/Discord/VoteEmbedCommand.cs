using System.Text;
using Discord;
using Discord.Interactions;
using Discord.Rest;
using Discord.WebSocket;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Discord.Commands;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord;

public partial class VoteEmbed(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    private const string NoSelectionString = "Nobody yet";
    private const string UnknownUserString = "unknown user";

    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("generate_moty_embeds", "Creates all embeds in the current channel.")]
    public async Task RunCommand()
    {
        await DeferAsync(ephemeral: true);

        if (Context.Channel is not SocketTextChannel textChannel)
        {
            await ModifyOriginalResponseAsync(msg => { msg.Content = "Cannot create embeds in a non-text channel."; });
            return;
        }
        
        string text = "Operation interrupted.";
        
        try
        {
            var existingThreads = await textChannel.GetActiveThreadsAsync();
            var nominees = await database.ReadAllNominees();

            // used for removing unused threads
            HashSet<string> userNames = new HashSet<string>();

            foreach (var nominee in nominees)
            {
                var nomineeUser = await Context.Client.GetUserAsync(nominee.UserId);
                
                userNames.Add(nomineeUser.Username);

                string name = string.IsNullOrEmpty(nominee.Nickname) ? nomineeUser.GlobalName : nominee.Nickname;
                string desc = await GetEmbedDescriptionText(nominee, nomineeUser, existingThreads);

                var embed = new EmbedBuilder()
                    .WithTitle($"Vote for {name}")
                    .WithDescription(desc)
                    .WithColor(Color.Teal)
                    .WithThumbnailUrl(nomineeUser.GetAvatarUrl())
                    .Build();

                var components = new ComponentBuilder()
                    .WithButton("Vote for 1st 🥇", style: ButtonStyle.Success, customId: $"vote1st:{nominee.UserId}")
                    .WithButton("Vote for 2nd 🥈", style: ButtonStyle.Primary, customId: $"vote2nd:{nominee.UserId}")
                    .WithButton("Vote for 3rd 🥉", style: ButtonStyle.Secondary, customId: $"vote3rd:{nominee.UserId}")
                    .Build();

                await Context.Channel.SendMessageAsync(
                    embed: embed,
                    components: components
                );
            }

            text = "Generated all embeds!";

            // Clear up unused threads
            foreach (var existingThread in existingThreads)
            {
                if (!userNames.Contains(existingThread.Name)) // Thread is no longer relevant
                {
                    await existingThread.DeleteAsync();
                }
            }
        }
        catch (Exception e)
        {
            text = "Exception thrown: " + e.Message;
            Console.WriteLine(e);
        }
        finally
        {
            await ModifyOriginalResponseAsync(msg => { msg.Content = text; });
        }
    }

    private async Task<string> GetEmbedDescriptionText(Nominee nominee, IUser nomineeUser,
        IReadOnlyCollection<RestThreadChannel> threads)
    {
        StringBuilder sb = new StringBuilder();

        // first line @Kallie23 (thekallie23)
        sb.Append(nomineeUser.Mention);
        sb.Append(" (");
        sb.Append(nomineeUser.Username);
        sb.AppendLine(")");
        sb.AppendLine();

        var modsArray = nominee.Mods.Values.ToArray();
        var teamsArray = nominee.Teams.ToArray();

        if (modsArray.IsNullOrEmpty() && teamsArray.IsNullOrEmpty())
        {
            sb.AppendLine("**No listed contributions**");
            sb.AppendLine();
        }
        else
        {
            if (!modsArray.IsNullOrEmpty())
            {
                sb.AppendLine("**Maintained Mods on Nexus:**");
                foreach (var mod in modsArray)
                {
                    sb.Append("- ");
                    bool isLink = Uri.IsWellFormedUriString(mod.Url, UriKind.RelativeOrAbsolute);
                    if (isLink)
                    {
                        sb.Append('[');
                        sb.Append(mod.Name);
                        sb.Append(']');
                        sb.Append('(');
                        sb.Append(mod.Url);
                        sb.Append(')');
                    }
                    else
                    {
                        sb.Append(mod.Name);
                    }

                    if (mod.TeamProject)
                    {
                        sb.Append(" (team project)");
                    }

                    sb.AppendLine();
                }

                sb.AppendLine();
            }

            if (!teamsArray.IsNullOrEmpty())
            {
                sb.AppendLine("**Team Membership:**");
                foreach (var team in teamsArray)
                {
                    sb.Append("- ");
                    sb.AppendLine(team);
                }
                sb.AppendLine();
            }
        }
        
        // Threads

        sb.AppendLine($"**{nomineeUser.GlobalName}'s Campaign:**");
        if (Context.Channel is SocketTextChannel textChannel)
        {
            IThreadChannel? nomineeThread = null;
            bool needsNewThread = true;
            foreach (var thread in threads)
            {
                if (string.Equals(thread.Name, nomineeUser.Username, StringComparison.OrdinalIgnoreCase))
                {
                    needsNewThread = false;
                    nomineeThread = thread;
                }
            }

            if (needsNewThread)
            {
                try
                {
                    nomineeThread = await textChannel.CreateThreadAsync(nomineeUser.Username,
                        autoArchiveDuration: ThreadArchiveDuration.OneWeek);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Exception thrown while trying to generate thread: " + e);
                }
            }

            if (nomineeThread != null)
            {
                sb.Append(nomineeThread.Mention);
            }
            else
            {
                sb.Append("[No thread found]");
            }
        }
        // sb.AppendLine("<#>");

        return sb.ToString();
    }
}