using HelloLambda;
using Xunit;

namespace HelloLambda.Tests;

public class FunctionTests
{
    [Fact]
    public void FunctionHandler_ReturnsExpectedMessage()
    {
        var function = new Function();

        var result = function.FunctionHandler("test", null);

        Assert.Equal(
            "Hi! Hello from .NET Lambda application.",
            result
        );
    }
}