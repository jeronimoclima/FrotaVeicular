using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaVeicular.Models
{
    public class Veiculo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Placa { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string CodigoDoVeiculo { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Modelo { get; set; } = string.Empty;

        public int Ano { get; set; }

        public int KmAtual { get; set; }

        public bool EmRota { get; set; } = false;


        [JsonIgnore]
        public ICollection<MovimentacaoDeFrota> Movimentacoes { get; set; }
        = new List<MovimentacaoDeFrota>();
    }
}
