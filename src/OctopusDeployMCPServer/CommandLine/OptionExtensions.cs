using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

namespace OctopusDeployMCPServer.CommandLine
{
    public static class OptionExtensions
    {
        public static Option<T> AcceptLegalFileNamesOnly<T>(this Option<T> option)
        {
            option.AcceptLegalFileNamesOnly();
            return option;
        }

        public static Option<T> AcceptLegalFilePathsOnly<T>(this Option<T> option)
        {
            option.AcceptLegalFilePathsOnly();
            return option;
        }

        public static Option<T> AcceptOnlyFromAmong<T>(this Option<T> option, string[] values)
        {
            option.AcceptOnlyFromAmong(values);
            return option;
        }

        public static Option AddAlias(this Option option, string alias)
        {
            option.Aliases.Add(alias);
            return option;
        }

        public static Option<T> AddAlias<T>(this Option<T> option, string alias)
        {
            option.Aliases.Add(alias);
            return option;
        }

        public static Option AddAliases(this Option option, IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(option.Aliases.Add);
            return option;
        }

        public static Option<T> AddAliases<T>(this Option<T> option, IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(option.Aliases.Add);
            return option;
        }

        public static Option AddCompletionSource(this Option option, Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            option.CompletionSources.Add(completionSource);
            return option;
        }

        public static Option<T> AddCompletionSource<T>(this Option<T> option, Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            option.CompletionSources.Add(completionSource);
            return option;
        }

        public static Option AddValidator(this Option option, Action<OptionResult> validationAction)
        {
            option.Validators.Add(validationAction);
            return option;
        }

        public static Option<T> AddValidator<T>(this Option<T> option, Action<OptionResult> validationAction)
        {
            option.Validators.Add(validationAction);
            return option;
        }

        public static Option AddValidators(this Option option, IEnumerable<Action<OptionResult>> validationActions)
        {
            validationActions.ToList().ForEach(option.Validators.Add);
            return option;
        }

        public static Option<T> AddValidators<T>(this Option<T> option ,IEnumerable<Action<OptionResult>> validationActions)
        {
            validationActions.ToList().ForEach(option.Validators.Add);
            return option;
        }

        public static Option SetAllowMultipleArgumentsPerToken(this Option option, bool value = true)
        {
            option.AllowMultipleArgumentsPerToken = value;
            return option;
        }

        public static Option<T> SetAllowMultipleArgumentsPerToken<T>(this Option<T> option, bool value = true)
        {
            option.AllowMultipleArgumentsPerToken = value;
            return option;
        }

        public static Option SetArity(this Option option, ArgumentArity arity)
        {
            option.Arity = arity;
            return option;
        }

        public static Option<T> SetArity<T>(this Option<T> option, ArgumentArity arity)
        {
            option.Arity = arity;
            return option;
        }

        public static Option SetAction(this Option option, CommandLineAction action)
        {
            option.Action = action;
            return option;
        }

        public static Option<T> SetAction<T>(this Option<T> option, CommandLineAction action)
        {
            option.Action = action;
            return option;
        }

        public static Option<T> SetCustomParser<T>(this Option<T> option, Func<ArgumentResult, T> customParser)
        {
            option.CustomParser = customParser;
            return option;
        }

        public static Option<T> SetDefaultValue<T>(this Option<T> option, Func<ArgumentResult, T> defaultValueFactory)
        {
            option.DefaultValueFactory = defaultValueFactory;
            return option;
        }

        public static Option SetDescription(this Option option, string description)
        {
            option.Description = description;
            return option;
        }

        public static Option<T> SetDescription<T>(this Option<T> option, string description)
        {
            option.Description = description;
            return option;
        }

        public static Option SetHelpName(this Option option, string name)
        {
            option.HelpName = name;
            return option;
        }

        public static Option<T> SetHelpName<T>(this Option<T> option, string name)
        {
            option.HelpName = name;
            return option;
        }

        public static Option SetIsHidden(this Option option, bool isHidden = true)
        {
            option.Hidden = isHidden;
            return option;
        }

        public static Option<T> SetIsHidden<T>(this Option<T> option, bool isHidden = true)
        {
            option.Hidden = isHidden;
            return option;
        }

        public static Option SetRecursive(this Option option, bool value = true)
        {
            option.Recursive = value;
            return option;
        }

        public static Option<T> SetRecursive<T>(this Option<T> option, bool value = true)
        {
            option.Recursive = value;
            return option;
        }

        public static Option SetRequired(this Option option, bool required = true)
        {
            option.Required = required;
            return option;
        }

        public static Option<T> SetRequired<T>(this Option<T> option, bool required = true)
        {
            option.Required = required;
            return option;
        }
    }
}
