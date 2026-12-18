using Amazon.Lambda.Core;

[assembly: LambdaSerializer(
    typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer)
)]

namespace HelloLambda;

public class Function
{
    public string FunctionHandler(string input, ILambdaContext context)
    {
        context?.Logger?.LogInformation("Lambda function executed.");

        return "Hi! Hello from .NET Lambda application.";
    }
}