using System.ComponentModel.DataAnnotations;

namespace Shared.Models;

/// <summary>
/// Categoria de produtos (Moedas, Selos, Carteiras de Fósforo, Pacotes de Açúcar, etc.)
/// </summary>
public class Categoria
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Descricao { get; set; }
    
    public string? ImagemUrl { get; set; }
    
    public bool Activo { get; set; } = true;
    
    public int? CategoriaPaiId { get; set; }
    public virtual Categoria? CategoriaPai { get; set; }
    
    public virtual ICollection<Categoria> SubCategorias { get; set; } = new List<Categoria>();
    public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
