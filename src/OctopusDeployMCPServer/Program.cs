using System.Reflection;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;

namespace OctopusDeployMCP.Server;

internal static class Program
{
    private static readonly Assembly Assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

    public static string ProgramNameAndVersion => $"\n{Assembly.GetName().Name} {Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion}";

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
            await Host.CreateDefaultBuilder(args)
                .UseContentRoot(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!)
                .ConfigureLogging(static logBuilder => logBuilder.ClearProviders())
                .ConfigureServices(static (_, services) =>
                {
                    services.AddMcpServer()
                        .WithStdioServerTransport()
                        .WithToolsFromAssembly();
                })
                .Build()
                .RunAsync();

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
}