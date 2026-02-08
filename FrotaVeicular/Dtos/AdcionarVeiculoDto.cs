using System.ComponentModel.DataAnnotations;

namespace FrotaVeicular.Dtos
{
    public class AdcionarVeiculoDto
    {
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

    }
}
