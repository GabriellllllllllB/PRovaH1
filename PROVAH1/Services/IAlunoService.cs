using PROVAH1.Models;

namespace PROVAH1.Services
{
    public interface IAlunoService
    {
        public void RegistrarCandidato(Alunos aluno);
        public List<Alunos> ListarCandidatos();

        public Alunos ConsultaCandidato(int nro);
    }
}
