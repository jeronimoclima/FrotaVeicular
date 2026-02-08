using System.ComponentModel.DataAnnotations;

namespace FrotaVeicular.Dtos
{
    public class AdicionarMotoristaDto
    {
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string CNH { get; set; } = string.Empty;

        [Required]
        public DateTime ValidadeDaCNH { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
