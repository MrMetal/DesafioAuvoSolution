namespace GloboClima.Shared.Responses;

public class PaisResponse
{
    public string Name { get; set; } = default!;
    public string OfficialName { get; set; } = default!;
    public string Capital { get; set; } = default!;
    public string Region { get; set; } = default!;
    public string SubRegion { get; set; } = default!;
    public long Population { get; set; }
    public string Flag { get; set; } = default!;
}


public class PaisesResponse
{
    public int StatusCode { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<PaisData> Data { get; set; } = [];
    public List<string> Errors { get; set; } = [];
}

public class PaisData
{
    public string Name { get; set; } = string.Empty;
    public string OfficialName { get; set; } = string.Empty;
    public string Capital { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string SubRegion { get; set; } = string.Empty;
    public long Population { get; set; }
    public string Flag { get; set; } = string.Empty;
}