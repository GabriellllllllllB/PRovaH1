using PROVAH1.Models;
using PROVAH1.Repository;

namespace PROVAH1.Services
{
    public class VotosServices : IVotosServices
    {
        private readonly IVotosRepository _votosRepository;

        public VotosServices(IVotosRepository votoRepository)
        {
            _votosRepository = votoRepository;
        }

        public void RegistrarVoto(Votos voto)
        {

            _votosRepository.RegistrarVoto(voto);
        }
        public List<Votos> ListarVotos()
        {
            return _votosRepository.ListarVotos();
        }
    }
}
