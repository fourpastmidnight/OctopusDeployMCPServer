using System;
using System.CommandLine;
using System.CommandLine.Help;
using System.Runtime.Intrinsics.Arm;

namespace OctopusDeployMCPServer.CommandLine.Help;

public interface IHelpBuilder
{
    void Write(HelpContext context);

    int MaxWidth { get; init; }


    //IEnumerable<Func<HelpContext, bool>> GetLayout();

    // WriteHeader()

    // protected virtual void WriteSectionHeader(?)
    // protected virtual void WriteSection(Func<HelpContext, bool> section)
}

// A help builder knows how to do the following:
//
// * print a header
// * print an indented paragraph maxWidth characters wide
// * print a two-column output whose maximum width of columns do not exceed maxWidth for options and their arguments
//    - when printing he first column, it should be possible for the first column to span more than one line.
// * print a list of allowable option/argument values
// * print a usage section
// * print an examples section
// *

/*
mytool - A sample command-line utility

Usage:
  mytool [OPTIONS] COMMAND [ARGS...]

Description:
  mytool is a demonstration CLI application that performs various tasks.
  It supports multiple commands, each with its own options.

Commands:
  init        Initialize a new project in the current directory.
  build       Compile the project and generate output files.
  deploy      Upload the project to the target environment.
  help        Show help for a specific command.

Options:
  -h, --help          Show this help message and exit.
  -v, --version       Show version information and exit.
  -q, --quiet         Suppress non-error output.
  -c, --config FILE   Specify a configuration file (default: ./config.yml).

Examples:
  mytool init --config custom.yml
  mytool build -q
  mytool deploy production
  mytool help build

Notes:
  - Commands and options are case-sensitive.
  - Use `mytool help <command>` for detailed help on a specific command.
*/

public class FlexibleHelpBuilder : IHelpBuilder
{
    List<Func<HelpContext, string, string?, int?, int?, bool>> _SectionWriters = [];

    public int MaxWidth { get; init; }

    public int Indent { get; init; } = 2;

    public void Write(HelpContext context)
    {

    }

    public List<SectionWriter> Sections { get; } = [];


    protected virtual void WriteSection(HelpContextEx context, Func<HelpContextEx, bool> sectionBodyWriter)
    {

    }

    internal static IEnumerable<string> WrapText(HelpContextEx context, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) yield break;

        var maxWidth = context.MaxWidth - context.Indentation;

