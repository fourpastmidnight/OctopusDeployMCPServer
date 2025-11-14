using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Text;

namespace OctopusDeployMCPServer.CommandLine.Help;

public partial class HelpBuilder
{
    public static class Custom
    {

    }
}

public class ExtensibleHelpBuilder : IHelpBuilder
{
    private Dictionary<Symbol, Customization>? _customizationsBySymbol;
    private Func<HelpContext, IEnumerable<Func<HelpContext, bool>>>? _getLayout;

    public ExtensibleHelpBuilder(int maxWidth = int.MaxValue, int indentWidth = 2)
    {
        if (maxWidth <= 0)
        {
            maxWidth = int.MaxValue;
        }

        MaxWidth = maxWidth;

        if (indentWidth <= 0)
        {
            indentWidth = 2;
        }

        Indent = "".PadLeft(indentWidth);
    }

    public int MaxWidth { get; }

    private string Indent { get; }

    internal Action<HelpContext>? OnCustomize { get; set; }


    public void Write(HelpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Command.Hidden) return;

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

    public virtual IEnumerable<Func<HelpContext, bool>> GetLayout(HelpContext context)
    {
        if (_getLayout is null)
        {
            _getLayout = _ => [SynopsisSection()];
        }

        return _getLayout(context);
    }

    //public virtual string GetUsage(Command command)
    //{
    //    // If command has sub-commands:
    //    //   Usage: myapp [root options] <command> [<args>...]
    //    // Otherwise:
    //    //  myapp [[options]] [<args>] [[--] <additional arguments>...]]
    //    // If response files are supported, add on to the end of the usage line:
    //    //  my app [options] [@myapp.rsp] <command> [options] [<args>...] [@command.rsp]
    //    //
    //    // Follow this up with a usage description section describing the usage of response files.
    //}

    public virtual Func<HelpContext, bool> SynopsisSection() => context =>
    {
        bool wroteSection = false;

        if (!string.IsNullOrWhiteSpace(context.Command.Description))
        {
            context.Output.WriteLine(LocalizationResources.HelpDescriptionTitle());
            int outputWidth = MaxWidth - Indent.Length;
            foreach (var part in WrapText(context.Command.Description, outputWidth))
            {
                context.Output.Write(Indent);
                context.Output.WriteLine(part);
            }

            wroteSection = true;
        }

        return wroteSection;
    };

    //private string GetUsage_ORIGINAL(Command command)
    //{
    //    return string.Join(" ", GetUsageParts().Where(static x => !string.IsNullOrWhiteSpace(x)));

    //    IEnumerable<string> GetUsageParts()
    //    {
    //        bool displayOptionTitle = false;

    //        IEnumerable<Command> parentCommands =
    //            command
    //                .RecurseWhileNotNull(c => c.Parents.OfType<Command>().FirstOrDefault())
    //                .Reverse();

    //        foreach (var parentCommand in parentCommands)
    //        {
    //            if (!displayOptionTitle)
    //            {
    //                displayOptionTitle = parentCommand.Options.Any(x => x.Recursive && !x.Hidden);
    //            }

    //            yield return parentCommand.Name;

    //            if (parentCommand.Arguments.Any())
    //            {
    //                yield return FormatArgumentUsage(parentCommand.Arguments);
    //            }
    //        }

    //        var hasCommandWithHelp = command.Subcommands.Any(x => !x.Hidden);

    //        if (hasCommandWithHelp)
    //        {
    //            yield return LocalizationResources.HelpUsageCommand();
    //            // [command]
    //        }

    //        displayOptionTitle = displayOptionTitle || (command.Options.Any(x => !x.Hidden));

    //        if (displayOptionTitle)
    //        {
    //            yield return LocalizationResources.HelpUsageOptions();
    //            // [options]
    //        }

    //        if (!command.TreatUnmatchedTokensAsErrors)
    //        {
    //            yield return LocalizationResources.HelpUsageAdditionalArguments();
    //            // [[--] <additional arguments>...]]
    //        }
    //    }
    //}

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
}

public sealed class Customization(
    Func<HelpContext, string?>? getFirstColumn,
    Func<HelpContext, string?>? getSecondColumn,
    Func<HelpContext, string?>? getDefaultValue)
{
    public Func<HelpContext, string?>? GetFirstColumn { get; } = getFirstColumn;
    public Func<HelpContext, string?>? GetSecondColumn { get; } = getSecondColumn;
    public Func<HelpContext, string?>? GetDefaultValue { get; } = getDefaultValue;
}