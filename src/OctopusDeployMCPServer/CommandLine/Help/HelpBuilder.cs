using System.Text;

using System.CommandLine;

namespace OctopusDeployMCPServer.CommandLine.Help;

/// <summary>
/// Formats output to be shown to users to describe how to use a command line tool.
/// </summary>
// ReSharper disable once ClassNeverInstantiated.Global
public partial class HelpBuilder : IHelpBuilder
{
    private const string Indent = "  ";

    private Dictionary<Symbol, Customization>? _customizationsBySymbol;
    private Func<HelpContext<HelpBuilder>, IEnumerable<Func<HelpContext<HelpBuilder>, bool>>>? _getLayout;

    /// <param name="maxWidth">The maximum width in characters after which help output is wrapped.</param>
    public HelpBuilder(int maxWidth = int.MaxValue)
    {
        if (maxWidth <= 0)
        {
            maxWidth = int.MaxValue;
        }
        MaxWidth = maxWidth;
    }

    /// <summary>
    /// The maximum width for which to format help output.
    /// </summary>
    public int MaxWidth { get; }

    internal Action<HelpContext<HelpBuilder>>? OnCustomize { get; set; }

    /// <summary>
    /// Customizes the help sections that will be displayed.
    /// </summary>
    /// <param name="getLayout">
    /// A delegate that returns the sections in the order in which they should be written.<br/>
    /// The section delegate should return false if the section is empty, true otherwise.
    /// </param>
    public void CustomizeLayout(Func<HelpContext<HelpBuilder>, IEnumerable<Func<HelpContext<HelpBuilder>, bool>>> getLayout)
    {
        _getLayout = getLayout ?? throw new ArgumentNullException(nameof(getLayout));
    }

    /// <summary>
    /// Specifies custom help details for a specific symbol.
    /// </summary>
    /// <param name="symbol">The symbol to specify custom help details for.</param>
    /// <param name="firstColumnText">A delegate to display the first help column (typically name and usage information).</param>
    /// <param name="secondColumnText">A delegate to display second help column (typically the description).</param>
    /// <param name="defaultValue">A delegate to display the default value for the symbol.</param>
    public void CustomizeSymbol(Symbol symbol,
        Func<HelpContext<HelpBuilder>, string?>? firstColumnText = null,
        Func<HelpContext<HelpBuilder>, string?>? secondColumnText = null,
        Func<HelpContext<HelpBuilder>, string?>? defaultValue = null)
    {
        if (symbol is null)
        {
            throw new ArgumentNullException(nameof(symbol));
        }

        _customizationsBySymbol ??= new();

        _customizationsBySymbol[symbol] = new Customization(firstColumnText, secondColumnText, defaultValue);
    }

    /// <summary>
    /// Specifies custom help details for a specific symbol.
    /// </summary>
    /// <param name="symbol">The symbol to customize the help details for.</param>
    /// <param name="firstColumnText">A delegate to display the first help column (typically name and usage information).</param>
    /// <param name="secondColumnText">A delegate to display second help column (typically the description).</param>
    /// <param name="defaultValue">The displayed default value for the symbol.</param>
    public void CustomizeSymbol(
        Symbol symbol,
        string? firstColumnText = null,
        string? secondColumnText = null,
        string? defaultValue = null)
    {
        CustomizeSymbol(symbol, _ => firstColumnText, _ => secondColumnText, _ => defaultValue);
    }


    /// <summary>
    /// Writes help output for the specified command.
    /// </summary>
    protected virtual void Write(HelpContext<HelpBuilder> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Command.Hidden)
        {
            return;
        }

