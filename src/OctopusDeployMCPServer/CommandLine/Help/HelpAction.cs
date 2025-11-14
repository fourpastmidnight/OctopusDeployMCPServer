using System.CommandLine;
using System.CommandLine.Invocation;
using System.Diagnostics.CodeAnalysis;

namespace OctopusDeployMCPServer.CommandLine.Help;

public sealed class HelpAction<T> : SynchronousCommandLineAction where T : IHelpBuilder, new()
{
    /// <summary>
    /// The maximum width in characters after which help output is wrapped.
    /// </summary>
    /// <remarks>It defaults to <see cref="Console.WindowWidth"/>.</remarks>
#pragma warning disable S2325
    public int MaxWidth
#pragma warning restore S2325
    {
        get
        {
            if (field < 0)
            {
                try
                {
                    field = Console.IsOutputRedirected ? int.MaxValue : Console.WindowWidth;
                }
                catch (Exception)
                {
                    field = int.MaxValue;
                }
            }

            return field;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            field = value;
        }
    } = -1;

    /// <summary>
    /// Specifies an <see cref="Builder"/> to be used to format help output when help is requested.
    /// </summary>
    [field: AllowNull, MaybeNull]
    public T Builder
    {
        get => field ??= new T() { MaxWidth = MaxWidth };
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <inheritdoc />
    public override int Invoke(ParseResult parseResult)
    {
        var output = parseResult.InvocationConfiguration.Output;

        var helpContext = new HelpContext<T>(Builder,
            parseResult.CommandResult.Command,
            output);

        Builder.Write(helpContext);

        return 0;
    }

    public override bool ClearsParseErrors => true;
}
