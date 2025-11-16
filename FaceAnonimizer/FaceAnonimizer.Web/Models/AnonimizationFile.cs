using Newtonsoft.Json;

namespace FaceAnonimizer.Web.Models;

public class AnonimizationFile
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("originalName")]
    public string OriginalName { get; set; }

    [JsonProperty("size")]
    public long Size { get; set; }
}