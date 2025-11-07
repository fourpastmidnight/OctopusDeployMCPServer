using System.ComponentModel;
using ModelContextProtocol.Server;

namespace OctopusDeployMCPServer.Tools
{
    [McpServerToolType]
    public static class EchoTool
    {
        [McpServerTool, Description("Echoes the message back to the client.")]
        public static string Echo(string message) => $"Hello from C#: {message}";

        [McpServerTool, Description("Echoes in reverse the messsage sent by the client.")]
        public static string ReverseEcho(string message) => new(message.Reverse().ToArray());
    }
}
