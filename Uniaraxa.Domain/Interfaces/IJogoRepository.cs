using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IJogoRepository
    {
        List<Jogo> GetAll();
        Jogo? GetById(int id);
        Jogo? GetByTitulo(string titulo);
        List<Jogo> GetByGenero(string genero);
        List<Jogo> GetAtivos();
        void Add(Jogo jogo);
        void Update(Jogo jogo);
        void Delete(int id);
    }
}
