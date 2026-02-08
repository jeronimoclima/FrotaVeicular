using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FrotaVeicular.Models
{
    public class MovimentacaoDeFrota
    {
        
        
            public int Id { get; set; }

            public DateTime DataHoraSaida { get; set; }
            public DateTime? DataHoraRetorno { get; set; }

            public int KmSaida { get; set; }
            public int? KmRetorno { get; set; }

            public string Destino { get; set; } = string.Empty;
            public string Origem { get; set; } = string.Empty;
            public string? Observacao { get; set; }

            
            public int MotoristaId { get; set; }
            public MotoristaModel Motorista { get; set; } = null!;

            
            public int VeiculoId { get; set; }
            public Veiculo Veiculo { get; set; } = null!;
        

    }
}
