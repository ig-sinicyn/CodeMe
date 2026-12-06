using System.CommandLine;
using System.Reflection;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandParameterFactory
{
    public static void SetCommandParameters(Command command, MethodInfo method, List<IParameterBinder> binders)
    {
        var nullabilityContext = new NullabilityInfoContext();
        foreach (var parameter in method.GetParameters())
        {
            CommandTypeExtensions.AssertIsValidParameter(parameter);

            binders.Add(
                SetParameter(
                    command, new ParameterReflectionInfo(parameter, nullabilityContext), nullabilityContext));
        }
    }

    private static IParameterBinder SetParameter(
        Command command,
        IParameterReflectionInfo parameter,
        NullabilityInfoContext nullabilityContext)
    {
        var parameterType = parameter.ParameterType;
        if (parameterType == typeof(ParseResult))
        {
            return new ParseResultBinder();
        }

        if (parameterType == typeof(CancellationToken))
        {
            return new CancellationTokenBinder();
        }

        if (CommandTypeExtensions.IsSimpleParameter(parameterType))
        {
            var symbol = CreateParameter(parameter);
            return SetParameter(command, symbol);
        }

        return SetModelParameter(command, parameter, nullabilityContext);
    }

    private static IParameterBinder SetParameter(Command command, Symbol symbol)
    {
        IParameterBinder binder;
        if (symbol is Argument arg)
        {
            command.Arguments.Add(arg);

            var binderType =
                typeof(ArgumentBinder<>).MakeGenericType(arg.GetType().GenericTypeArguments[0]);
            binder = (IParameterBinder)Activator.CreateInstance(binderType, arg)!;
        }
        else
        {
            command.Add((Option)symbol);

            var binderType =
                typeof(OptionBinder<>).MakeGenericType(symbol.GetType().GenericTypeArguments[0]);
            binder = (IParameterBinder)Activator.CreateInstance(binderType, symbol)!;
        }

        return binder;
    }

    private static IModelBinder SetModelParameter(
        Command command,
        IParameterReflectionInfo parameter,
        NullabilityInfoContext nullabilityContext)
    {
        var parameterType = parameter.ParameterType;
        var constructorBinders = new List<IParameterBinder>();
        var ctorParameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var ctor = parameterType.GetConstructors(BindingFlags.Public).SingleOrDefault();
        if (ctor != null)
        {
            foreach (var constructorParameter in ctor.GetParameters())
            {
                CommandTypeExtensions.AssertIsValidParameter(constructorParameter);
                ctorParameterNames.Add(constructorParameter.Name!);

                constructorBinders.Add(
                    SetParameter(
                        command,
                        new ParameterReflectionInfo(constructorParameter, nullabilityContext, parent: parameter),
                        nullabilityContext));
            }
        }

        var propertyBinders = new Dictionary<PropertyInfo, IParameterBinder>();
        foreach (var property in parameterType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            CommandTypeExtensions.AssertIsValidProperty(property);

            if (!property.CanWrite || ctorParameterNames.Contains(property.Name))
            {
                continue;
            }

            propertyBinders[property] = SetParameter(
                command,
                new PropertyReflectionInfo(property, nullabilityContext, parent: parameter),
                nullabilityContext);
        }

        return new ModelBinder(parameterType, ctor, constructorBinders, propertyBinders);
    }

    private static Symbol CreateParameter(IParameterReflectionInfo parameter)
    {
        var attribute = parameter.GetCustomAttribute<CommandParameterAttributeBase>(inherit: true);
        var parameterInfo = new CommandParameterInfo(
            Name: attribute?.Name ?? parameter.Name,
            Description: attribute?.Description,
            IsArgument: attribute?.IsArgument ?? parameter.IsRootParameter,
            IsOptional: attribute?.DefaultValue != null
            || parameter.DefaultValue != null
            || parameter.IsOptional,
            DefaultValue: attribute?.DefaultValue ?? parameter.DefaultValue);

        var method = parameterInfo.IsArgument
            ? typeof(CommandParameterFactory).GetMethod(
                nameof(CreateArgumentCore), BindingFlags.NonPublic | BindingFlags.Static)!
            : typeof(CommandParameterFactory).GetMethod(
                nameof(CreateOptionCore), BindingFlags.NonPublic | BindingFlags.Static)!;

        return (Symbol)method.MakeGenericMethod(parameter.ParameterType).Invoke(null, [parameterInfo])!;
    }

    private static Argument<T> CreateArgumentCore<T>(CommandParameterInfo parameterInfo)
    {
        var type = typeof(T);
        return new Argument<T>(
            CommandNameExtensions.GetOptionName(parameterInfo.Name))
        {
            Description = parameterInfo.Description,
            Arity = type.IsArray
                ? parameterInfo.IsOptional ? ArgumentArity.ZeroOrMore : ArgumentArity.OneOrMore
                : parameterInfo.IsOptional
                    ? ArgumentArity.ZeroOrOne
                    : ArgumentArity.ExactlyOne,
            DefaultValueFactory = parameterInfo.DefaultValue is { } defaultValue
                ? _ => (T)defaultValue
                : null
        };
    }

    private static Option<T> CreateOptionCore<T>(CommandParameterInfo parameter) => new(
        CommandNameExtensions.GetOptionName(parameter.Name))
    {
        Description = parameter.Description,
        Arity = typeof(T).IsArray
            ? parameter.IsOptional ? ArgumentArity.ZeroOrMore : ArgumentArity.OneOrMore
            : parameter.IsOptional
                ? ArgumentArity.ZeroOrOne
                : ArgumentArity.ExactlyOne,
        DefaultValueFactory = parameter.DefaultValue is { } defaultValue
            ? _ => (T)defaultValue
            : null
    };
}