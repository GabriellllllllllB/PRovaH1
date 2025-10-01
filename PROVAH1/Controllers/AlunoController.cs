using Microsoft.AspNetCore.Mvc;
using PROVAH1.Models;
using PROVAH1.Repository;
using PROVAH1.Services;

namespace PROVAH1.Controllers
{
    [ApiController()]
    [Route("api/[controller]")]
    public class AlunoController : Controller
    {
        private readonly IAlunoService _alunoService;

        public AlunoController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpPost]
        [Route("Adicionar Candidato")]
        public IActionResult RegistrarCandidato(Alunos alunomodels)
        {
            var candidatos = _alunoService.ListarCandidatos();
            if (candidatos.Any(a => a.NumeroCandidato == alunomodels.NumeroCandidato))
            {
                return BadRequest("Já existe um candidato com este número.");
            }
            _alunoService.RegistrarCandidato(alunomodels);
            return Ok("Candidato Registrado");
        }
        [HttpGet]
        [Route("Mostrar Candidatos")]
        public IActionResult ListarCandidatos()
        {
            return Ok(_alunoService.ListarCandidatos());
        }
    }
}
