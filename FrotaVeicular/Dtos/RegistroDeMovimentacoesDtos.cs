using FrotaVeicular.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FrotaVeicular.Dtos
{
    public class RegistroDeMovimentacoesDtos
    {
        [Required]
        public string CodigoDoVeiculo { get; set; } = string.Empty;
        [Required]
        public DateTime DataHoraSaida { get; set; }

        [Required]
        public int KmSaida { get; set; }

       
        [MaxLength(300)]
        public string Destino { get; set; } = string.Empty;
        [MaxLength(300)]
        public string Origem { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Observacao { get; set; }

        [Required]
        
        public int VeiculoId { get; set; } 
        [Required]
        public int MotoristaId { get; set; } 

    }
}
