namespace MOTY_DiscordBot.Database;

public static class DatabaseSetup
{
    public static async Task InitializeDatabase(Func<string, Task> command)
    {
        await command.Invoke(
            """
            CREATE TABLE IF NOT EXISTS nominees(
                discordID BIGINT PRIMARY KEY,
                mods MEDIUMTEXT,
                teams MEDIUMTEXT
            );

            CREATE TABLE IF NOT EXISTS votes(
                nomineeDiscordID BIGINT NOT NULL,
                voterDiscordID BIGINT NOT NULL,
                vote ENUM('first', 'second', 'third') NOT NULL,
                time DATETIME NULL DEFAULT current_time()
            );
            """);
    }
}