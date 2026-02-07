using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using NUnit.Framework;

namespace Issue5120;

public class Tests
{
    [SetUp]
    public void Setup() => Console.WriteLine($"Running {TestContext.CurrentContext.Test.Name}");

    [Test]
    public void SuppressedExecutionContext()
    {
        var server = StartServer();
        server.CreateRequest("/").GetAsync().Wait();
    }

    [Test]
    public void PreservedExecutionContext()
    {
        var server = StartServer();
        server.PreserveExecutionContext = true;
        server.CreateRequest("/").GetAsync().Wait();
    }

    private static TestServer StartServer() => new WebApplicationFactory<Program>().Server;
}
