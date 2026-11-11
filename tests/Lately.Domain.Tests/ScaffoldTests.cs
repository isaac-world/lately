using System.Reflection;

namespace Lately.Domain.Tests;

public class ScaffoldTests
{
    [Fact]
    public void Domain_assembly_loads()
    {
        var assembly = Assembly.Load("Lately.Domain");

        Assert.Equal("Lately.Domain", assembly.GetName().Name);
    }
}
