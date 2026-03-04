using Xunit;
using CalculatorModule;
using GreetingModule;

namespace Tests;

public class IntegrationTests
{
    [Fact]
    public void Modules_ShouldWorkTogether()
    {
        var calc = new Calculator();
        var greeter = new Greeter();

        var sum = calc.Add(10, 20);
        var message = greeter.Greet($"User {sum}");

        Assert.Equal("Hello, User 30!", message);
    }
}
