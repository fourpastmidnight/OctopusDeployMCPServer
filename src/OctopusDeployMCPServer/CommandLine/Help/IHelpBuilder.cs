namespace OctopusDeployMCPServer.CommandLine.Help;

public interface IHelpBuilder
{
    void Write<T>(HelpContext<HelpBuilder> context) where T : IHelpBuilder;

    int MaxWidth { get; init; }
}