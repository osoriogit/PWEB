using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.DTOs;
using Shared.Models;

namespace APIRestFull.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProdutosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProdutoDTO>>> GetProdutos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] int? paisId = null,
        [FromQuery] int? temaId = null,
        [FromQuery] string? tipo = null,
        [FromQuery] string? modoDisponibilizacao = null)
    {
        var query = _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Pais)
            .Include(p => p.Tema)
            .Include(p => p.Fornecedor)
            .Where(p => p.Estado == "Activo")
            .AsQueryable();

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId);
        
        if (paisId.HasValue)
            query = query.Where(p => p.PaisId == paisId);
        
        if (temaId.HasValue)
            query = query.Where(p => p.TemaId == temaId);
        
        if (!string.IsNullOrEmpty(tipo))
            query = query.Where(p => p.Tipo == tipo);
        
        if (!string.IsNullOrEmpty(modoDisponibilizacao))
            query = query.Where(p => p.ModoDisponibilizacao == modoDisponibilizacao);

        var produtos = await query.ToListAsync();

        return produtos.Select(MapToDTO).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoDTO>> GetProduto(int id)
    {
        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Pais)
            .Include(p => p.Tema)
            .Include(p => p.Fornecedor)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto == null)
            return NotFound();

        return MapToDTO(produto);
    }

    [HttpGet("destaque")]
    public async Task<ActionResult<ProdutoDTO>> GetProdutoDestaque()
    {
        var count = await _context.Produtos.Where(p => p.Estado == "Activo").CountAsync();
        if (count == 0)
            return NotFound();

        var random = new Random();
        var skip = random.Next(count);

        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Pais)
            .Include(p => p.Tema)
            .Include(p => p.Fornecedor)
            .Where(p => p.Estado == "Activo")
            .Skip(skip)
            .FirstOrDefaultAsync();

        if (produto == null)
            return NotFound();

        return MapToDTO(produto);
    }

    [HttpGet("meus")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<List<ProdutoDTO>>> GetMeusProdutos()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var produtos = await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Pais)
            .Include(p => p.Tema)
            .Include(p => p.Fornecedor)
            .Where(p => p.FornecedorId == userId)
            .ToListAsync();

        return produtos.Select(MapToDTO).ToList();
    }

    [HttpPost]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<ProdutoDTO>> CreateProduto([FromBody] ProdutoCreateDTO dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            PrecoBase = dto.PrecoBase,
            Stock = dto.Stock,
            ImagemUrl = dto.ImagemUrl,
            Tipo = dto.Tipo,
            ModoDisponibilizacao = dto.ModoDisponibilizacao,
            Condicao = dto.Condicao,
            Ano = dto.Ano,
            CategoriaId = dto.CategoriaId,
            PaisId = dto.PaisId,
            TemaId = dto.TemaId,
            FornecedorId = userId,
            Estado = "Pendente"
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();
        await _context.Entry(produto).Reference(p => p.Fornecedor).LoadAsync();

        return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, MapToDTO(produto));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<ProdutoDTO>> UpdateProduto(int id, [FromBody] ProdutoCreateDTO dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
            return NotFound();

        if (produto.FornecedorId != userId)
            return Forbid();

        produto.Nome = dto.Nome;
        produto.Descricao = dto.Descricao;
        produto.PrecoBase = dto.PrecoBase;
        produto.Stock = dto.Stock;
        produto.ImagemUrl = dto.ImagemUrl;
        produto.Tipo = dto.Tipo;
        produto.ModoDisponibilizacao = dto.ModoDisponibilizacao;
        produto.Condicao = dto.Condicao;
        produto.Ano = dto.Ano;
        produto.CategoriaId = dto.CategoriaId;
        produto.PaisId = dto.PaisId;
        produto.TemaId = dto.TemaId;
        produto.Estado = "Pendente"; // Reset to pending after edit
        produto.DataUltimaActualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();
        await _context.Entry(produto).Reference(p => p.Fornecedor).LoadAsync();

        return MapToDTO(produto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
            return NotFound();

        if (produto.FornecedorId != userId)
            return Forbid();

        // Check if product has orders
        var hasOrders = await _context.ItensEncomenda.AnyAsync(i => i.ProdutoId == id);
        if (hasOrders)
            return BadRequest("Não é possível apagar um produto que já foi encomendado");

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ProdutoDTO MapToDTO(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        PrecoBase = p.PrecoBase,
        PrecoFinal = p.PrecoFinal,
        Stock = p.Stock,
        ImagemUrl = p.ImagemUrl,
        Tipo = p.Tipo,
        ModoDisponibilizacao = p.ModoDisponibilizacao,
        Estado = p.Estado,
        Condicao = p.Condicao,
        Ano = p.Ano,
        DataCriacao = p.DataCriacao,
        CategoriaId = p.CategoriaId,
        CategoriaNome = p.Categoria?.Nome,
        PaisId = p.PaisId,
        PaisNome = p.Pais?.Nome,
        TemaId = p.TemaId,
        TemaNome = p.Tema?.Nome,
        FornecedorId = p.FornecedorId,
        FornecedorNome = p.Fornecedor?.NomeEmpresa ?? p.Fornecedor?.Nome
    };
}
