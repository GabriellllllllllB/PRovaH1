using PROVAH1.Models;

namespace PROVAH1.Repository
{
    public interface IAlunoRepository
    {
        public void RegistrarCandidato(Alunos alunoModels);
        public List<Alunos> ListarCandidatos();
        public Alunos ConsultaCandidato(int nro);
    }
}
