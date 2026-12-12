using System.CommandLine;
using System.Reflection;
using System.Runtime.ExceptionServices;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandActionFactory
{
    public static void SetAction(Command command, MethodInfo method, IReadOnlyCollection<IParameterBinder> binders)
    {
        switch (method.ReturnType)
        {
            case var x when x == typeof(int):
                command.SetAction(
                    parseResult => InvokeInt32(method, parseResult.BindArgs(binders)));
                break;
            case var x when x == typeof(Task<int>):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeTaskInt32(method, parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(Task):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeTask(method, parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(ValueTask<int>):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeValueTaskInt32(method, parseResult.BindArgs(binders, cancellation)));
                break;
            case var x when x == typeof(ValueTask):
                command.SetAction(
                    (parseResult, cancellation) =>
                        InvokeValueTask(method, parseResult.BindArgs(binders, cancellation)));
                break;
            default:
                command.SetAction(
                    parseResult => Invoke(method, parseResult.BindArgs(binders)));
                break;
        }
    }

    private static void Invoke(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            method.Invoke(instance, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task InvokeTask(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            await (Task)method.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task InvokeValueTask(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            await (ValueTask)method.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static int InvokeInt32(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            return (int)method.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task<int> InvokeTaskInt32(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            return await (Task<int>)method.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static async Task<int> InvokeValueTaskInt32(MethodInfo method, object?[] args)
    {
        try
        {
            var instance = CreateInstance(method);
            return await (ValueTask<int>)method.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }
    }

    private static object? CreateInstance(MethodInfo method) =>
        method.IsStatic ? null : Activator.CreateInstance(method.ReflectedType!);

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