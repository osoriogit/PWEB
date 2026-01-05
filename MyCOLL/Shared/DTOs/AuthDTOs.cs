namespace Shared.DTOs;

public class LoginDTO
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterDTO
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string? Nome { get; set; }
    public string? Apelido { get; set; }
    public string? Morada { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Cidade { get; set; }
    public string? Pais { get; set; }
    public string? NIF { get; set; }
    
    /// <summary>
    /// Role to register as: Cliente or Fornecedor
    /// </summary>
    public string Role { get; set; } = "Cliente";
    
    // For Fornecedor
    public string? NomeEmpresa { get; set; }
    public string? DescricaoEmpresa { get; set; }
}

public class AuthResponseDTO
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? Token { get; set; }
    public DateTime? Expiration { get; set; }
    public UserDTO? User { get; set; }
}

public class ChangePasswordDTO
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
