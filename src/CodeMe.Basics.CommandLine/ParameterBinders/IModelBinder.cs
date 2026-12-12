namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal interface IModelBinder : IParameterBinder
{
    object? Bind(ParameterBindContext context, object? instance);

    object? IParameterBinder.Bind(ParameterBindContext context) => Bind(context, null);
}