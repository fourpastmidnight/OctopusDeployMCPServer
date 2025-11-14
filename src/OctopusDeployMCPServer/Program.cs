using System.CommandLine;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using OctopusDeployMCPServer.CommandLine;
using OctopusDeployMCPServer.CommandLine.Help;

using Serilog;

namespace OctopusDeployMCPServer;

internal static partial class Program
{
    private static readonly Assembly Assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

    public static string ProgramNameAndVersion => $"\n{Assembly.GetName().Name} {Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? Assembly.GetName().Version?.ToString() ?? ""}";

    internal static async Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

#if DEBUG
        Log.Information("Starting up the Octopus Deploy MCP Server...");
#endif

        try
        {
            // If you need any of the command line parameters as part of application scaffolding, i.e.
            // users can specify configuration files or set environment variables to modify application runtime behavior,
            // then set up the command line here and parse it to get at those values during host setup.
            await new RootCommand("A Model Context Protocol (MCP) server implementation that contains tools, resources, and prompts for interoperating with an Octopus Deploy instance.")
                .AddOptions([
                    new Option<Uri>("--octopus-server-url", "-u")
                        .SetDescription("The URL to an Octopus Deploy instance.")
                        .SetHelpName("url")
                        .SetRequired(),
                    new Option<string>("--api-key", "-k")
                        .SetDescription("The Octopus Deploy API key used for authentication and authorization.")
                        .SetHelpName("key")
                        .SetRequired(),
                    new Option<Boolean>("--no-logo")
                        .SetDescription("Suppress the banner message showing the name and version of this program.")
                ])
                .UseHelp(static context =>
                {
                    //context.Command.Options
                    //    .Where(static o => o is { Hidden: false, Name: not ("--help" or "--version") })
                    //    .ToList()
                    //    .ForEach(o =>
                    //    {
                    //        switch (o.Name)
                    //        {
                    //            default:
                    //                context.HelpBuilder.CustomizeSymbol(
                    //                    o,
                    //                    firstColumnText: _ => HelpBuilder.Default.GetOptionUsageLabel(o),
                    //                    secondColumnText: _ => $"{o.Description}{WriteOptionality(o)}",
                    //                    defaultValue: _ => o.HasDefaultValue ? o.GetDefaultValue()?.ToString() ?? string.Empty : string.Empty
                    //                );

                    //                break;
                    //        }
                    //    });

                    // Set up new help sections to be used in a new help layout.
                    //public static Func<HelpContext, bool> UsageSection() =>
                    //    static ctx =>
                    //    {
                    //        ctx.HelpBuilder.WriteHeading
                    //    };


                    //context.HelpBuilder.CustomizeLayout(static _ =>
                    //    HelpBuilder.Default
                    //        .GetLayout()
                    //        .Prepend(static hc =>
                    //        {
                    //            hc.Output.WriteLine($"{ProgramNameAndVersion} - {Assembly.GetCustomAttribute<AssemblyTitleAttribute>()!.Title}");
                    //            return true;
                    //        })
                    //);

                    return;

#pragma warning disable IDE0061
                    static string WriteOptionality(Option o) =>
#pragma warning restore IDE0061
                        !(o.Required || o.Aliases.Any(static a => BuiltInOption().IsMatch(a))) ? " (optional)" : string.Empty;
                })
                .SetCommandAction(static parseResult =>
                {
                    return 0;
                })
                .Parse(args)
                .InvokeAsync();


            // Setup host and run the application.
            //new HostBuilder()
            //    .ConfigureDefaults(args)
            //    .UseContentRoot(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!)
            //    .ConfigureAppConfiguration((context, hostConfigBuilder) =>
            //    {
            //        var envName = context.HostingEnvironment?.EnvironmentName ?? "";

            //        _ =
            //    })
            //await Host.CreateDefaultBuilder(args)
            //    .UseContentRoot(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!)
            //    .ConfigureLogging(static logBuilder => logBuilder.ClearProviders())
            //    .ConfigureServices(static (_, services) =>
            //    {
            //        services.AddMcpServer()
            //            .WithStdioServerTransport()
            //            .WithToolsFromAssembly();
            //    })
            //    .Build()
            //    .RunAsync();

            return 0;

        } catch (Exception ex)
        {
            Log.Fatal(ex, "An unhandled exception occurred.");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    [GeneratedRegex(@"(?i)[-/](-?version|-?help|h|\?)", RegexOptions.None, "en-US")]
    private static partial Regex BuiltInOption();
}