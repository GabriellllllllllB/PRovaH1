using PROVAH1.Models;

namespace PROVAH1.Services
{
    public interface IVotosServices
    {
        public void RegistrarVoto(Votos voto);
        public List<Votos> ListarVotos();
    }
}
