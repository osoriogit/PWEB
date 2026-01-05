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
public class EncomendasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EncomendasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("minhas")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<List<EncomendaDTO>>> GetMinhasEncomendas()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var encomendas = await _context.Encomendas
            .Include(e => e.Cliente)
            .Include(e => e.Itens)
                .ThenInclude(i => i.Produto)
            .Where(e => e.ClienteId == userId)
            .OrderByDescending(e => e.DataEncomenda)
            .ToListAsync();

        return encomendas.Select(MapToDTO).ToList();
    }

    [HttpGet("minhas-vendas")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<ActionResult<List<EncomendaDTO>>> GetMinhasVendas()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var encomendas = await _context.Encomendas
            .Include(e => e.Cliente)
            .Include(e => e.Itens)
                .ThenInclude(i => i.Produto)
            .Where(e => e.Itens.Any(i => i.Produto.FornecedorId == userId))
            .OrderByDescending(e => e.DataEncomenda)
            .ToListAsync();

        return encomendas.Select(MapToDTO).ToList();
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<EncomendaDTO>> GetEncomenda(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var encomenda = await _context.Encomendas
            .Include(e => e.Cliente)
            .Include(e => e.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (encomenda == null)
            return NotFound();

        // Check if user has access to this order
        var isClient = encomenda.ClienteId == userId;
        var isFornecedor = encomenda.Itens.Any(i => i.Produto.FornecedorId == userId);

        if (!isClient && !isFornecedor)
            return Forbid();

        return MapToDTO(encomenda);
    }

    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<EncomendaDTO>> CreateEncomenda([FromBody] EncomendaCreateDTO dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (dto.Itens == null || dto.Itens.Count == 0)
            return BadRequest("A encomenda deve ter pelo menos um item");

        var encomenda = new Encomenda
        {
            ClienteId = userId,
            MoradaEntrega = dto.MoradaEntrega,
            CodigoPostalEntrega = dto.CodigoPostalEntrega,
            CidadeEntrega = dto.CidadeEntrega,
            PaisEntrega = dto.PaisEntrega,
            MetodoPagamento = dto.MetodoPagamento,
            Estado = "Pendente",
            Pago = true, // Simulated payment
            DataPagamento = DateTime.UtcNow
        };

        decimal total = 0;

        foreach (var itemDto in dto.Itens)
        {
            var produto = await _context.Produtos.FindAsync(itemDto.ProdutoId);
            if (produto == null)
                return BadRequest($"Produto {itemDto.ProdutoId} não encontrado");

            if (produto.Estado != "Activo")
                return BadRequest($"Produto {produto.Nome} não está disponível");

            if (produto.ModoDisponibilizacao != "Venda")
                return BadRequest($"Produto {produto.Nome} não está à venda");

            if (produto.Stock < itemDto.Quantidade)
                return BadRequest($"Stock insuficiente para {produto.Nome}");

            var item = new ItemEncomenda
            {
                ProdutoId = itemDto.ProdutoId,
                Quantidade = itemDto.Quantidade,
                PrecoUnitario = produto.PrecoFinal
            };

            encomenda.Itens.Add(item);
            total += item.PrecoUnitario * item.Quantidade;

            // Update stock
            produto.Stock -= itemDto.Quantidade;
        }

        encomenda.Total = total;

        _context.Encomendas.Add(encomenda);
        await _context.SaveChangesAsync();

        // Reload with includes
        await _context.Entry(encomenda).Reference(e => e.Cliente).LoadAsync();
        foreach (var item in encomenda.Itens)
        {
            await _context.Entry(item).Reference(i => i.Produto).LoadAsync();
        }

        return CreatedAtAction(nameof(GetEncomenda), new { id = encomenda.Id }, MapToDTO(encomenda));
    }

    private static EncomendaDTO MapToDTO(Encomenda e) => new()
    {
        Id = e.Id,
        ClienteId = e.ClienteId,
        ClienteNome = e.Cliente?.Nome,
        DataEncomenda = e.DataEncomenda,
        Estado = e.Estado,
        Total = e.Total,
        MoradaEntrega = e.MoradaEntrega,
        CodigoPostalEntrega = e.CodigoPostalEntrega,
        CidadeEntrega = e.CidadeEntrega,
        PaisEntrega = e.PaisEntrega,
        Pago = e.Pago,
        DataPagamento = e.DataPagamento,
        MetodoPagamento = e.MetodoPagamento,
        DataExpedicao = e.DataExpedicao,
        CodigoRastreio = e.CodigoRastreio,
        Itens = e.Itens.Select(i => new ItemEncomendaDTO
        {
            Id = i.Id,
            ProdutoId = i.ProdutoId,
            ProdutoNome = i.Produto?.Nome,
            ProdutoImagemUrl = i.Produto?.ImagemUrl,
            Quantidade = i.Quantidade,
            PrecoUnitario = i.PrecoUnitario,
            Subtotal = i.Subtotal
        }).ToList()
    };
}
