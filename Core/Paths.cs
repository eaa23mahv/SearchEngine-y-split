using System;

namespace Core;

public class Paths
{
    // Prefer environment variable SEARCH_SQLITE_DB if set, otherwise use a relative file
    // so the DB is created in the running project's working directory.
    public static string SQLITE_DATABASE => Environment.GetEnvironmentVariable("SEARCH_SQLITE_DB") ?? "searchDBmedium.db";

    public static readonly string POSTGRES_DATABASE = "Server=127.0.0.1:5432;User Id=oleeriksen;Password=1234;database=search";
}