using System.CommandLine;

namespace CodeMe.Basics.CommandLine.ParameterBinders;

internal record ParameterBindContext(ParseResult ParseResult, CancellationToken Cancellation);