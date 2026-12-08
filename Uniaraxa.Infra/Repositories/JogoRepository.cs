using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private readonly string _connectionString;

        public JogoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Jogo> GetAll()
        {
            using var connection = new SqliteConnection(_connectionString);
            return connection.Query<Jogo>("SELECT * FROM Jogo").ToList();
        }

        public Jogo? GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            return connection.QueryFirstOrDefault<Jogo>("SELECT * FROM Jogo WHERE Id = @Id", new { Id = id });
        }

        public Jogo? GetByTitulo(string titulo)
        {
            using var connection = new SqliteConnection(_connectionString);
            return connection.QueryFirstOrDefault<Jogo>(
                "SELECT * FROM Jogo WHERE Titulo = @Titulo COLLATE NOCASE", new { Titulo = titulo });
        }

        public List<Jogo> GetByGenero(string genero)
        {
            using var connection = new SqliteConnection(_connectionString);
            return connection.Query<Jogo>(
                "SELECT * FROM Jogo WHERE Genero = @Genero COLLATE NOCASE", new { Genero = genero }).ToList();
        }

        public List<Jogo> GetAtivos()
        {
            using var connection = new SqliteConnection(_connectionString);
            return connection.Query<Jogo>("SELECT * FROM Jogo WHERE Ativo = 1").ToList();
        }

        public void Add(Jogo jogo)
        {
            using var connection = new SqliteConnection(_connectionString);
            jogo.Id = connection.ExecuteScalar<int>(
                @"INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
                  VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
                  SELECT last_insert_rowid();", jogo);
        }

        public void Update(Jogo jogo)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Execute(
                @"UPDATE Jogo SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                  Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo
                  WHERE Id = @Id", jogo);
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Execute("DELETE FROM Jogo WHERE Id = @Id", new { Id = id });
        }
    }
}
