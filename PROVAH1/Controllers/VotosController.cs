using Microsoft.AspNetCore.Mvc;
using PROVAH1.Models;
using PROVAH1.Repository;
using PROVAH1.Services;

namespace PROVAH1.Controllers
{
    [ApiController()]
    [Route("api/[controller]")]
    public class VotosController : Controller
    {
        private readonly IVotosServices _votosService;

        public VotosController(IVotosServices votoService)
        {
            _votosService = votoService;
        }

        [HttpPost]
        [Route("Registrar Voto")]
        public IActionResult RegistrarVoto(Votos votosmodels)
        {
            _votosService.RegistrarVoto(votosmodels);
            return Ok("Voto registrado");
        }
        [HttpGet]
        [Route("Mostrar Votos")]
        public IActionResult ListarVotos()
        {
            return Ok(_votosService.ListarVotos());
        }
    }
}

    
