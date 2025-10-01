using PROVAH1.Models;
using PROVAH1.Repository;

namespace PROVAH1.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _alunoRepository;
        public AlunoService(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }

        public void RegistrarCandidato(Alunos aluno)
        {
            _alunoRepository.RegistrarCandidato(aluno);
        }
        public List<Alunos> ListarCandidatos()
        {
            return _alunoRepository.ListarCandidatos();
        }

        public Alunos ConsultaCandidato(int nro)
        {
            var candidato = _alunoRepository.ConsultaCandidato(nro);
            if (candidato != null && candidato.NumeroCandidato == nro)
            {
                throw new InvalidOperationException("Já existe um candidato com este número.");
            }
            return candidato;
        }
    }
}
