using MySqlConnector;

namespace MOTY_DiscordBot.Database;

public static class ReaderExtensions
{
    extension(MySqlDataReader reader)
    {
        public string? GetStringNullable(string name)
        {
            int ordinalIndex = reader.GetOrdinal(name);
            return !reader.IsDBNull(ordinalIndex) 
                ? reader.GetString(ordinalIndex) 
                : null;
        }

        public ulong? GetUInt64Nullable(string name)
        {
            int ordinalIndex = reader.GetOrdinal(name);
            return !reader.IsDBNull(ordinalIndex) 
                ? reader.GetUInt64(ordinalIndex) 
                : null;
        }
    }
}