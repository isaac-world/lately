using System.Reflection;

namespace Lately.Application.Tests;

public class ScaffoldTests
{
    [Fact]
    public void Application_assembly_loads()
    {
        var assembly = Assembly.Load("Lately.Application");

        Assert.Equal("Lately.Application", assembly.GetName().Name);
    }
}
