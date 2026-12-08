using Dapper;
using Microsoft.Data.Sqlite;

namespace Uniaraxa.Infra.Context
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Jogo (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titulo         TEXT    NOT NULL,
                    Genero         TEXT    NOT NULL,
                    AnoLancamento  INTEGER NOT NULL,
                    Desenvolvedora TEXT    NOT NULL,
                    Preco          REAL    NOT NULL,
                    Ativo          INTEGER NOT NULL DEFAULT 1
                );");
        }
    }
}
