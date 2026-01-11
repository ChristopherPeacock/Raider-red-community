using System.Data;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using engine.Models;

namespace engine.Data
{
    public class SqliteDataService
    {
        private readonly string _connectionString;
        private static bool _isInitialized = false;

        public SqliteDataService(string dbPath = "raiderred.db")
        {
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (_isInitialized) return;

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Targets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Subdomains (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TargetId INTEGER NOT NULL,
                    SubdomainName TEXT NOT NULL,
                    Ips TEXT,
                    Cnames TEXT,
                    Identified TEXT,
                    DiscoveredAt TEXT NOT NULL,
                    FOREIGN KEY (TargetId) REFERENCES Targets (Id),
                    UNIQUE(TargetId, SubdomainName)
                );

                CREATE INDEX IF NOT EXISTS idx_targets_name ON Targets(Name);
                CREATE INDEX IF NOT EXISTS idx_subdomains_target ON Subdomains(TargetId);
            ";
            command.ExecuteNonQuery();

            _isInitialized = true;
        }

        public async Task<bool> SaveScanResultAsync(string targetName, List<SubdomainDiscovery> subdomains)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                using var transaction = connection.BeginTransaction();

                try
                {
                    // Insert or update target
                    var targetCmd = connection.CreateCommand();
                    targetCmd.Transaction = transaction;
                    targetCmd.CommandText = @"
                        INSERT INTO Targets (Name, CreatedAt, UpdatedAt) 
                        VALUES (@name, @created, @updated)
                        ON CONFLICT(Name) DO UPDATE SET UpdatedAt = @updated
                        RETURNING Id;
                    ";
                    targetCmd.Parameters.AddWithValue("@name", targetName);
                    targetCmd.Parameters.AddWithValue("@created", DateTime.UtcNow.ToString("o"));
                    targetCmd.Parameters.AddWithValue("@updated", DateTime.UtcNow.ToString("o"));

                    var targetId = Convert.ToInt64(await targetCmd.ExecuteScalarAsync());

                    // Insert subdomains
                    foreach (var subdomain in subdomains)
                    {
                        var subCmd = connection.CreateCommand();
                        subCmd.Transaction = transaction;
                        subCmd.CommandText = @"
                            INSERT INTO Subdomains (TargetId, SubdomainName, Ips, Cnames, Identified, DiscoveredAt)
                            VALUES (@targetId, @subdomain, @ips, @cnames, @identified, @discovered)
                            ON CONFLICT(TargetId, SubdomainName) DO UPDATE SET 
                                Ips = @ips,
                                Cnames = @cnames,
                                Identified = @identified,
                                DiscoveredAt = @discovered;
                        ";
                        subCmd.Parameters.AddWithValue("@targetId", targetId);
                        subCmd.Parameters.AddWithValue("@subdomain", subdomain.SubdomainName);
                        subCmd.Parameters.AddWithValue("@ips", JsonConvert.SerializeObject(subdomain.Ips ?? new List<string>()));
                        subCmd.Parameters.AddWithValue("@cnames", JsonConvert.SerializeObject(subdomain.Cnames ?? new List<string>()));
                        subCmd.Parameters.AddWithValue("@identified", subdomain.Identified ?? "");
                        subCmd.Parameters.AddWithValue("@discovered", DateTime.UtcNow.ToString("o"));

                        await subCmd.ExecuteNonQueryAsync();
                    }

                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<string>> GetTargetsAsync()
        {
            var targets = new List<string>();

            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Name FROM Targets ORDER BY UpdatedAt DESC;";

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    targets.Add(reader.GetString(0));
                }
            }
            catch (Exception)
            {
                // Return empty list on error
            }

            return targets;
        }

        public async Task<TargetInfo?> GetTargetWithSubdomainsAsync(string targetName)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                // Get target
                var targetCmd = connection.CreateCommand();
                targetCmd.CommandText = "SELECT Id, Name FROM Targets WHERE Name = @name;";
                targetCmd.Parameters.AddWithValue("@name", targetName);

                long? targetId = null;
                string? name = null;

                using (var reader = await targetCmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        targetId = reader.GetInt64(0);
                        name = reader.GetString(1);
                    }
                }

                if (!targetId.HasValue || name == null)
                    return null;

                // Get subdomains
                var subdomains = new List<SubdomainDiscovery>();
                var subCmd = connection.CreateCommand();
                subCmd.CommandText = @"
                    SELECT Id, SubdomainName, Ips, Cnames, Identified 
                    FROM Subdomains 
                    WHERE TargetId = @targetId
                    ORDER BY SubdomainName;
                ";
                subCmd.Parameters.AddWithValue("@targetId", targetId.Value);

                using (var reader = await subCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var subdomain = new SubdomainDiscovery
                        {
                            Id = reader.GetInt32(0),
                            SubdomainName = reader.GetString(1),
                            Ips = JsonConvert.DeserializeObject<List<string>>(reader.GetString(2)) ?? new List<string>(),
                            Cnames = JsonConvert.DeserializeObject<List<string>>(reader.GetString(3)) ?? new List<string>(),
                            Identified = reader.IsDBNull(4) ? "" : reader.GetString(4)
                        };
                        subdomains.Add(subdomain);
                    }
                }

                return new TargetInfo
                {
                    Id = (int)targetId.Value,
                    Name = name,
                    Subdomains = subdomains
                };
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
