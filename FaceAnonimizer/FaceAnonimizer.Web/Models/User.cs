using Newtonsoft.Json;

namespace FaceAnonimizer.Web.Models
{
    public class User
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("partitionId")]
        public string PartitionId => Email.First().ToString();

        [JsonProperty("passwordHash")]
        public string PasswordHash { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }
}