        OnCustomize?.Invoke(context);

#pragma warning disable S3267
        foreach (var writeSection in GetLayout(context))
#pragma warning restore S3267
        {
            if (writeSection(context))
            {
                context.Output.WriteLine();
            }
        }
    }

    void IHelpBuilder.Write<T>(HelpContext<HelpBuilder> context) => Write(context);

    /// <summary>
    /// Writes help output for the specified command.
    /// </summary>
    public void Write(Command command, TextWriter writer)
    {
        Write(new HelpContext<HelpBuilder>(this, command, writer));
    }

    private string GetUsage(Command command)
    {
        return string.Join(" ", GetUsageParts().Where(static x => !string.IsNullOrWhiteSpace(x)));

        IEnumerable<string> GetUsageParts()
        {
            bool displayOptionTitle = false;

            IEnumerable<Command> parentCommands =
                command
                    .RecurseWhileNotNull(c => c.Parents.OfType<Command>().FirstOrDefault())
                    .Reverse();

            foreach (var parentCommand in parentCommands)
            {
                if (!displayOptionTitle)
                {
                    displayOptionTitle = parentCommand.Options.Any(x => x.Recursive && !x.Hidden);
                }

                yield return parentCommand.Name;

                if (parentCommand.Arguments.Any())
                {
                    yield return FormatArgumentUsage(parentCommand.Arguments);
                }
            }

            var hasCommandWithHelp = command.Subcommands.Any(x => !x.Hidden);

            if (hasCommandWithHelp)
            {
                yield return LocalizationResources.HelpUsageCommand();
            }

            displayOptionTitle = displayOptionTitle || (command.Options.Any(x => !x.Hidden));

            if (displayOptionTitle)
            {
                yield return LocalizationResources.HelpUsageOptions();
            }

            if (!command.TreatUnmatchedTokensAsErrors)
            {
                yield return LocalizationResources.HelpUsageAdditionalArguments();
            }
        }
    }

    private IEnumerable<TwoColumnHelpRow> GetCommandArgumentRows(Command command, HelpContext<HelpBuilder> context) =>
        command
            .RecurseWhileNotNull(c => c.Parents.OfType<Command>().FirstOrDefault())
            .Reverse()
            .SelectMany(cmd => cmd.Arguments.Where(a => !a.Hidden))
            .Select(a => GetTwoColumnRow(a, context))
            .Distinct();

    private bool WriteSubcommands(HelpContext<HelpBuilder> context)
    {
        var subcommands = context.Command.Subcommands.Where(x => !x.Hidden).Select(x => GetTwoColumnRow(x, context)).ToArray();
        if (subcommands.Length > 0)
        {
            WriteHeading(LocalizationResources.HelpCommandsTitle(), null, context.Output);
            WriteColumns(subcommands, context);
            return true;
        }
        return false;
    }

    private bool WriteAdditionalArguments(HelpContext<HelpBuilder> context)
    {
        if (!context.Command.TreatUnmatchedTokensAsErrors)
        {
            WriteHeading(LocalizationResources.HelpAdditionalArgumentsTitle(),
                         LocalizationResources.HelpAdditionalArgumentsDescription(), context.Output);
            return true;
        }
        return false;
    }

    private void WriteHeading(string? heading, string? description, TextWriter writer)
    {
        if (!string.IsNullOrWhiteSpace(heading))
        {
            writer.WriteLine(heading);
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            int maxWidth = MaxWidth - Indent.Length;
            foreach (var part in WrapText(description, maxWidth))
            {
                writer.Write(Indent);
                writer.WriteLine(part);
            }
        }
    }

    /// <summary>
    /// Writes the specified help rows, aligning output in columns.
    /// </summary>
    /// <param name="items">The help items to write out in columns.</param>
    /// <param name="context">The help context.</param>
    public void WriteColumns(IReadOnlyList<TwoColumnHelpRow> items, HelpContext<HelpBuilder> context)
    {
        if (items.Count == 0)
        {
            return;
        }

        int windowWidth = MaxWidth;

        int firstColumnWidth = items.Select(x => x.FirstColumnText.Length).Max();
        int secondColumnWidth = items.Select(x => x.SecondColumnText.Length).Max();

        if (firstColumnWidth + secondColumnWidth + Indent.Length + Indent.Length > windowWidth)
        {
            int firstColumnMaxWidth = windowWidth / 2 - Indent.Length;
            if (firstColumnWidth > firstColumnMaxWidth)
            {
                firstColumnWidth = items.SelectMany(x => WrapText(x.FirstColumnText, firstColumnMaxWidth).Select(static x => x.Length)).Max();
            }
            secondColumnWidth = windowWidth - firstColumnWidth - Indent.Length - Indent.Length;
        }

        // ReSharper disable once ForCanBeConvertedToForeach
        for (var i = 0; i < items.Count; i++)
        {
            var helpItem = items[i];
            IEnumerable<string> firstColumnParts = WrapText(helpItem.FirstColumnText, firstColumnWidth);
            IEnumerable<string> secondColumnParts = WrapText(helpItem.SecondColumnText, secondColumnWidth);

            foreach (var (first, second) in ZipWithEmpty(firstColumnParts, secondColumnParts))
            {
                context.Output.Write($"{Indent}{first}");
                if (!string.IsNullOrWhiteSpace(second))
                {
                    int padSize = firstColumnWidth - first.Length;
                    string padding = "";
                    if (padSize > 0)
                    {
                        padding = new string(' ', padSize);
                    }

                    context.Output.Write($"{padding}{Indent}{second}");
                }

                context.Output.WriteLine();
            }
        }

        static IEnumerable<(string, string)> ZipWithEmpty(IEnumerable<string> first, IEnumerable<string> second)
        {
            using var enum1 = first.GetEnumerator();
            using var enum2 = second.GetEnumerator();
            bool hasFirst, hasSecond;
#pragma warning disable S1121
#pragma warning disable S2178
            while ((hasFirst = enum1.MoveNext()) | (hasSecond = enum2.MoveNext()))
#pragma warning restore S2178
#pragma warning restore S1121
            {
                yield return (hasFirst ? enum1.Current : "", hasSecond ? enum2.Current : "");
            }
        }
    }

    private string FormatArgumentUsage(IList<Argument> arguments)
    {
        var sb = new StringBuilder(arguments.Count * 100);

        var end = default(List<char>);

        // ReSharper disable once ForCanBeConvertedToForeach
        for (var i = 0; i < arguments.Count; i++)
        {
            var argument = arguments[i];
            if (argument.Hidden)
            {
                continue;
            }

            var arityIndicator =
                argument.Arity.MaximumNumberOfValues > 1
                    ? "..."
                    : "";

            var isOptional = IsOptional(argument);

            if (isOptional)
            {
                sb.Append($"[<{argument.Name}>{arityIndicator}");
#pragma warning disable S1121
                (end ??= []).Add(']');
#pragma warning restore S1121
            }
            else
            {
                sb.Append($"<{argument.Name}>{arityIndicator}");
            }

            sb.Append(' ');
        }

        if (sb.Length > 0)
        {
            sb.Length--;

            if (end is not null)
            {
                while (end.Count > 0)
                {
                    sb.Append(end[^1]);
                    end.RemoveAt(end.Count - 1);
                }
            }
        }

        return sb.ToString();

        bool IsOptional(Argument argument) =>
            argument.Arity.MinimumNumberOfValues == 0;
    }

    private IEnumerable<Func<HelpContext<HelpBuilder>, bool>> GetLayout(HelpContext<HelpBuilder> context)
    {
        if (_getLayout is null)
        {
            _getLayout = _ => Default.GetLayout();
        }
        return _getLayout(context);
    }

    private static IEnumerable<string> WrapText(string text, int maxWidth)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            yield break;
        }

        //First handle existing new lines
        var parts = text.Split(["\r\n", "\n"], StringSplitOptions.None);

        foreach (string part in parts)
        {
            if (part.Length <= maxWidth)
            {
                yield return part;
            }
            else
            {
                //Long item, wrap it based on the width
                for (int i = 0; i < part.Length;)
                {
                    if (part.Length - i < maxWidth)
                    {
                        yield return part.Substring(i);
                        break;
                    }
                    else
                    {
                        int length = -1;
                        for (int j = 0; j + i < part.Length && j < maxWidth; j++)
                        {
                            if (char.IsWhiteSpace(part[i + j]))
                            {
                                length = j + 1;
                            }
                        }
                        if (length == -1)
                        {
                            length = maxWidth;
                        }
                        yield return part.Substring(i, length);

#pragma warning disable S127
                        i += length;
#pragma warning restore S127
                    }
                }
            }
        }
    }

    /// <summary>
    /// Gets a help item for the specified symbol.
    /// </summary>
    /// <param name="symbol">The symbol to get a help item for.</param>
    /// <param name="context">The help context.</param>
    public TwoColumnHelpRow GetTwoColumnRow(
        Symbol symbol,
        HelpContext<HelpBuilder> context)
    {
        if (symbol is null)
        {
            throw new ArgumentNullException(nameof(symbol));
        }

        Customization? customization = null;

        if (_customizationsBySymbol is not null)
        {
            _customizationsBySymbol.TryGetValue(symbol, out customization);
        }

        if (symbol is Option or Command)
        {
            return GetOptionOrCommandRow();
        }
        else if (symbol is Argument argument)
        {
            return GetCommandArgumentRow(argument);
        }
        else
        {
            throw new NotSupportedException($"Symbol type {symbol.GetType()} is not supported.");
        }

        TwoColumnHelpRow GetOptionOrCommandRow()
        {
            var firstColumnText = customization?.GetFirstColumn?.Invoke(context)
                ?? (symbol is Option option
                        ? Default.GetOptionUsageLabel(option)
                        : Default.GetCommandUsageLabel((Command)symbol));

            var customizedSymbolDescription = customization?.GetSecondColumn?.Invoke(context);

            var symbolDescription = customizedSymbolDescription ?? symbol.Description ?? string.Empty;

            //in case symbol description is customized, do not output default value
            //default value output is not customizable for identifier symbols
            var defaultValueDescription = customizedSymbolDescription is null
                ? GetOptionOrCommandDefaultValue()
                : string.Empty;

            var secondColumnText = $"{symbolDescription} {defaultValueDescription}".Trim();

            return new TwoColumnHelpRow(firstColumnText, secondColumnText);
        }

        TwoColumnHelpRow GetCommandArgumentRow(Argument argument)
        {
            var firstColumnText =
                customization?.GetFirstColumn?.Invoke(context) ?? Default.GetArgumentUsageLabel(argument);

            var argumentDescription =
                customization?.GetSecondColumn?.Invoke(context) ?? Default.GetArgumentDescription(argument);

            var defaultValueDescription =
                Default.ShouldShowDefaultValue(argument) &&
                !string.IsNullOrEmpty(GetArgumentDefaultValue(context.Command, argument, true, context))
                    ? $"[{GetArgumentDefaultValue(context.Command, argument, true, context)}]"
                    : "";

            var secondColumnText = $"{argumentDescription} {defaultValueDescription}".Trim();

            return new TwoColumnHelpRow(firstColumnText, secondColumnText);
        }

        string GetOptionOrCommandDefaultValue()
        {
            var arguments = symbol.GetParameters();
            var defaultArguments = arguments.Where(x => !x.Hidden && Default.ShouldShowDefaultValue(x)).ToArray();

            if (defaultArguments.Length == 0)
            {
                return "";
            }

            var isSingleArgument = defaultArguments.Length == 1;
            var argumentDefaultValues = string.Join(
                ", ",
                defaultArguments
                    .Select(argument => GetArgumentDefaultValue(symbol, argument, isSingleArgument, context)));

            return string.IsNullOrEmpty(argumentDefaultValues)
                       ? ""
                       : $"[{argumentDefaultValues}]";
        }
    }

    private string GetArgumentDefaultValue(
        Symbol parent,
        Symbol parameter,
        bool displayArgumentName,
        HelpContext<HelpBuilder> context)
    {
        string? displayedDefaultValue = null;

        if (_customizationsBySymbol is not null)
        {
            if (_customizationsBySymbol.TryGetValue(parent, out var customization) &&
                customization.GetDefaultValue?.Invoke(context) is { } parentDefaultValue)
            {
                displayedDefaultValue = parentDefaultValue;
            }
            else if (_customizationsBySymbol.TryGetValue(parameter, out customization) &&
                     customization.GetDefaultValue?.Invoke(context) is { } ownDefaultValue)
            {
                displayedDefaultValue = ownDefaultValue;
            }
        }

        displayedDefaultValue ??= Default.GetArgumentDefaultValue(parameter);

        if (string.IsNullOrWhiteSpace(displayedDefaultValue))
        {
            return "";
        }

        string label = displayArgumentName
                           ? LocalizationResources.HelpArgumentDefaultValueLabel()
                           : parameter.Name;
        return $"{label}: {displayedDefaultValue}";
    }

    private sealed class Customization(
        Func<HelpContext<HelpBuilder>, string?>? getFirstColumn,
        Func<HelpContext<HelpBuilder>, string?>? getSecondColumn,
        Func<HelpContext<HelpBuilder>, string?>? getDefaultValue)
    {
        public Func<HelpContext<HelpBuilder>, string?>? GetFirstColumn { get; } = getFirstColumn;
        public Func<HelpContext<HelpBuilder>, string?>? GetSecondColumn { get; } = getSecondColumn;
        public Func<HelpContext<HelpBuilder>, string?>? GetDefaultValue { get; } = getDefaultValue;
    }
}
