using Microsoft.Data.Sqlite;
using System.IO; // Needed to check folders

namespace WebAPI.DAL
{
	public static class Database
	{
		// 1. Point to the folder
		public static string ConnectionString = "Data Source=Data/car.db";

		public static SqliteConnection GetConnection()
		{
			var conn = new SqliteConnection(ConnectionString);
			conn.Open();
			return conn;
		}

		public static void Initialize()
		{
			// 2. Create the folder if it is missing
			if (!Directory.Exists("Data"))
			{
				Directory.CreateDirectory("Data");
			}

			// 3. Create the file and table
			using var conn = GetConnection();
			using var cmd = conn.CreateCommand();

			cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Cars (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Color TEXT
                );";

			cmd.ExecuteNonQuery();
		}
	}
}