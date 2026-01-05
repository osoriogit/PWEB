using Microsoft.AspNetCore.Identity;

namespace Shared.Models;

/// <summary>
/// Custom user class extending IdentityUser with additional properties
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string? Nome { get; set; }
    public string? Apelido { get; set; }
    public string? Morada { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Cidade { get; set; }
    public string? Pais { get; set; }
    public string? NIF { get; set; }
    public DateTime DataRegisto { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Estado: Pendente, Activo, Inactivo
    /// </summary>
    public string Estado { get; set; } = "Pendente";
    
    // For Fornecedor
    public string? NomeEmpresa { get; set; }
    public string? DescricaoEmpresa { get; set; }
    
    // Navigation properties
    public virtual ICollection<Produto> ProdutosFornecidos { get; set; } = new List<Produto>();
    public virtual ICollection<Encomenda> Encomendas { get; set; } = new List<Encomenda>();
}
