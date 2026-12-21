namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal class ParseResultBinder : IParameterBinder
{
    public object? Bind(ParameterBindContext context) => context.ParseResult;
}