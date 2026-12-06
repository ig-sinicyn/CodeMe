using System.Reflection;

namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal class ModelBinder(
    Type resultType,
    ConstructorInfo? constructor,
    IReadOnlyCollection<IParameterBinder> ctorBinders,
    IReadOnlyDictionary<PropertyInfo, IParameterBinder> propertyBinders) : IModelBinder
{
    public object? Bind(ParameterBindContext context, object? instance)
    {
        instance ??= constructor == null
            ? Activator.CreateInstance(resultType, BindConstructorArgs(context))
            : constructor.Invoke(BindConstructorArgs(context));

        foreach (var (property, binder) in propertyBinders)
        {
            var propertyValue = property.CanRead && binder is IModelBinder memberBinder
                ? memberBinder.Bind(context, property.GetValue(instance))
                : binder.Bind(context);

            property.SetValue(instance, propertyValue);
        }

        return instance;
    }

    private object?[] BindConstructorArgs(ParameterBindContext context)
    {
        if (ctorBinders.Count == 0)
        {
            return [];
        }

        var args = new object?[ctorBinders.Count];
        var index = 0;
        foreach (var binder in ctorBinders)
        {
            args[index++] = binder.Bind(context);
        }

        return args;
    }
}