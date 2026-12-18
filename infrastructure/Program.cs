
using Amazon.CDK;
using Infrastructure;

var app = new App();

var environment =
    app.Node.TryGetContext("environment")?.ToString() ?? "dev";

if (environment != "dev" && environment != "prod")
{
    throw new InvalidOperationException(
        $"Invalid environment: {environment}");
}

var account = System.Environment.GetEnvironmentVariable(
    "CDK_DEFAULT_ACCOUNT");

var region = System.Environment.GetEnvironmentVariable(
    "CDK_DEFAULT_REGION") ?? "us-east-1";

new InfrastructureStack(
    app,
    $"HelloLambdaStack-{environment}",
    new StackProps
    {
        Env = new Amazon.CDK.Environment
        {
            Account = account,
            Region = region
        },
        Description = $"Hello Lambda infrastructure - {environment}"
    },
    environment
);

app.Synth();
