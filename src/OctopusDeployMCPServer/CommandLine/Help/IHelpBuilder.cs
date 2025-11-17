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
    public int MaxWidth { get; init; }

    public void Write(HelpContext context)
    {

    }
}