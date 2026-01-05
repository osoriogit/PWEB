using System.ComponentModel.DataAnnotations;

namespace Shared.Models;

/// <summary>
/// País de origem do colecionável
/// </summary>
public class Pais
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;
    
    [MaxLength(5)]
    public string? CodigoISO { get; set; }
    
    public string? BandeiraUrl { get; set; }
    
    public bool Activo { get; set; } = true;
    
    public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
