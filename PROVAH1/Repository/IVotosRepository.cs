using PROVAH1.Models;

namespace PROVAH1.Repository
{
    public interface IVotosRepository
    {
        public void RegistrarVoto(Votos votoModels);
        public List<Votos> ListarVotos();
    }
}
