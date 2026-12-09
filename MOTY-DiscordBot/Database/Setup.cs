namespace MOTY_DiscordBot.Database;

public static class DatabaseSetup
{
    public static async Task InitializeDatabase(Func<string, Task> command)
    {
        await command.Invoke(
            """
            CREATE TABLE IF NOT EXISTS nominees(
                discordID BIGINT PRIMARY KEY
            );

            CREATE TABLE IF NOT EXISTS userMods(
                nomineeDiscordID BIGINT NOT NULL,
                modID VARCHAR(64) NOT NULL,
                modName VARCHAR(255) NOT NULL,
                modLink VARCHAR(255) NOT NULL,
                PRIMARY KEY (nomineeDiscordID, modID),
                CONSTRAINT nominees_mods
                    FOREIGN KEY (nomineeDiscordID) REFERENCES nominees(discordID)
                    ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS userTeams(
                nomineeDiscordID BIGINT NOT NULL,
                teamName VARCHAR(255) NOT NULL,
                PRIMARY KEY (nomineeDiscordID, teamName),
                CONSTRAINT nominees_mods
                    FOREIGN KEY (nomineeDiscordID) REFERENCES nominees(discordID)
                    ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS votes(
                nomineeDiscordID BIGINT NOT NULL,
                voterDiscordID BIGINT NOT NULL,
                vote ENUM('first', 'second', 'third') NOT NULL,
                time DATETIME NULL DEFAULT CURRENT_TIME()
            );
            """);
    }
}