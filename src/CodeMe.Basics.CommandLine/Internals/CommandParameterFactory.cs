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
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(method);

        var bindTree = new List<BindNode>();
        var nullabilityContext = new NullabilityInfoContext();
        foreach (var parameter in method.GetParameters())
        {
            CommandTypeExtensions.AssertIsValidParameter(parameter);

            bindTree.Add(
                CreateBindNode(new ParameterReflectionInfo(parameter, nullabilityContext)));
        }

        SetCommandParameters(command, bindTree);

        var rootBinders = bindTree.Select(x => x.Binder).ToList();
        return rootBinders;
    }

    private static void SetCommandParameters(Command command, List<BindNode> bindTree)
    {
        var symbols = new List<(Symbol symbol, int order)>();
        Fill(bindTree, symbols);

        foreach (var (symbol, _) in symbols.OrderBy(x => x.order))
        {
            if (symbol is Argument arg)
            {
                command.Add(arg);
                continue;
            }

            command.Add((Option)symbol);
        }

        static void Fill(IReadOnlyCollection<BindNode> bindTree, List<(Symbol symbol, int order)> symbols)
        {
            foreach (var node in bindTree.Where(x => x.CommandSymbol != null))
            {
                symbols.Add((node.CommandSymbol!, node.Order));
            }

            foreach (var node in bindTree.Where(x => x.Children.Count > 0))
            {
                Fill(node.Children, symbols);
            }
        }
    }

    private static BindNode CreateBindNode(IParameterReflectionInfo parameter)
    {
        var parameterType = parameter.ParameterType;
        if (parameterType == typeof(ParseResult))
        {
            return BindNode.FromBinder(new ParseResultBinder());
        }

        if (parameterType == typeof(CancellationToken))
        {
            return BindNode.FromBinder(new CancellationTokenBinder());
        }

        if (CommandTypeExtensions.IsSimpleParameter(parameterType))
        {
            var parameterProperties = FillParameterProperties(parameter);
            var symbol = CreateParameterSymbol(parameterProperties);

            return BindNode.FromSymbol(CreateSymbolBinder(symbol), symbol, parameterProperties.Order);
        }

        return CreateBindTree(parameter);
    }

    private static BindNode CreateBindTree(IParameterReflectionInfo parameter)
    {
        var modelType = parameter.ParameterType;
        var children = new List<BindNode>();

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

                var node = CreateBindNode(
                    new ParameterReflectionInfo(constructorParameter, parent: parameter));
                constructorBinders.Add(node.Binder);
                children.Add(node);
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

            var node = CreateBindNode(
                new PropertyReflectionInfo(property, parent: parameter));
            propertyBinders[property] = node.Binder;
            children.Add(node);
        }

        return BindNode.FromBinder(
            new ModelBinder(modelType, ctor, constructorBinders, propertyBinders),
            children);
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

    private static ParameterProperties FillParameterProperties(IParameterReflectionInfo parameter)
    {
        var attribute = parameter.GetCustomAttribute<CommandParameterAttributeBase>(inherit: true);

        return new ParameterProperties(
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

    private static Symbol CreateParameterSymbol(ParameterProperties parameter)
    {
        var method = parameter.IsArgument
            ? typeof(CommandParameterFactory).GetMethod(
                nameof(CreateArgumentCore), BindingFlags.NonPublic | BindingFlags.Static)!
            : typeof(CommandParameterFactory).GetMethod(
                nameof(CreateOptionCore), BindingFlags.NonPublic | BindingFlags.Static)!;

        return (Symbol)method.MakeGenericMethod(parameter.Type).Invoke(null, [parameter])!;
    }

    private static Argument<T> CreateArgumentCore<T>(ParameterProperties parameter)
    {
        var type = typeof(T);
        return new Argument<T>(
            CommandNameExtensions.GetOptionName(parameter.Name))
        {
            Description = parameter.Description,
            Arity = type.IsArray
                ? parameter.IsOptional ? ArgumentArity.ZeroOrMore : ArgumentArity.OneOrMore
                : parameter.IsOptional
                    ? ArgumentArity.ZeroOrOne
                    : ArgumentArity.ExactlyOne,
            DefaultValueFactory = parameter.DefaultValue is { } defaultValue
                ? _ => (T)defaultValue
                : null
        };
    }

    private static Option<T> CreateOptionCore<T>(ParameterProperties parameter) => new(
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

    private readonly record struct BindNode(
        IParameterBinder Binder,
        Symbol? CommandSymbol,
        int Order,
        IReadOnlyCollection<BindNode> Children)
    {
        public static BindNode FromBinder(
            IParameterBinder binder,
            IReadOnlyCollection<BindNode>? children = null) => new(binder, null, 0, children ?? []);

        public static BindNode FromSymbol(IParameterBinder binder, Symbol commandSymbol, int order) =>
            new(binder, commandSymbol, order, []);
    }
}