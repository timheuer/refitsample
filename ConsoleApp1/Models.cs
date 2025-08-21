using System.Text.Json.Serialization;

public enum AccountType { User, Organization }

public sealed class GitHubUser
{
    [JsonPropertyName("login")]
    public string Login { get; set; } = "";

    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AccountType Type { get; set; }
}
