using System.Text;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandNameExtensions
{
    public static string GetCommandName(string methodName)
    {
        const string asyncSuffix = "Async";

        var builder = new StringBuilder(methodName.Length + 4);

        if (methodName.EndsWith(asyncSuffix, StringComparison.Ordinal) && builder.Length > asyncSuffix.Length)
        {
            builder.Length -= asyncSuffix.Length;
        }

        return builder
            .AppendKebabCase(methodName)
            .ToString();
    }

    public static string GetOptionName(string parameterName)
    {
        if (parameterName.StartsWith('-'))
        {
            return parameterName;
        }

        return new StringBuilder(parameterName.Length + 6)
            .Append("--")
            .AppendKebabCase(parameterName)
            .ToString();
    }

    private static StringBuilder AppendKebabCase(this StringBuilder builder, string value)
    {
        var prevIsLowerCase = false;
        foreach (var character in value)
        {
            if (char.IsLower(character))
            {
                builder.Append(character);
                prevIsLowerCase = true;
                continue;
            }

            if (prevIsLowerCase)
            {
                builder.Append('-');
            }

            builder.Append(char.ToLowerInvariant(character));
            prevIsLowerCase = false;
        }

        return builder;
    }
}