using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

namespace OctopusDeployMCPServer.CommandLine.Builder
{
    public sealed class ArgumentBuilder<T>
    {
        private ArgumentBuilder(Argument<T> argument)
        {
            Argument = argument;
        }

        public static ArgumentBuilder<T> CreateArgument(string name) => new(new Argument<T>(name));

        public static ArgumentBuilder<T> ConfigureArgument(Argument<T> argument) => new(argument);

        private Argument<T> Argument { get; }

        public ArgumentBuilder<T> AddCompletionSource(Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            Argument.CompletionSources.Add(completionSource);
            return this;
        }

        public ArgumentBuilder<T> AddValidator(Action<ArgumentResult> validationAction)
        {
            Argument.Validators.Add(validationAction);
            return this;
        }

        public Argument<T> BuildArgument() => Argument;

        public ArgumentBuilder<T> SetArity(ArgumentArity arity)
        {
            Argument.Arity = arity;
            return this;
        }

        public ArgumentBuilder<T> SetCustomParser(Func<ArgumentResult, T> customParser)
        {
            Argument.CustomParser = customParser;
            return this;
        }

        public ArgumentBuilder<T> SetDefaultValue(Func<ArgumentResult, T> defaultValueFactory)
        {
            Argument.DefaultValueFactory = defaultValueFactory;
            return this;
        }

        public ArgumentBuilder<T> SetDescription(string description)
        {
            Argument.Description = description;
            return this;
        }

        public ArgumentBuilder<T> SetHelpName(string name)
        {
            Argument.HelpName = name;
            return this;
        }

        public ArgumentBuilder<T> SetIsHidden(bool isHidden = true)
        {
            Argument.Hidden = isHidden;
            return this;
        }
    }

    public sealed class OptionBuilder<T>
    {
        private OptionBuilder(Option<T> option)
        {
            Option = option;
        }

        public static OptionBuilder<T> CreateOption(string name, string[] aliases) => new(new Option<T>(name, aliases));

        public static OptionBuilder<T> ConfigureOption(Option<T> option) => new(option);


        private Option<T> Option { get; }

        public OptionBuilder<T> AcceptLegalFileNamesOnly()
        {
            Option.AcceptLegalFileNamesOnly();
            return this;
        }

        public OptionBuilder<T> AcceptLegalFilePathsOnly()
        {
            Option.AcceptLegalFilePathsOnly();
            return this;
        }

        public OptionBuilder<T> AcceptOnlyFromAmong(string[] values)
        {
            Option.AcceptOnlyFromAmong(values);
            return this;
        }

        public OptionBuilder<T> AddAlias(string alias)
        {
            Option.Aliases.Add(alias);
            return this;
        }

        public OptionBuilder<T> AddAliases(IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(a => Option.Aliases.Add(a));
            return this;
        }

        public OptionBuilder<T> AddCompletionSource(Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            Option.CompletionSources.Add(completionSource);
            return this;
        }

        public OptionBuilder<T> AddValidator(Action<OptionResult> validationAction)
        {
            Option.Validators.Add(validationAction);
            return this;
        }

        public Option BuildOption() => Option;

        public OptionBuilder<T> SetAllowMultipleArgumentsPerToken(bool value = true)
        {
            Option.AllowMultipleArgumentsPerToken = value;
            return this;
        }

        public OptionBuilder<T> SetArity(ArgumentArity arity)
        {
            Option.Arity = arity;
            return this;
        }
        public OptionBuilder<T> SetAction(CommandLineAction action)
        {
            Option.Action = action;
            return this;
        }

        public OptionBuilder<T> SetCustomParser(Func<ArgumentResult, T> customParser)
        {
            Option.CustomParser = customParser;
            return this;
        }

        public OptionBuilder<T> SetDefaultValue(Func<ArgumentResult, T> defaultValueFactory)
        {
            Option.DefaultValueFactory = defaultValueFactory;
            return this;
        }

        public OptionBuilder<T> SetDescription(string description)
        {
            Option.Description = description;
            return this;
        }

        public OptionBuilder<T> SetHelpName(string name)
        {
            Option.HelpName = name;
            return this;
        }

        public OptionBuilder<T> SetIsHidden(bool isHidden = true)
        {
            Option.Hidden = isHidden;
            return this;
        }

        public OptionBuilder<T> SetRecursive(bool value = true)
        {
            Option.Recursive = value;
            return this;
        }

        public OptionBuilder<T> SetRequired(bool required = true)
        {
            Option.Required = required;
            return this;
        }
    }

    public sealed class RootCommandBuilder
    {
        private RootCommandBuilder(RootCommand command)
        {
            Command = command;
        }

        public static RootCommandBuilder CreateRootCommand(string description = "") => new(new RootCommand(description));

        public static RootCommandBuilder ConfigureRootCommand(RootCommand command) => new(command);

        private RootCommand Command { get; }

        public RootCommandBuilder AddAlias(string alias)
        {
            Command.Aliases.Add(alias);
            return this;
        }

