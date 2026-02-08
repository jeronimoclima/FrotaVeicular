using FrotaVeicular.Models;
using System.ComponentModel.DataAnnotations;

namespace FrotaVeicular.Dtos
{
    public class AtualizarDtos
    {
        [Required]
        public string CodigoDoVeiculo { get; set; } = string.Empty;
        [Required]
        public DateTime? DataHoraRetorno { get; set; }
        

        [Required]
        public int? KmRetorno { get; set; }
    }
}
