# README

This project implements a Model Context Protocol server to allow Microsoft Visual Studio, Microsoft Visual
Studio Code, Microsoft Teams, and Microsoft CoPilot and other allowable LLms to interoperate with Octopus
Deploy.

While Octopus Deploy has implemented their own MCP server, it barely has any functionality at all, and the
functionality it does have is not at all useful for what we would use it for. A MCP server for Octopus Deploy
could potentially lead to a replacement for Kraken, a homegrown NodeJS React single page application, which
has not been touched in 5 years and would take a significant amount of effort to update and rework.

Instead, a MCP server can more easily be updated with corresponding Octopus Deploy ReST API changes and MCP
clients would instantly receive those updates once the server is redeployed.
