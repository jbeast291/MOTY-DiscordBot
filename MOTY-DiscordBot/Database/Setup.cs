namespace MOTY_DiscordBot.Database;

public static class DatabaseSetup
{
    public static async Task InitializeDatabase(Func<string, Task> command)
    {
        await command.Invoke(
            """
            CREATE TABLE IF NOT EXISTS nominees(
                discordID BIGINT PRIMARY KEY,
                nicknameOverride VARCHAR(255) NULL
            );

            CREATE TABLE IF NOT EXISTS mods(
                modID VARCHAR(64) NOT NULL PRIMARY KEY,
                modName VARCHAR(255) NOT NULL,
                modLink VARCHAR(255) NOT NULL,
                isTeamProject BOOL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS userMods(
                nomineeDiscordID BIGINT NOT NULL,
                modID VARCHAR(64) NOT NULL,
                PRIMARY KEY (nomineeDiscordID, modID),
                CONSTRAINT nomineeExists
                    FOREIGN KEY (nomineeDiscordID) REFERENCES nominees(discordID)
                    ON DELETE CASCADE,
                CONSTRAINT modExists
                    FOREIGN KEY (modID) REFERENCES mods(modID)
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