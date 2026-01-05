using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.Models;

/// <summary>
/// Produto (Colecionável ou Complemento)
/// </summary>
public class Produto
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;
    
    [MaxLength(2000)]
    public string? Descricao { get; set; }
    
    /// <summary>
    /// Preço base definido pelo fornecedor
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoBase { get; set; }
    
    /// <summary>
    /// Percentagem aplicada pela empresa (definida pelo funcionário/admin)
    /// </summary>
    [Column(TypeName = "decimal(5,2)")]
    public decimal PercentagemLucro { get; set; } = 0;
    
    /// <summary>
    /// Preço final = PrecoBase + (PrecoBase * PercentagemLucro / 100)
    /// </summary>
    [NotMapped]
    public decimal PrecoFinal => PrecoBase + (PrecoBase * PercentagemLucro / 100);
    
    public int Stock { get; set; } = 0;
    
    public string? ImagemUrl { get; set; }
    
    /// <summary>
    /// Tipo: Coleccionavel, Complemento
    /// </summary>
    [Required]
    public string Tipo { get; set; } = "Coleccionavel";
    
    /// <summary>
    /// Modo de disponibilização: Venda, Listagem (só para mostrar)
    /// </summary>
    [Required]
    public string ModoDisponibilizacao { get; set; } = "Venda";
    
    /// <summary>
    /// Estado: Pendente, Activo, Inactivo
    /// </summary>
    public string Estado { get; set; } = "Pendente";
    
    /// <summary>
    /// Condição: Novo, Usado
    /// </summary>
    public string Condicao { get; set; } = "Novo";
    
    public int? Ano { get; set; }
    
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataActivacao { get; set; }
    public DateTime? DataUltimaActualizacao { get; set; }
    
    // Foreign keys
    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;
    
    public int? PaisId { get; set; }
    public virtual Pais? Pais { get; set; }
    
    public int? TemaId { get; set; }
    public virtual Tema? Tema { get; set; }
    
    [Required]
    public string FornecedorId { get; set; } = string.Empty;
    public virtual ApplicationUser Fornecedor { get; set; } = null!;
    
    // Navigation
    public virtual ICollection<ItemEncomenda> ItensEncomenda { get; set; } = new List<ItemEncomenda>();
}
