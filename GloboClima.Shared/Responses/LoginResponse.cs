using System.ComponentModel.DataAnnotations;

namespace GloboClima.Shared.Responses;


public class LoginViewModel
{

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [EmailAddress(ErrorMessage = "O campo {0} está em formato inválido")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "A Senha é obrigatório")]
    [StringLength(15, ErrorMessage = "A Senha precisa ter entre {2} e {1} caracteres", MinimumLength = 6)]
    public string Password { get; set; } = default!;
}

//JWT
internal class TokenSettings
{
    public static bool IsAuthenticated { get; set; }

    public static UserResult LoginViewModel { get; set; } = default!;
}

public class RegisterResult
{
    public bool Success { get; set; }
    public object Data { get; set; } = default!;
}

public class LoginResult
{
    public bool Success { get; set; }
    public UserResult Data { get; set; } = default!;
}
public class UserResult
{
    public string AccessToken { get; set; } = default!;
    public double ExpiresIn { get; set; }
    public UserToken UserToken { get; set; } = default!;
}

public class UserToken
{
    public string Id { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string NomeUsuario { get; set; } = default!;
    public string SobreNome { get; set; } = default!;
    public bool Bloqueado { get; set; }
    public bool CadastroCompleto { get; set; }
    public IEnumerable<Claim> Claims { get; set; } = default!;
}

public class Claim
{
    public string Value { get; set; } = default!;
    public string Type { get; set; } = default!;
}