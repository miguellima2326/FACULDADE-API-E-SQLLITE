using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services
{
    public interface IJogoService
    {
        List<Jogo> GetAll();
        Jogo? GetById(int id);
        List<Jogo> GetByGenero(string genero);
        List<Jogo> GetAtivos();
        bool Add(Jogo jogo);
        bool Update(Jogo jogo);
        void Delete(int id);
    }
}
