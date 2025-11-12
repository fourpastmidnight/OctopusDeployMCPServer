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

        public static Option<T> AddAlias<T>(this Option<T> option, string alias)
        {
            option.Aliases.Add(alias);
            return option;
        }

        public static Option<T> AddAliases<T>(this Option<T> option, IEnumerable<string> aliases)
        {
            aliases.ToList().ForEach(option.Aliases.Add);
            return option;
        }

        public static Option<T> AddCompletionSource<T>(this Option<T> option, Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            option.CompletionSources.Add(completionSource);
            return option;
        }

        public static Option<T> AddValidator<T>(this Option<T> option, Action<OptionResult> validationAction)
        {
            option.Validators.Add(validationAction);
            return option;
        }

        public static Option<T> SetAllowMultipleArgumentsPerToken<T>(this Option<T> option, bool value = true)
        {
            option.AllowMultipleArgumentsPerToken = value;
            return option;
        }

        public static Option<T> SetArity<T>(this Option<T> option, ArgumentArity arity)
        {
            option.Arity = arity;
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

        public static Option<T> SetDescription<T>(this Option<T> option, string description)
        {
            option.Description = description;
            return option;
        }

        public static Option<T> SetHelpName<T>(this Option<T> option, string name)
        {
            option.HelpName = name;
            return option;
        }

        public static Option<T> SetIsHidden<T>(this Option<T> option, bool isHidden = true)
        {
            option.Hidden = isHidden;
            return option;
        }

        public static Option<T> SetRecursive<T>(this Option<T> option, bool value = true)
        {
            option.Recursive = value;
            return option;
        }

        public static Option<T> SetRequired<T>(this Option<T> option, bool required = true)
        {
            option.Required = required;
            return option;
        }
    }
}
