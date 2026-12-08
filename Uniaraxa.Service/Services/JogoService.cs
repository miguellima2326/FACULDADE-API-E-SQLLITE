using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services
{
    public class JogoService : IJogoService
    {
        // injecao de dependencia
        private readonly IJogoRepository _jogoRepository;

        public JogoService(IJogoRepository jogoRepository)
        {
            _jogoRepository = jogoRepository;
        }

        public List<Jogo> GetAll()
        {
            return _jogoRepository.GetAll();
        }

        public Jogo? GetById(int id)
        {
            return _jogoRepository.GetById(id);
        }

        public List<Jogo> GetByGenero(string genero)
        {
            return _jogoRepository.GetByGenero(genero);
        }

        public List<Jogo> GetAtivos()
        {
            return _jogoRepository.GetAtivos();
        }

        // RN01: não permite título duplicado. Retorna false se já existir.
        public bool Add(Jogo jogo)
        {
            var existente = _jogoRepository.GetByTitulo(jogo.Titulo);
            if (existente != null)
            {
                return false;
            }

            _jogoRepository.Add(jogo);
            return true;
        }

        // RN01 na atualização: ignora o próprio registro.
        public bool Update(Jogo jogo)
        {
            var existente = _jogoRepository.GetByTitulo(jogo.Titulo);
            if (existente != null && existente.Id != jogo.Id)
            {
                return false;
            }

            _jogoRepository.Update(jogo);
            return true;
        }

        public void Delete(int id)
        {
            _jogoRepository.Delete(id);
        }
    }
}
