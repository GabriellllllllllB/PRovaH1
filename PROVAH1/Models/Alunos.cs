using System.ComponentModel.DataAnnotations;

namespace PROVAH1.Models
{
    public class Alunos
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required (ErrorMessage ="Nome é obrigatório")]
        [MinLength(3)]
        [MaxLength(50)]
        public string NomeCandidato { get; set; }

        [Required(ErrorMessage ="Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]

        public string Email { get; set; }

        [Required(ErrorMessage ="Turma é obrigatório")]
        [Range(1, 8, ErrorMessage = "Turma deve ser entre 1 e 8")]
        public int Turma {  get; set; }

        [Required(ErrorMessage ="Proposta é obrigatória")]
        [MaxLength(500)]
        public string DescricaoProposta { get; set; }

        [Required(ErrorMessage ="Número candidato obrigatório")]
        [Range(10, 99, ErrorMessage = "Número do candidato deve ser 10 a 99")]
        public int NumeroCandidato { get; set; }

    }
}
