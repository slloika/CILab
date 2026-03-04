using Xunit;
using GreetingModule;

namespace Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_ShouldReturnHelloMessage()
    {
        var greeter = new Greeter();
        Assert.Equal("Hello, World!", greeter.Greet("World"));
    }
}
