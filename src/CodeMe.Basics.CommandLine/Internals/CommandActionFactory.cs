using System.CommandLine;
using System.Reflection;
using System.Runtime.ExceptionServices;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandActionFactory
{
    public static void SetAction(
        Command command,
        MethodInfo method,
        Delegate? customInvoke,
        IReadOnlyCollection<IParameterBinder> binders)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(binders);
        if (binders.Count != method.GetParameters().Length)
        {
            throw new ArgumentException(
                "Binders count does not match to the target method parameter count", nameof(binders));
        }

        switch (method.ReturnType)
        {
            case var x when x == typeof(int):
                command.SetAction(
                    parseResult =>
                        InvokeInt32(method.CreateInvoker(customInvoke), parseResult.BindArgs(binders)));
                break;
            case var x when x == typeof(Task<int>):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeTaskInt32(
                            method.CreateInvoker(customInvoke), parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(Task):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeTask(method.CreateInvoker(customInvoke), parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(ValueTask<int>):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeValueTaskInt32(
                            method.CreateInvoker(customInvoke), parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(ValueTask):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeValueTask(
                            method.CreateInvoker(customInvoke), parseResult.BindArgs(binders, cancellation)));
                break;
            default:
                command.SetAction(
                    parseResult =>
                        Invoke(method.CreateInvoker(customInvoke), parseResult.BindArgs(binders)));
                break;
        }
    }

    private static void Invoke(Delegate callback, object?[] args)
    {
        try
        {
            callback.DynamicInvoke(args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task InvokeTask(Delegate callback, object?[] args)
    {
        try
        {
            await (Task)callback.DynamicInvoke(args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task InvokeValueTask(Delegate callback, object?[] args)
    {
        try
        {
            await (ValueTask)callback.DynamicInvoke(args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static int InvokeInt32(Delegate callback, object?[] args)
    {
        try
        {
            return (int)callback.DynamicInvoke(args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task<int> InvokeTaskInt32(Delegate callback, object?[] args)
    {
        try
        {
            return await (Task<int>)callback.DynamicInvoke(args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task<int> InvokeValueTaskInt32(Delegate callback, object?[] args)
    {
        try
        {
            return await (ValueTask<int>)callback.DynamicInvoke(args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static Delegate CreateInvoker(this MethodInfo method, Delegate? customInvoke)
    {
        if (customInvoke != null)
        {
            return customInvoke;
        }

        return (Func<object[], object?>)InvokeCore;

        object? InvokeCore(object[] args)
        {
            if (method.IsStatic)
            {
                return method.Invoke(null, args);
            }

            return method.Invoke(Activator.CreateInstance(method.ReflectedType!), args);
        }
    }

    private static object?[] BindArgs(
        this ParseResult parseResult,
        IReadOnlyCollection<IParameterBinder> binders,
        CancellationToken cancellation = default)
    {
        var context = new ParameterBindContext(parseResult, cancellation);

        var args = new object?[binders.Count];
        var i = 0;
        foreach (var binder in binders)
        {
            args[i++] = binder.Bind(context);
        }

        return args;
    }
}