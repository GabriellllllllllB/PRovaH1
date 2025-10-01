using PROVAH1.Models;

namespace PROVAH1.Repository
{
    public class VotosRepository : IVotosRepository
    {

        private static List<Votos> votos = new List<Votos>();
        public void RegistrarVoto(Votos voto)
        {
            votos.Add(voto);
        }

        public List<Votos> ListarVotos()
        {
            return votos;
        }
    }
}
