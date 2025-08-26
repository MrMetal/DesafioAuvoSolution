namespace GloboClima.Shared.Responses;

public class ClimaResponse
{
    public string? Cidade { get; set; } 
    public string? Descricao { get; set; } 
    public double Temperatura { get; set; }
    public double SensacaoTermica { get; set; }
}