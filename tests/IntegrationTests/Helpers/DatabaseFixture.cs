namespace IntegrationTests.Helpers;

public class DatabaseFixture : IDisposable
{
    public TestWebApplicationFactory Factory { get; } = new();
    public HttpClient Client { get; }

    public DatabaseFixture()
    {
        Client = Factory.CreateClient();
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}
