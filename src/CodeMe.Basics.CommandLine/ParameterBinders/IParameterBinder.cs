namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal interface IParameterBinder
{
    object? Bind(ParameterBindContext context);
}