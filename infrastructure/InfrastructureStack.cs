
using Amazon.CDK;
using Amazon.CDK.AWS.Lambda;
using Amazon.CDK.AWS.IAM;
using Amazon.CDK.AWS.Logs;
using Amazon.CDK.AWS.CloudWatch;
using Constructs;

namespace Infrastructure;

public class InfrastructureStack : Stack
{
    public InfrastructureStack(
        Construct scope,
        string id,
        StackProps props,
        string environmentName)
        : base(scope, id, props)
    {
        // Lambda execution role
        var functionRole = new Role(
            this,
            "HelloLambdaExecutionRole",
            new RoleProps
            {
                RoleName = $"hello-lambda-role-{environmentName}",
                AssumedBy = new ServicePrincipal("lambda.amazonaws.com"),
                ManagedPolicies =
                [
                    ManagedPolicy.FromAwsManagedPolicyName(
                        "service-role/AWSLambdaBasicExecutionRole")
                ]
            });

        // Lambda function
        var function = new Function(
            this,
            "HelloLambdaFunction",
            new FunctionProps
            {
                FunctionName =
                    $"dotnet-lambda-practice-{environmentName}",

                Runtime = Runtime.DOTNET_10,

                Handler =
                    "HelloLambda::HelloLambda.Function::FunctionHandler",

                Code = Code.FromAsset("../artifacts/publish"),

                Role = functionRole,

                MemorySize = 256,

                Timeout = Duration.Seconds(15)
            });

        // CloudWatch log group
        var logGroup = new LogGroup(
            this,
            "HelloLambdaLogGroup",
            new LogGroupProps
            {
                LogGroupName = $"/aws/lambda/{function.FunctionName}",
                Retention = RetentionDays.ONE_WEEK,
                RemovalPolicy = RemovalPolicy.DESTROY
            });

        // Lambda error metric
        var errorMetric = function.MetricErrors(
            new MetricOptions
            {
                Period = Duration.Minutes(5),
                Statistic = "Sum"
            });

        // CloudWatch alarm
        var errorAlarm = new Alarm(
            this,
            "HelloLambdaErrorAlarm",
            new AlarmProps
            {
                AlarmName =
                    $"hello-lambda-errors-{environmentName}",

                Metric = errorMetric,

                Threshold = 1,

                EvaluationPeriods = 1,

                ComparisonOperator =
                    ComparisonOperator.GREATER_THAN_OR_EQUAL_TO_THRESHOLD,

                AlarmDescription =
                    $"Lambda error alarm for {environmentName}"
            });

        // CloudFormation outputs
        new CfnOutput(
            this,
            "LambdaFunctionName",
            new CfnOutputProps
            {
                Value = function.FunctionName
            });

        new CfnOutput(
            this,
            "LambdaExecutionRole",
            new CfnOutputProps
            {
                Value = functionRole.RoleArn
            });

        new CfnOutput(
            this,
            "CloudWatchAlarmName",
            new CfnOutputProps
            {
                Value = errorAlarm.AlarmName
            });

        new CfnOutput(
            this,
            "Environment",
            new CfnOutputProps
            {
                Value = environmentName
            });
    }
}
