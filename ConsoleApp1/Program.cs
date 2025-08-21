using Refit;

var api = RestService.For<IGitHubApi>("https://api.github.com");
var me = await api.GetUserAsync("octocat");
Console.WriteLine($"{me.Login} ({me.Type})");
