using Newtonsoft.Json;

namespace FaceAnonimizer.Web.Models;

public class AnonimizationDbModel
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("partitionId")]
    public string PartitionId => UserId;

    [JsonProperty("userId")]
    public string UserId { get; set; }

    [JsonProperty("dateRequested")]
    public DateTime DateRequested { get; set; }

    [JsonProperty("dateCompleted")]
    public DateTime? DateCompleted { get; set; }

    [JsonProperty("success")]
    public bool Success { get; set; }

    [JsonProperty("inputFiles")]
    public List<AnonimizationFile> InputFiles { get; set; } = [];

    [JsonProperty("outputFiles")]
    public List<AnonimizationFile> OutputFiles { get; set; } = [];

    [JsonProperty("errorFiles")]
    public List<AnonimizationFile> ErrorFiles { get; set; } = [];

    [JsonProperty("status")]
    public string Status { get; set; }
}