namespace GloboClima.Shared.Responses;

public class FavoritoResponse
{
    public Guid Id { get; set; } 
    public DateTime DataCadastro { get; set; } 
    public DateTime DataAlteracao { get; set; }
    public bool Ativo { get; set; }
    public string UsuarioId { get;  set; }
    public string Cidade { get;  set; }  // "Cidade" ou "Pais"
    public string Pais { get;  set; }
}