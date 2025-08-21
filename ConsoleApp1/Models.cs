using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

public enum AccountType { User, Organization }

public sealed class GitHubUser
{
    [JsonProperty("login")]
    public string Login { get; set; } = "";

    [JsonProperty("type")]
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType Type { get; set; }
}
