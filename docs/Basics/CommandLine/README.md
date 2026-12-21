# CodeMe.Basics.CommandLine

`CodeMe.Basics.CommandLine` provides a typed API for declaring command-line applications on top of `System.CommandLine`.
## How it works

A `CommandBuilder` registers commands and builds a `System.CommandLine.RootCommand`. Commands can be declared as existing methods or lambdas.

## Method-based commands

Declare commands as methods and pass their containing type to `CommandBuilder.Map` or `CommandBuilder.MapRoot`.

```csharp
using CodeMe.Basics.CommandLine;

var root = new CommandBuilder("Manage application users")
    .MapRoot(typeof(MyCommands), nameof(MyCommands.Start))
    .Map(typeof(MyCommands), nameof(MyCommands.List), commandName: "list")
    .Build();

await root.Parse(args).InvokeAsync();

public static class MyCommands
{
    [Command("Start the application")]
    public static async Task StartAsync(
        [CommandOption("Host name", DefaultValue = "localhost")] string host,
        [CommandOption("Port number", DefaultValue = 8080)] int port,
        CancellationToken cancellation)
    {
        await RunAsync(host, port, cancellation);
    }

    public static void List([CommandArgument("Search text")] string? query)
    {
        // list users
    }
}
```

The command name is derived from the method name unless `[Command]` or `Map` supplies an explicit name.

```csharp
[Command("serve", "Start the web server")]
public static void Serve([CommandOption("Port to listen on")] int port)
{
}
```

`[Command]` supports command aliases and strict unmatched-token handling:

```csharp
[Command("copy", "Copy a file", Aliases = ["cp"], StrictMode = true)]
public static void Copy(
    [CommandArgument("Source file")] string source,
    [CommandArgument("Destination file")] string destination)
{
}
```

## Delegate-based commands

Use `Map` for named commands or `MapRoot` for a command configured as the root command.

```csharp
using CodeMe.Basics.CommandLine;

var root = new CommandBuilder("User tools")
    .MapRoot(([CommandOption("Output format")] string format) =>
        Console.WriteLine($"format={format}"))
    .Map("greet", ([CommandArgument("Name")] string name) =>
        Console.WriteLine($"Hello, {name}!"))
    .Build();

root.Parse(args).Invoke();
```

Delegate parameters can use the same `[CommandArgument]` and `[CommandOption]` attributes as method parameters.

The following return types are supported:

- `void` and `Action` delegates;
- `int` and `Func<..., int>` delegates;
- `Task` and `Func<..., Task>` delegates;
- `Task<int>` and `Func<..., Task<int>>` delegates;
- `ValueTask` and `Func<..., ValueTask>` delegates;
- `ValueTask<int>` and `Func<..., ValueTask<int>>` delegates.

Integer and task-returning integer callbacks can provide the process exit code:

```csharp
var root = new CommandBuilder()
    .MapRoot((int exitCode) => exitCode)
    .Build();

var result = await root.Parse(["42"]).InvokeAsync();
Console.WriteLine(result); // 42
```

`Task` and `ValueTask` callbacks can also accept `CancellationToken`.

## Arguments and options

Use `[CommandArgument]` for positional values and `[CommandOption]` for named values.

```csharp
[Command("publish")]
public static void Publish(
    [CommandArgument("Package name")] string package,
    [CommandOption("Target framework")] string? framework,
    [CommandOption("Include symbols")] bool includeSymbols)
{
}
```

By default:

- simple root parameters are positional arguments;
- root parameters marked with `[CommandArgument]` are positional arguments;
- root parameters marked with `[CommandOption]` are named options;
- nullable parameters, parameters with default values, and parameters whose metadata has `DefaultValue` are optional;
- array parameters accept one or more values for required arguments or zero or more values for optional arguments;
- names are converted to kebab-case and options receive a `--` prefix.

Parameter metadata can control the name, description, order, and default value:

```csharp
public static void Deploy(
    [CommandArgument("Environment", Order = 1)] string environment,
    [CommandOption("Timeout", DefaultValue = 30)] int timeoutSeconds)
{
}
```

## Model binding

Parameters that are not simple command-line values are treated as models. Public constructor parameters and writable public properties are recursively mapped to arguments and options.

```csharp
public record PublishOptions(
    [CommandArgument("Package name")] string Package,
    [CommandOption("Dry run")] bool? DryRun);

[Command("publish")]
public static void Publish(PublishOptions options)
{
}
```

Composite models can combine nested models and simple values:

```csharp
public record DeployOptions(
    [CommandArgument("Environment")] string Environment,
    ConnectionOptions Connection,
    [CommandOption("Timeout", DefaultValue = 30)] int TimeoutSeconds);

public class ConnectionOptions
{
    [CommandOption("Host", DefaultValue = "localhost")]
    public string Host { get; set; } = "localhost";

    [CommandOption("Port", DefaultValue = 5432)]
    public int Port { get; set; } = 5432;
}
```

Model types need a usable public constructor. Properties that are represented by constructor parameters are not bound a second time.

## Built-in binders

The parameter binder recognizes two framework types specially:

- `System.CommandLine.ParseResult` receives the current parse result.
- `System.Threading.CancellationToken` receives the invocation cancellation token.

```csharp
using System.CommandLine;

[Command("inspect")]
public static void Inspect(ParseResult parseResult, CancellationToken cancellationToken)
{
    // inspect remaining parse data or cancel work through the token
}
```

## Supported parameter types

Simple parameters include primitives, enums, strings, decimal values, `Guid`, `DateTime`, `DateTimeOffset`, `TimeSpan`, `DateOnly`, `TimeOnly`, `Uri`, `FileInfo`, `DirectoryInfo`, nullable versions, and arrays of these types.

Other public class or record types are treated as models and their constructor parameters and writable properties are mapped recursively.
