using System.CommandLine;
using System.Globalization;
using System.Reflection;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandParameterFactory
{
    private const BindingFlags MemberBindingFlags = BindingFlags.Public | BindingFlags.Instance;

    public static IReadOnlyCollection<IParameterBinder> SetCommandParameters(Command command, MethodInfo method)
    {
        var parameterNodes = new List<ParameterNode>();
        var nullabilityContext = new NullabilityInfoContext();
        foreach (var parameter in method.GetParameters())
        {
            CommandTypeExtensions.AssertIsValidParameter(parameter);

            parameterNodes.Add(
                CreateParameterNode(new ParameterReflectionInfo(parameter, nullabilityContext)));
        }

        SetCommandParameters(command, parameterNodes);

        return parameterNodes.Select(x => x.Binder).ToList();
    }

    private static void SetCommandParameters(Command command, List<ParameterNode> parameterNodes)
    {
        var symbols = new List<(Symbol symbol, int order)>();
        Fill(parameterNodes, symbols);

        foreach (var (symbol, _) in symbols.OrderBy(x => x.order))
        {
            if (symbol is Argument arg)
            {
                command.Add(arg);
                continue;
            }

            command.Add((Option)symbol);
        }

        static void Fill(IReadOnlyCollection<ParameterNode> nodes, List<(Symbol symbol, int order)> symbols)
        {
            foreach (var node in nodes.Where(x => x.CommandSymbol != null))
            {
                symbols.Add((node.CommandSymbol!, node.Order));
            }

            foreach (var node in nodes.Where(x => x.Nested.Count > 0))
            {
                Fill(node.Nested, symbols);
            }
        }
    }

    private static ParameterNode CreateParameterNode(IParameterReflectionInfo parameter)
    {
        var parameterType = parameter.ParameterType;
        if (parameterType == typeof(ParseResult))
        {
            return ParameterNode.FromBinder(new ParseResultBinder());
        }

        if (parameterType == typeof(CancellationToken))
        {
            return ParameterNode.FromBinder(new CancellationTokenBinder());
        }

        if (CommandTypeExtensions.IsSimpleParameter(parameterType))
        {
            var paramInfo = CreateParameterInfo(parameter);
            var symbol = CreateParameterSymbol(paramInfo);

            return ParameterNode.FromSymbol(CreateSymbolBinder(symbol), symbol, paramInfo.Order);
        }

        return CreateModelParameterNode(parameter);
    }

    private static ParameterNode CreateModelParameterNode(IParameterReflectionInfo parameter)
    {
        var modelType = parameter.ParameterType;
        var nested = new List<ParameterNode>();

        var ctor = modelType.GetConstructors(MemberBindingFlags).SingleOrDefault();
        var ctorParameters = ctor?.GetParameters() ?? [];
        var ctorParameterNames = new HashSet<string>(ctorParameters.Length, StringComparer.OrdinalIgnoreCase);
        var constructorBinders = new List<IParameterBinder>(ctorParameters.Length);
        if (ctor != null)
        {
            foreach (var constructorParameter in ctorParameters)
            {
                CommandTypeExtensions.AssertIsValidParameter(constructorParameter);

                ctorParameterNames.Add(constructorParameter.Name!);

                var node = CreateParameterNode(
                    new ParameterReflectionInfo(constructorParameter, parent: parameter));
                constructorBinders.Add(node.Binder);
                nested.Add(node);
            }
        }

        var propertyBinders = new Dictionary<PropertyInfo, IParameterBinder>();
        foreach (var property in modelType.GetProperties(MemberBindingFlags))
        {
            if (!property.CanWrite || ctorParameterNames.Contains(property.Name))
            {
                continue;
            }

            CommandTypeExtensions.AssertIsValidProperty(property);

            var node = CreateParameterNode(
                new PropertyReflectionInfo(property, parent: parameter));
            propertyBinders[property] = node.Binder;
            nested.Add(node);
        }

        return ParameterNode.FromBinder(
            new ModelBinder(modelType, ctor, constructorBinders, propertyBinders),
            nested);
    }

    private static IParameterBinder CreateSymbolBinder(Symbol symbol)
    {
        IParameterBinder binder;
        if (symbol is Argument arg)
        {
            var binderType = typeof(ArgumentBinder<>).MakeGenericType(arg.ValueType);
            binder = (IParameterBinder)Activator.CreateInstance(binderType, arg)!;
        }
        else
        {
            var option = (Option)symbol;

            var binderType = typeof(OptionBinder<>).MakeGenericType(option.ValueType);
            binder = (IParameterBinder)Activator.CreateInstance(binderType, option)!;
        }

        return binder;
    }

    private static CommandParameterInfo CreateParameterInfo(IParameterReflectionInfo parameter)
    {
        var attribute = parameter.GetCustomAttribute<CommandParameterAttributeBase>(inherit: true);

        return new CommandParameterInfo(
            Name: attribute?.Name ?? parameter.Name,
            Type: parameter.ParameterType,
            Order: attribute?.Order ?? 0,
            Description: attribute?.Description,
            IsArgument: attribute?.IsArgument ?? parameter.IsRootParameter,
            IsOptional: attribute?.DefaultValue != null
            || parameter.DefaultValue != null
            || parameter.IsOptional,
            DefaultValue: ConvertDefaultValue(
                attribute?.DefaultValue ?? parameter.DefaultValue,
                parameter.ParameterType));

        static object? ConvertDefaultValue(object? value, Type type)
        {
            return value switch
            {
                null => null,
                var x when x.GetType().IsAssignableTo(type) => x,
                var x => Convert.ChangeType(x, type, CultureInfo.InvariantCulture)
            };
        }
    }

    private static Symbol CreateParameterSymbol(CommandParameterInfo parameterInfo)
    {
        var method = parameterInfo.IsArgument
            ? typeof(CommandParameterFactory).GetMethod(
                nameof(CreateArgumentCore), BindingFlags.NonPublic | BindingFlags.Static)!
            : typeof(CommandParameterFactory).GetMethod(
                nameof(CreateOptionCore), BindingFlags.NonPublic | BindingFlags.Static)!;

        return (Symbol)method.MakeGenericMethod(parameterInfo.Type).Invoke(null, [parameterInfo])!;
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

    private readonly record struct ParameterNode(
        IParameterBinder Binder,
        Symbol? CommandSymbol,
        int Order,
        IReadOnlyCollection<ParameterNode> Nested)
    {
        public static ParameterNode FromBinder(
            IParameterBinder binder,
            IReadOnlyCollection<ParameterNode>? nested = null) => new(binder, null, 0, nested ?? []);

        public static ParameterNode FromSymbol(IParameterBinder binder, Symbol commandSymbol, int order) =>
            new(binder, commandSymbol, order, []);
    }
}