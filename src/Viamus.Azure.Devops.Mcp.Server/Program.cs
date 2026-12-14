using Viamus.Azure.Devops.Mcp.Core;
using Viamus.Azure.Devops.Mcp.Server.Configuration;
using Viamus.Azure.Devops.Mcp.Server.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ServerSecurityOptions>(
    builder.Configuration.GetSection(ServerSecurityOptions.SectionName));

builder.Services.AddAzureDevOpsMcp(builder.Configuration).WithHttpTransport();

var app = builder.Build();
app.UseApiKeyAuthentication();
// The SDK 2.x default MapMcp() pattern is "/", so the /mcp path must be explicit.
// Streamable HTTP runs stateless here: no Mcp-Session-Id is issued, every request is
// self-contained, which keeps the X-API-Key middleware sufficient as the only gate.
app.MapMcp("/mcp");
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));
app.Run();
