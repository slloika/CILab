using Xunit;
using CalculatorModule;

namespace Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ShouldReturnSum()
    {
        var calc = new Calculator();
        Assert.Equal(5, calc.Add(2, 3));
    }

    [Fact]
    public void Subtract_ShouldReturnDifference()
    {
        var calc = new Calculator();
        Assert.Equal(7, calc.Subtract(10, 3));
    }
}


