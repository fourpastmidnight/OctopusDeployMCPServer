using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Help;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

using OctopusDeployMCPServer.CommandLine.Help;

namespace OctopusDeployMCPServer.CommandLine;

public static class CommandExtensions
{
    public static Command AddAlias(this Command command, string alias)
    {
        command.Aliases.Add(alias);
        return command;
    }

    public static Command AddAliases(this Command command, IEnumerable<string> aliases)
    {
        aliases.ToList().ForEach(a => command.Aliases.Add(a));
        return command;
    }

    public static Command AddArgument<T>(this Command command, Argument<T> argument)
    {
        command.Add(argument);
        return command;
    }

    public static Command AddArguments(this Command command, IEnumerable<Argument> arguments)
    {
        arguments.ToList().ForEach(command.Add);
        return command;
    }

    public static RootCommand AddDirective(this RootCommand command, string name, CommandLineAction action)
    {
        command.Add(new Directive(name) { Action = action });
        return command;
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public static RootCommand AddDirective<TDirective>(this RootCommand command, TDirective directive) where TDirective : Directive
    {
        command.Directives.Add(directive);
        return command;
    }

    public static RootCommand AddDirectives<TDirective>(this RootCommand command, IEnumerable<TDirective> directives) where TDirective : Directive
    {
        directives.ToList().ForEach(command.Directives.Add);
        return command;
    }

    public static Command AddOption<T>(this Command command, Option<T> option)
    {
        command.Add(option);
        return command;
    }

    public static Command AddOptions(this Command command, IEnumerable<Option> options)
    {
        options.ToList().ForEach(command.Add);
        return command;
    }

    public static Command AddSubcommand(this Command command, Command subcommand)
    {
        command.Add(subcommand);
        return command;
    }

    public static Command AddSubcommands(this Command command, IEnumerable<Command> subcommands)
    {
        subcommands.ToList().ForEach(command.Add);
        return command;
    }

    public static Command AddValidator(this Command command, Action<CommandResult> validationAction)
    {
        command.Validators.Add(validationAction);
        return command;
    }

    public static Command AddValidators(this Command command, IEnumerable<Action<CommandResult>> validatorActions)
    {
        validatorActions.ToList().ForEach(command.Validators.Add);
        return command;
    }

    //public static Command UseCustomHelp(this Command command, Action<HelpContext> context, int? maxWidth = null)
    //{
    //    var helpOption = command.Options.FirstOrDefault(static o => o is HelpOption);
    //    if (helpOption is not null)
    //    {
    //        command.Options.Remove(helpOption);
    //    }

    //    var helpContext = new HelpContext(new HelpBuilder(), command, new StringWriter());

    //    return command;
    //}

    public static Command SetCommandAction(this Command command, Action<ParseResult> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetCommandAction(this Command command, Func<ParseResult, int> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetCommandAction(this Command command, Func<ParseResult, CancellationToken, Task> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetCommandAction(this Command command, Func<ParseResult, Task> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetCommandAction(this Command command, Func<ParseResult, Task<int>> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetCommandAction(this Command command, Func<ParseResult, CancellationToken, Task<int>> action)
    {
        command.SetAction(action);
        return command;
    }

    public static Command SetDescription(this Command command, string description)
    {
        command.Description = description;
        return command;
    }

    public static Command SetIsHidden(this Command command, bool isHidden = true)
    {
        command.Hidden = isHidden;
        return command;
    }

    public static Command SetTreatUnmatchedTokensAsErrors(this Command command, bool value = true)
    {
        command.TreatUnmatchedTokensAsErrors = value;
        return command;
    }

    public static RootCommand UseDiagramDirective(this RootCommand command)
    {
        return command.AddDirective(new DiagramDirective());
    }

    public static RootCommand UseEnvironmentVariableDirective(this RootCommand command) =>
        command.AddDirective(new EnvironmentVariablesDirective());

    public static RootCommand UseSuggestDirective(this RootCommand command) =>
        command.AddDirective(new SuggestDirective());

    public static RootCommand UseSuggestDirective(this RootCommand command, CommandLineAction action) =>
        command.AddDirective(new SuggestDirective() { Action = action });
}
