using System.ComponentModel.DataAnnotations;

namespace PROVAH1.Models
{
    public class Votos
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "RA do aluno é obrigatório")]
        public string RAAluno { get; set; }

        public DateTime DataVoto { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Número do candidato é obrigatório")]
        [Range(10, 99, ErrorMessage = "Número do candidato deve ser 10 a 99")]
        public int NumeroCandidato { get; set; }
    }
}
