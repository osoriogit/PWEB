using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Shared.DTOs;
using Shared.Models;

namespace APIRestFull.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDTO>> Register([FromBody] RegisterDTO model)
    {
        if (model.Password != model.ConfirmPassword)
        {
            return BadRequest(new AuthResponseDTO { Success = false, Message = "As passwords não coincidem" });
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Nome = model.Nome,
            Apelido = model.Apelido,
            Morada = model.Morada,
            CodigoPostal = model.CodigoPostal,
            Cidade = model.Cidade,
            Pais = model.Pais,
            NIF = model.NIF,
            NomeEmpresa = model.NomeEmpresa,
            DescricaoEmpresa = model.DescricaoEmpresa,
            Estado = "Pendente"
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new AuthResponseDTO 
            { 
                Success = false, 
                Message = string.Join(", ", result.Errors.Select(e => e.Description)) 
            });
        }

        // Add role
        var role = model.Role == "Fornecedor" ? "Fornecedor" : "Cliente";
        await _userManager.AddToRoleAsync(user, role);

        return Ok(new AuthResponseDTO 
        { 
            Success = true, 
            Message = "Registo efetuado com sucesso. A sua conta está pendente de aprovação." 
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDTO>> Login([FromBody] LoginDTO model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return Unauthorized(new AuthResponseDTO { Success = false, Message = "Credenciais inválidas" });
        }

        if (user.Estado != "Activo")
        {
            return Unauthorized(new AuthResponseDTO { Success = false, Message = "A sua conta está pendente de aprovação" });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

        if (!result.Succeeded)
        {
            return Unauthorized(new AuthResponseDTO { Success = false, Message = "Credenciais inválidas" });
        }

        var token = await GenerateJwtToken(user);
        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new AuthResponseDTO
        {
            Success = true,
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpirationMinutes"] ?? "60")),
            User = new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                Nome = user.Nome,
                Apelido = user.Apelido,
                Morada = user.Morada,
                CodigoPostal = user.CodigoPostal,
                Cidade = user.Cidade,
                Pais = user.Pais,
                NIF = user.NIF,
                Estado = user.Estado,
                NomeEmpresa = user.NomeEmpresa,
                DescricaoEmpresa = user.DescricaoEmpresa,
                DataRegisto = user.DataRegisto,
                Roles = roles.ToList()
            }
        });
    }

    private async Task<string> GenerateJwtToken(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Name, user.Nome ?? user.Email ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["JwtSettings:SecretKey"] ?? "MyCOLL_SuperSecretKey_2024_MustBe32CharsLong!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpirationMinutes"] ?? "60"));

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"] ?? "MyCOLL",
            audience: _configuration["JwtSettings:Audience"] ?? "MyCOLLUsers",
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
