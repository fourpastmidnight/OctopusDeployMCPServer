using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Parsing;

namespace OctopusDeployMCPServer.CommandLine
{
    public static class ArgumentExtensions
    {
        public static Argument<T> AddCompletionSource<T>(this Argument<T> argument, Func<CompletionContext, IEnumerable<CompletionItem>> completionSource)
        {
            argument.CompletionSources.Add(completionSource);
            return argument;
        }

        public static Argument<T> AddValidator<T>(this Argument<T> argument, Action<ArgumentResult> validationAction)
        {
            argument.Validators.Add(validationAction);
            return argument;
        }

        public static Argument<T> SetArity<T>(this Argument<T> argument, ArgumentArity arity)
        {
            argument.Arity = arity;
            return argument;
        }

        public static Argument<T> SetCustomParser<T>(this Argument<T> argument, Func<ArgumentResult, T> customParser)
        {
            argument.CustomParser = customParser;
            return argument;
        }

        public static Argument<T> SetDefaultValue<T>(this Argument<T> argument, Func<ArgumentResult, T> defaultValueFactory)
        {
            argument.DefaultValueFactory = defaultValueFactory;
            return argument;
        }

        public static Argument<T> SetDescription<T>(this Argument<T> argument, string description)
        {
            argument.Description = description;
            return argument;
        }

        public static Argument<T> SetHelpName<T>(this Argument<T> argument, string name)
        {
            argument.HelpName = name;
            return argument;
        }

        public static Argument<T> SetIsHidden<T>(this Argument<T> argument, bool isHidden = true)
        {
            argument.Hidden = isHidden;
            return argument;
        }
    }
}
