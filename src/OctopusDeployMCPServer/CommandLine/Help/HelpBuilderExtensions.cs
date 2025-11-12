
using System.CommandLine;

namespace OctopusDeployMCPServer.CommandLine.Help;

public static class HelpBuilderExtensions
{
    public static IEnumerable<Symbol> GetParameters(this Symbol symbol)
    {
        switch (symbol)
        {
            case Option option:
                yield return option;
                yield break;
            case Command command:
                foreach (var argument in command.Arguments)
                {
                    yield return argument;
                }
                yield break;
            case Argument argument:
                yield return argument;
                yield break;
            default:
                throw new NotSupportedException();
        }
    }

    public static (string? Prefix, string Alias) SplitPrefix(this string rawAlias)
    {
        return rawAlias[0] switch
        {
            '/' => ("/", rawAlias[1..]),
            '-' when rawAlias.Length > 1 && rawAlias[1] is '-' => ("--", rawAlias[2..]),
            '-' => ("-", rawAlias[1..]),
            _ => (null, rawAlias)
        };
    }

    public static IEnumerable<T> RecurseWhileNotNull<T>(this T? source, Func<T, T?> next) where T : class
    {
        while (source is not null)
        {
            yield return source;

            source = next(source);
        }
    }
}
