using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.DTOs;

namespace APIRestFull.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoriaDTO>>> GetCategorias()
    {
        var categorias = await _context.Categorias
            .Where(c => c.Activo && c.CategoriaPaiId == null)
            .ToListAsync();

        return categorias.Select(c => new CategoriaDTO
        {
            Id = c.Id,
            Nome = c.Nome,
            Descricao = c.Descricao,
            ImagemUrl = c.ImagemUrl,
            Activo = c.Activo
        }).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaDTO>> GetCategoria(int id)
    {
        var categoria = await _context.Categorias
            .Include(c => c.CategoriaPai)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null)
            return NotFound();

        return new CategoriaDTO
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao,
            ImagemUrl = categoria.ImagemUrl,
            Activo = categoria.Activo,
            CategoriaPaiId = categoria.CategoriaPaiId,
            CategoriaPaiNome = categoria.CategoriaPai?.Nome
        };
    }

    [HttpGet("{id}/subcategorias")]
    public async Task<ActionResult<List<CategoriaDTO>>> GetSubCategorias(int id)
    {
        var subcategorias = await _context.Categorias
            .Where(c => c.Activo && c.CategoriaPaiId == id)
            .ToListAsync();

        return subcategorias.Select(c => new CategoriaDTO
        {
            Id = c.Id,
            Nome = c.Nome,
            Descricao = c.Descricao,
            ImagemUrl = c.ImagemUrl,
            Activo = c.Activo,
            CategoriaPaiId = c.CategoriaPaiId
        }).ToList();
    }
}

[ApiController]
[Route("api/[controller]")]
public class PaisesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PaisesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<PaisDTO>>> GetPaises()
    {
        var paises = await _context.Paises
            .Where(p => p.Activo)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        return paises.Select(p => new PaisDTO
        {
            Id = p.Id,
            Nome = p.Nome,
            CodigoISO = p.CodigoISO,
            BandeiraUrl = p.BandeiraUrl,
            Activo = p.Activo
        }).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaisDTO>> GetPais(int id)
    {
        var pais = await _context.Paises.FindAsync(id);

        if (pais == null)
            return NotFound();

        return new PaisDTO
        {
            Id = pais.Id,
            Nome = pais.Nome,
            CodigoISO = pais.CodigoISO,
            BandeiraUrl = pais.BandeiraUrl,
            Activo = pais.Activo
        };
    }
}

[ApiController]
[Route("api/[controller]")]
public class TemasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TemasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<TemaDTO>>> GetTemas()
    {
        var temas = await _context.Temas
            .Where(t => t.Activo)
            .OrderBy(t => t.Nome)
            .ToListAsync();

        return temas.Select(t => new TemaDTO
        {
            Id = t.Id,
            Nome = t.Nome,
            Descricao = t.Descricao,
            ImagemUrl = t.ImagemUrl,
            Activo = t.Activo
        }).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TemaDTO>> GetTema(int id)
    {
        var tema = await _context.Temas.FindAsync(id);

        if (tema == null)
            return NotFound();

        return new TemaDTO
        {
            Id = tema.Id,
            Nome = tema.Nome,
            Descricao = tema.Descricao,
            ImagemUrl = tema.ImagemUrl,
            Activo = tema.Activo
        };
    }
}