        var parts = text.Split(["\r\n", "\n"], StringSplitOptions.None);
        foreach (var part in parts)
        {
            if (part.Length <= maxWidth) yield return part;

            var i = 0;
            while (i < part.Length)
            {
                if (part.Length - i < maxWidth)
                {
                    yield return part[i..];
                    break;
                }

                var length = -1;
                for (var j = 0; j + i < part.Length && j < maxWidth; j++)
                {
                    if (char.IsWhiteSpace(part[i + j])) length = j + 1;
                }

                if (length == -1) length = maxWidth;

                yield return part.Substring(i, length);

                i += length;
            }
        }
    }

    public static class Default
    {
        public static SectionHeaderWriter WriteSectionHeader =
            static (HelpContextEx context, string title, string description = "") =>
            {
                if (!string.IsNullOrWhiteSpace(title)) context.Output.WriteLine(title);
                if (!string.IsNullOrWhiteSpace(description))
                {
                    foreach (var part in WrapText(context, description))
                    {
                        context.Output.WriteLine($"{"".PadLeft(context.Indentation)}{part}");
                    }
                }
            };

        /*
          '{optionalOpeningIndicator}<{argument.Name}{arityIndicator}>{optionalClosingIndicator> ' => [<arg>...], for example


           writing help usage:

           1. Write header:   'usage: '
           2. If this is not the root command, get the command's parent commands, up to the root command and reverse the results, e.g. [rootCommand, subCommand1, subCommand2]

           3. If version option exists, write version option usage string, e.g.:  '-v | --version'
           4. If help option exists, write help option usage string, e.g.:        '-h | --help [<command>]' (if there is sub-command help available)
           5. For all other options, construct a list of help option usage strings:
               a. for a required option with no arguments (a flag option)         '-a | --optionA'
               b. for an optional option with no arguments (a flag option)        '[ -a | --optionA'
               c. for a required option with one required argument                '-a | --optionA=<argName>'
               d. for an optional option with one required argument               '[ -a | --optionA=<argName> ]'
               e. for a required option with 1+ required arguments                '-a | --optionA=<argName>,...'
               f. for an optional option with 1+ required arguments               '[ -a | --optionA=<argName>,... ]'
           6. If the command for which help is being displayed possesses subcommands:
               a. If the command for which help is being displayed does not have an associated action, return '<command>'
               b. otherwise, return:                                                                          '[<command>]'
           7. If the command for which help is being displayed possesses 1 or more arguments:
               a. with an arity of OneOrMore:                                                                 '[<argName>,...]'
               b. with an arity of ExactlyOne                                                                 '[<argName>']
               c. with an arity with MinimumNumberOfValues > 1
                   i.  and MaximumNumberOfValues > 1 && MaximumNumberOfValues < 100000                        '[<argName1>..<argNameX>,...<argNameY>]'
                   ii. and MaximumNumberOfValues == 100000                                                    '[<argName1>..<argNameX>,...]'
               d. with an arity with MinimumNumberOfValues == 0
                   i.  and MaximumNumberOfValues > 1 && MaximumNumberOfValues < 100000                        '[<argName>,...<argNameY>]'
           8. Compose usage string:
               a. Join strings from #'s 1, 2[0], 3 together and write a usage line, e.g.:  'Usage: <rootCommand> -v | --version'
               b. Join strings from #'s 1, 2[0], 4 together and write a usage line, e.g.:  '   or: <rootCommand> -h | --help [<command>]'
               c. Join strings from #'s 1, 2 together, to start building usage line, e.g.: '   or: <rootCommand> <subCommand0>..<subCommandN>'
               d. for each option string from #5 that does not start with a '[',
                   i.  if 8c.Length + optionUsage.Length < maxWidth, join 8c and the option usage string together, e.g.  'or: <rootCommand> <subCommand0>..<subCommandN> -a | --optionA[=<argName>]'
                   ii. otherwise, add a new line to be written to the output with the option, e.g.                       '                                               -a | --optionA[=<argName>]'
               e. If the last string written to in 8d.Length + #6.Length < maxWidth, then  '{8d} {6}'; otherwise add a new line: '{padding}{6}'
               f. If #7.Length > 0
                   i. if the last string written to in 8d.Length + #7.Length < maxWidth, then '{8d} {7}'; otherwise add a new line: '{padding}{7}'
           9. Write all the lines.
        */
        public static SectionBodyWriter WriteUsageSectionBody =
            static (HelpContextEx context) =>
            {
                return false;

                IEnumerable<string> GetUsageParts()
                {
                    var displayOptionTitle = false;

                    var parentCommands = context.Command
                        .RecurseWhileNotNull(static c => c.Parents.OfType<Command>().FirstOrDefault())
                        .Reverse();

                    foreach (var c in parentCommands)
                    {
                        if (!displayOptionTitle)
                        {
                            displayOptionTitle = c.Options.Any(static x => x is { Recursive: true, Hidden: false });
                        }

                        yield return c.Name;
                    }
                }

                IEnumerable<string> GetSymbolUsage(Symbol symbol, ICollection<string>? aliasSet)
                {
                    var aliases = aliasSet is null
                        ? [symbol.Name]
                        : new[] { symbol.Name }.Concat(aliasSet)
                            .Select(static r => r.SplitPrefix())
                            .OrderBy(static r => r.Prefix, StringComparer.OrdinalIgnoreCase)
                            .ThenBy(static r => r.Alias, StringComparer.OrdinalIgnoreCase)
                            .GroupBy(static t => t.Alias)
                            .Select(static t => t.First())
                            .Select(static t => $"{t.Prefix}{t.Alias}");


                    if (symbol is RootCommand rc)
                    {
                        var hasSubcommands = rc.Subcommands.Count > 0;
                        var hasArgument = rc.GetParameters().Any();

                    }
                    else if (symbol is Command c)
                    {
                        var hasSubcommands = c.Subcommands.Count > 0;
                        var hasArgument = c.GetParameters().Any();
                    }
                    else if (symbol is Option o)
                    {
                        var hasArgument = o.GetParameters().Any();
                    }
                }
            };

        public static SectionBodyWriter WriteDescriptionSectionBody =
            static (HelpContextEx context) =>
            {
                return false;
            };

        public static SectionBodyWriter WriteSubcommandsSectionBody =
            static (HelpContextEx context) =>
            {
                return false;
            };

        public static SectionBodyWriter WriteOptionsSectionBody =
            static (HelpContextEx context) =>
            {
                return false;
            };

        public static SectionBodyWriter WriteArgumentsSectionBody =
            static (HelpContextEx context) =>
            {
                return false;
            };

        public static SectionBodyWriter WriteExamplesSectionBody =
            static (HelpContextEx context) => false;

        public static SectionBodyWriter WriteNotesSectionBody =
            static (HelpContextEx context) => false;
    }
}

public delegate void SectionHeaderWriter(HelpContextEx context, string title, string description = "");
public delegate bool SectionBodyWriter(HelpContextEx context);
public delegate void SectionWriter(HelpContextEx context, SectionHeaderWriter writeHeader, SectionBodyWriter writeBody);