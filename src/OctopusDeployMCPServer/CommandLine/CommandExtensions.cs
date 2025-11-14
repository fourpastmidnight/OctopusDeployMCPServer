using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Help;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

using OctopusDeployMCPServer.CommandLine.Help;

using HelpAction = System.CommandLine.Help.HelpAction;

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

    public static Command AddOption(this Command command, Option option)
    {
        command.Options.Add(option);
        return command;
    }

    public static Command AddOption(this Command command, Option option, Action<Option> configureOption)
    {
        command.Add(option);
        configureOption(option);
        return command;
    }

    public static Command AddOption<T>(this Command command, Option<T> option)
    {
        command.Add(option);
        return command;
    }

    public static Command AddOption<T>(this Command command, Option<T> option, Action<Option<T>> configureOption)
    {
        command.Add(option);
        configureOption(option);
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

    /// <summary>
    /// Configures the application to show help using the specified maximum output width.
    /// </summary>
    /// <param name="command">
    /// The command to which the help option belongs whose maximum width will be updated. If the command's options do not contain a
    /// <see cref="HelpOption"/> option instance, one will be created with the specified <paramref name="maxWidth"/>.
    /// </param>
    /// <param name="maxWidth">Maximum output width for the default help builder.</param>
    /// <returns>The same instance of <paramref name="command"/>.</returns>
    public static Command UseHelp(this Command command, int? maxWidth = null)
    {
        command.GetOrAddHelpOption().SetMaxWidth(maxWidth);
        return command;
    }

    /// <summary>
    /// Configures customization of the application's help output.
    /// </summary>
    /// <remarks>The specified aliases will override the default values.</remarks>
    /// <param name="command">
    /// The command to which the help option belongs whose help output will be customized. If the command's options do not contain
    /// a <see cref="HelpOption"/> option instance, one will be created with the specified <paramref name="maxWidth"/> invokable
    /// with the specified <paramref name="helpAliases"/>.</param>
    /// <param name="maxWidth">Maximum output width for the help builder.</param>
    /// <param name="helpAliases">
    /// The set of aliases that can be specified on the command line to request help. If none are provided, the default help aliases will be used:
    /// <code>
    ///     -h
    ///     /h
    ///     -?
    ///     /?
    /// </code>
    /// </param>
    /// <returns>Returns the same instance of <paramref name="command"/>.</returns>
    public static Command UseHelp(this Command command, int? maxWidth = null, params string[] helpAliases)
    {
        command.GetOrAddHelpOption().SetMaxWidth(maxWidth).SetAliases(helpAliases);
        return command;
    }

    /// <summary>
    /// Configures customization of the application's help output.
    /// </summary>
    /// <remarks>The specified aliases will override the default values.</remarks>
    /// <param name="command">
    /// The command to which the help option belongs whose help output will be customized. If the command's options do not contain
    /// a <see cref="HelpOption"/> option instance, one will be created with the specified <paramref name="maxWidth"/> invokable
    /// with the specified <paramref name="helpAliases"/>.</param>
    /// <param name="customize">A delegate that will be called to customize the help if help is requested.</param>
    /// <param name="maxWidth">Maximum output width for the help builder.</param>
    /// <param name="helpAliases">
    /// The set of aliases that can be specified on the command line to request help. If none are provided, the default help aliases will be used:
    /// <code>
    ///     -h
    ///     /h
    ///     -?
    ///     /?
    /// </code>
    /// </param>
    /// <returns>Returns the same instance of <paramref name="command"/>.</returns>
    public static Command UseHelp(this Command command, Action<HelpContext> customize, int? maxWidth = null, params string[] helpAliases)
    {
        var helpOption = command.GetOrAddHelpOption()
            .SetMaxWidth(maxWidth)
            .SetAliases(helpAliases);

        if (helpOption.Action is HelpAction action)
        {
            var newAction = new Help.HelpAction() { MaxWidth = action.MaxWidth };
            helpOption.Action = newAction;
        }

        // Looking at the source code for HelpOption.Action, it's actually annotated improperly.
        // Whenever you get this property, if the backing field is null, then a new HelpAction is assigned
        // and returned. And if you attempt to set the property to null, an exception is thrown.
        // This property will never return null.
        // ReSharper disable once NullableWarningSuppressionIsUsed
        ((Help.HelpAction)helpOption.Action!).Builder.OnCustomize = customize;


        return command;
    }

    public static RootCommand UseSuggestDirective(this RootCommand command) =>
        command.AddDirective(new SuggestDirective());

    public static RootCommand UseSuggestDirective(this RootCommand command, CommandLineAction action) =>
        command.AddDirective(new SuggestDirective() { Action = action });


    /// <summary>
    /// Gets the <see cref="HelpOption"/> instance associated with the specified command. If the command does not have
    /// an instance of a <see cref="HelpOption"/> in its options collection, then a new <see cref="HelpOption"/> is
    /// added to the command's options.
    /// </summary>
    /// <param name="command">
    /// The <see cref="Command"/> instance from which to retrieve the <see cref="HelpOption"/> or to which to add a new
    /// <see cref="HelpOption"/> instance.
    /// </param>
    /// <returns>
    /// Returns the existing or newly created <see cref="HelpOption"/> instance.
    /// </returns>
    private static HelpOption GetOrAddHelpOption(this Command command)
    {
        if (command.Options.FirstOrDefault(static o => o is HelpOption) is not HelpOption helpOption)
        {
            helpOption = new HelpOption();
            command.AddOption(helpOption);
        }

        return helpOption;
    }

    private static HelpOption SetAliases(this HelpOption option, params string[] helpAliases)
    {
        if (helpAliases.Length > 0)
        {
            option.Aliases.Clear();
            option.AddAliases(helpAliases);
        }

        return option;
    }

    private static HelpOption SetMaxWidth(this HelpOption option, int? maxWidth)
    {
        if (maxWidth is not null)
        {
            switch (option.Action)
            {
                case HelpAction action:
                    action.MaxWidth = (int)maxWidth;
                    break;
#pragma warning disable S1871
                case Help.HelpAction action:
                    action.MaxWidth = (int)maxWidth;
                    break;
#pragma warning restore S1871
            }
        }

        return option;
    }
}