        public RootCommandBuilder AddAliases(IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(a => Command.Aliases.Add(a));
            return this;
        }

        public RootCommandBuilder AddArgument(Argument argument)
        {
            Command.Add(argument);
            return this;
        }

        public RootCommandBuilder AddArgument<T>(Argument<T> argument)
        {
            Command.Add(argument);
            return this;
        }

        public RootCommandBuilder AddArgument<T>(Func<ArgumentBuilder<T>> argumentBuilder)
        {
            Command.Add(argumentBuilder().BuildArgument());
            return this;
        }

        public RootCommandBuilder AddDirective(string name, CommandLineAction action)
        {
            Command.Add(new Directive(name) { Action = action });
            return this;
        }

        public RootCommandBuilder AddOption(Option option)
        {
            Command.Add(option);
            return this;
        }

        public RootCommandBuilder AddOption<T>(Func<OptionBuilder<T>> optionBuilder)
        {
            Command.Add(optionBuilder().BuildOption());
            return this;
        }

        public RootCommandBuilder AddSubcommand(Command command)
        {
            Command.Add(command);
            return this;
        }

        public RootCommandBuilder AddSubcommand(Func<CommandBuilder> subcommandBuilder)
        {
            Command.Add(subcommandBuilder().BuildCommand());
            return this;
        }

        public RootCommandBuilder AddValidator(Action<CommandResult> validationAction)
        {
            Command.Validators.Add(validationAction);
            return this;
        }

        public RootCommand BuildCommand() => Command;

        public RootCommandBuilder SetAction(Action<ParseResult> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetAction(Func<ParseResult, int> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetAction(Func<ParseResult, CancellationToken, Task> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetAction(Func<ParseResult, Task> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetAction(Func<ParseResult, Task<int>> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetAction(Func<ParseResult, CancellationToken, Task<int>> action)
        {
            Command.SetAction(action);
            return this;
        }

        public RootCommandBuilder SetDescription(string description)
        {
            Command.Description = description;
            return this;
        }

        public RootCommandBuilder SetIsHidden(bool isHidden = true)
        {
            Command.Hidden = isHidden;
            return this;
        }

        public RootCommandBuilder UseDiagramDirective()
        {
            Command.Directives.Add(new DiagramDirective());
            return this;
        }

        public RootCommandBuilder UseEnvironmentVariableDirective()
        {
            Command.Directives.Add(new EnvironmentVariablesDirective());
            return this;
        }

        public RootCommandBuilder UseSuggestDirective()
        {
            Command.Directives.Add(new SuggestDirective());
            return this;
        }

        public RootCommandBuilder UseSuggestDirective(CommandLineAction action)
        {
            Command.Directives.Add(new SuggestDirective() { Action = action });
            return this;
        }
    }

    public sealed class CommandBuilder
    {
        private CommandBuilder(Command command)
        {
            Command = command;
        }

        public static CommandBuilder CreateCommand(string name, string? description = null) => new(new Command(name, description));

        public static CommandBuilder ConfigureCommand(Command command) => new(command);


        private Command Command { get; }

        public CommandBuilder AddAlias(string alias)
        {
            Command.Aliases.Add(alias);
            return this;
        }

        public CommandBuilder AddAliases(IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(a => Command.Aliases.Add(a));
            return this;
        }

        public CommandBuilder AddArgument(Argument argument)
        {
            Command.Add(argument);
            return this;
        }

        public CommandBuilder AddArgument<T>(Argument<T> argument)
        {
            Command.Add(argument);
            return this;
        }

        public CommandBuilder AddArgument<T>(Func<ArgumentBuilder<T>> argumentBuilder)
        {
            Command.Add(argumentBuilder().BuildArgument());
            return this;
        }

        public CommandBuilder AddOption(Option option)
        {
            Command.Add(option);
            return this;
        }

        public CommandBuilder AddOption<T>(Func<OptionBuilder<T>> optionBuilder)
        {
            Command.Add(optionBuilder().BuildOption());
            return this;
        }

        public CommandBuilder AddSubcommand(Command command)
        {
            Command.Add(command);
            return this;
        }

        public CommandBuilder AddSubcommand(Func<CommandBuilder> subcommandBuilder)
        {
            Command.Add(subcommandBuilder().BuildCommand());
            return this;
        }

        public CommandBuilder AddValidator(Action<CommandResult> validationAction)
        {
            Command.Validators.Add(validationAction);
            return this;
        }

        public Command BuildCommand() => Command;

        public CommandBuilder SetAction(Action<ParseResult> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetAction(Func<ParseResult, int> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetAction(Func<ParseResult, CancellationToken, Task> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetAction(Func<ParseResult, Task> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetAction(Func<ParseResult, Task<int>> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetAction(Func<ParseResult, CancellationToken, Task<int>> action)
        {
            Command.SetAction(action);
            return this;
        }

        public CommandBuilder SetDescription(string description)
        {
            Command.Description = description;
            return this;
        }

        public CommandBuilder SetIsHidden(bool isHidden = true)
        {
            Command.Hidden = isHidden;
            return this;
        }
    }
}
