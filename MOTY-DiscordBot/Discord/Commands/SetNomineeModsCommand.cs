using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class SetNomineeModsCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("set_nominee_mods", "TESTING PURPOSES ONLY: Sets the list of mods that the nominee has uploaded.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("mod", "The names of the mods, separated by commas.")] string modNames)
    {
        Mod[] mods = modNames.Split(',').Select(m => new Mod(m.Trim(), null)).ToArray();

        bool userHasSetModsAlready = false;
        foreach (var mod in database.GetNomineeDataIfNominated(user.Id)?.Mods)
        {
            userHasSetModsAlready = true;
            break;
        }

        if (database.SetNomineeMods(user.Id, mods))
        {
            string messageText = $"Set {mods.Length} mod(s) for nominee {user.GlobalName}.";
            if (userHasSetModsAlready) messageText += " Overwrote all previously set mods.";
            messageText += " Specified mods: " + string.Join(", ", mods) + ".";
            await RespondAsync(messageText, ephemeral: false);
        }
        else
        {
            await RespondAsync($"User {user.Username} is not nominated. Could not update mod names.", ephemeral: false);
        }
    }
}