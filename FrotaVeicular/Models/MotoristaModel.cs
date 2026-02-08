using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaVeicular.Models
{
    public class MotoristaModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string CNH { get; set; } = string.Empty;

        [Required]
        public DateTime ValidadeDaCNH { get; set; } 

        public bool Ativo { get; set; } = true;

        [JsonIgnore]
        public ICollection<MovimentacaoDeFrota> Movimentacoes { get; set; }
       = new List<MovimentacaoDeFrota>();

    }
}
