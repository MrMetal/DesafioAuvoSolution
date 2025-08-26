namespace GloboClima.Shared.Requests;

public class FavoritoRequest
{
    public string UsuarioId { get;  set; }
    public string? Cidade { get; set; }
    public string? Pais { get; set; }
}