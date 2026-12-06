using System.CommandLine;

namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal class OptionBinder<T>(Option<T> option) : IParameterBinder
{
    public object? Bind(ParameterBindContext context) => context.ParseResult.GetValue(option);
}