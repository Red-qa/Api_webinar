using FluentAssertions;
using RestSharp;
using System.Net;
using System.Threading.Tasks;
using TestProject2.framework;
using Xunit;

public class ApiTestFixture : IAsyncLifetime
{
    string stend = ConfigReader.Environment;
    string user = ConfigReader.User;
    string password = ConfigReader.Password;
    public RestClient Client { get; private set; }
    public string Cookies { get; private set; }

    // Метод выполнится АСИНХРОННО перед тестами
    public async Task InitializeAsync()

    {
        var cookieContainer = new System.Net.CookieContainer();
        var options = new RestClientOptions("https://" + stend + ".mts-link.ru")
        {
            CookieContainer = cookieContainer
        };
         Client = new RestClient(options);

        var loginRequest = new RestRequest("/api/login", Method.Post);
        loginRequest.AddParameter("email", user);
        loginRequest.AddParameter("password", password);
        loginRequest.AddParameter("rememberMe", "true");
        loginRequest.AddParameter("strictDomainAccess", "true");
        loginRequest.AddParameter("host", stend + ".mts-link.ru");

        var responselogin = await Client.ExecuteAsync(loginRequest);
        responselogin.StatusCode.Should().Be(HttpStatusCode.OK);

        var dataRequest = new RestRequest("/api/login", Method.Get);
        var response1 = await Client.ExecuteAsync(dataRequest);
        response1.StatusCode.Should().Be(HttpStatusCode.OK);

    }

    public Task DisposeAsync() => Task.CompletedTask; // Очистка, если нужна
}

