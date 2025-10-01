using PROVAH1.Models;

namespace PROVAH1.Repository
{
    public class AlunoRepository : IAlunoRepository
    {
        private static List<Alunos> alunos = new List<Alunos>(); 

        public void RegistrarCandidato(Alunos aluno)
        {
            alunos.Add(aluno);
        }
            
        public List<Alunos> ListarCandidatos()
        {
            return alunos;
        }

        public Alunos ConsultaCandidato(int nro)
        {
            return alunos.Where(a => a.NumeroCandidato == nro).First();
        }
    }
}
