using System;
using Microsoft.Data.Sqlite;
using System.IO;

namespace BiometricApp.Data
{
    public static class Database
    {
        private static string DbPath => Path.Combine(AppContext.BaseDirectory, "biometric.db");

        public static void EnsureDatabase()
        {
            var create = !File.Exists(DbPath);

            using (var conn = new SqliteConnection($"Data Source={DbPath}"))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS users (
                        id INTEGER PRIMARY KEY,
                        employee_number TEXT,
                        full_name TEXT,
                        position TEXT,
                        department TEXT,
                        status TEXT,
                        last_seen TEXT
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS entries (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        user_id INTEGER,
                        date TEXT,
                        time TEXT,
                        action TEXT,
                        location TEXT,
                        method TEXT,
                        FOREIGN KEY(user_id) REFERENCES users(id)
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS templates (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        user_id INTEGER,
                        template BLOB,
                        format TEXT,
                        created_at TEXT,
                        FOREIGN KEY(user_id) REFERENCES users(id)
                    );";
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
