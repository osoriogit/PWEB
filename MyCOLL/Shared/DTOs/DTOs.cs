namespace Shared.DTOs;

public class CategoriaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? ImagemUrl { get; set; }
    public bool Activo { get; set; }
    public int? CategoriaPaiId { get; set; }
    public string? CategoriaPaiNome { get; set; }
    public List<CategoriaDTO> SubCategorias { get; set; } = new();
}

public class PaisDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? CodigoISO { get; set; }
    public string? BandeiraUrl { get; set; }
    public bool Activo { get; set; }
}

public class TemaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? ImagemUrl { get; set; }
    public bool Activo { get; set; }
}

public class ProdutoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal PrecoBase { get; set; }
    public decimal PrecoFinal { get; set; }
    public int Stock { get; set; }
    public string? ImagemUrl { get; set; }
    public string Tipo { get; set; } = "Coleccionavel";
    public string ModoDisponibilizacao { get; set; } = "Venda";
    public string Estado { get; set; } = "Pendente";
    public string Condicao { get; set; } = "Novo";
    public int? Ano { get; set; }
    public DateTime DataCriacao { get; set; }
    
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    
    public int? PaisId { get; set; }
    public string? PaisNome { get; set; }
    
    public int? TemaId { get; set; }
    public string? TemaNome { get; set; }
    
    public string FornecedorId { get; set; } = string.Empty;
    public string? FornecedorNome { get; set; }
}

public class ProdutoCreateDTO
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal PrecoBase { get; set; }
    public int Stock { get; set; }
    public string? ImagemUrl { get; set; }
    public string Tipo { get; set; } = "Coleccionavel";
    public string ModoDisponibilizacao { get; set; } = "Venda";
    public string Condicao { get; set; } = "Novo";
    public int? Ano { get; set; }
    public int CategoriaId { get; set; }
    public int? PaisId { get; set; }
    public int? TemaId { get; set; }
}

public class ProdutoUpdateDTO
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal PrecoBase { get; set; }
    public int Stock { get; set; }
    public string? ImagemUrl { get; set; }
    public string ModoDisponibilizacao { get; set; } = "Venda";
    public string Condicao { get; set; } = "Novo";
    public int? Ano { get; set; }
    public int CategoriaId { get; set; }
    public int? PaisId { get; set; }
    public int? TemaId { get; set; }
}

public class EncomendaDTO
{
    public int Id { get; set; }
    public string ClienteId { get; set; } = string.Empty;
    public string? ClienteNome { get; set; }
    public DateTime DataEncomenda { get; set; }
    public string Estado { get; set; } = "Pendente";
    public decimal Total { get; set; }
    public string? MoradaEntrega { get; set; }
    public string? CodigoPostalEntrega { get; set; }
    public string? CidadeEntrega { get; set; }
    public string? PaisEntrega { get; set; }
    public bool Pago { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string? MetodoPagamento { get; set; }
    public DateTime? DataExpedicao { get; set; }
    public string? CodigoRastreio { get; set; }
    public List<ItemEncomendaDTO> Itens { get; set; } = new();
}

public class EncomendaCreateDTO
{
    public string? MoradaEntrega { get; set; }
    public string? CodigoPostalEntrega { get; set; }
    public string? CidadeEntrega { get; set; }
    public string? PaisEntrega { get; set; }
    public string? MetodoPagamento { get; set; }
    public List<ItemEncomendaCreateDTO> Itens { get; set; } = new();
}

public class ItemEncomendaDTO
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string? ProdutoNome { get; set; }
    public string? ProdutoImagemUrl { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class ItemEncomendaCreateDTO
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}

public class UserDTO
{
    public string Id { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Nome { get; set; }
    public string? Apelido { get; set; }
    public string? Morada { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Cidade { get; set; }
    public string? Pais { get; set; }
    public string? NIF { get; set; }
    public string Estado { get; set; } = "Pendente";
    public string? NomeEmpresa { get; set; }
    public string? DescricaoEmpresa { get; set; }
    public DateTime DataRegisto { get; set; }
    public List<string> Roles { get; set; } = new();
}
