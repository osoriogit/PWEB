using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.Models;

/// <summary>
/// Encomenda/Compra realizada por um cliente
/// </summary>
public class Encomenda
{
    public int Id { get; set; }
    
    [Required]
    public string ClienteId { get; set; } = string.Empty;
    public virtual ApplicationUser Cliente { get; set; } = null!;
    
    public DateTime DataEncomenda { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Estado: Pendente, Confirmada, Rejeitada, Expedida, Entregue, Cancelada
    /// </summary>
    public string Estado { get; set; } = "Pendente";
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }
    
    // Morada de entrega
    public string? MoradaEntrega { get; set; }
    public string? CodigoPostalEntrega { get; set; }
    public string? CidadeEntrega { get; set; }
    public string? PaisEntrega { get; set; }
    
    // Pagamento
    public bool Pago { get; set; } = false;
    public DateTime? DataPagamento { get; set; }
    public string? MetodoPagamento { get; set; }
    
    // Expedição
    public DateTime? DataExpedicao { get; set; }
    public string? CodigoRastreio { get; set; }
    
    public virtual ICollection<ItemEncomenda> Itens { get; set; } = new List<ItemEncomenda>();
}
