using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.Models;

/// <summary>
/// Item de uma encomenda
/// </summary>
public class ItemEncomenda
{
    public int Id { get; set; }
    
    public int EncomendaId { get; set; }
    public virtual Encomenda Encomenda { get; set; } = null!;
    
    public int ProdutoId { get; set; }
    public virtual Produto Produto { get; set; } = null!;
    
    public int Quantidade { get; set; } = 1;
    
    /// <summary>
    /// Preço unitário no momento da compra
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoUnitario { get; set; }
    
    [NotMapped]
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
