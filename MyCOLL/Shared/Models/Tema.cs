using System.ComponentModel.DataAnnotations;

namespace Shared.Models;

/// <summary>
/// Tema do colecionável (Natureza, Desporto, História, etc.)
/// </summary>
public class Tema
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Descricao { get; set; }
    
    public string? ImagemUrl { get; set; }
    
    public bool Activo { get; set; } = true;
    
    public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
