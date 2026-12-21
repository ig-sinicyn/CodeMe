namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal class CancellationTokenBinder : IParameterBinder
{
    public object? Bind(ParameterBindContext context) => context.Cancellation;
}