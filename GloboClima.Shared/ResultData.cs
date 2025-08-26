using Newtonsoft.Json;

namespace GloboClima.Shared;

public class Result<T>
{
    [JsonProperty("statusCode")]
    public int? StatusCode { get; set; }

    [JsonProperty("success")]
    public bool Success { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public T? Data { get; set; }

    [JsonProperty("errors")]
    public IEnumerable<string>? Errors { get; set; } = [];
}

public class ResultData
{
    [JsonProperty("statusCode")]
    public int? StatusCode { get; set; }

    [JsonProperty("success")]
    public bool Success { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public object? Data { get; set; }

    [JsonProperty("errors")]
    public IEnumerable<string>? Errors { get; set; } = [];
}
