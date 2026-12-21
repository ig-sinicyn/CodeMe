using System.CommandLine;

namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal sealed class ArgumentBinder<T>(Argument<T> argument) : IParameterBinder
{
    public object? Bind(ParameterBindContext context) => context.ParseResult.GetValue(argument);
}