using EnterpriseMemoryAgent.Services;
using EnterpriseMemoryAgent.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var dataPath = Environment.GetEnvironmentVariable("DATA_PATH")
    ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "data"));

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(new DataLoader(dataPath));
builder.Services.AddSingleton<KnowledgeService>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<EnterpriseKnowledgeTools>();

await builder.Build().RunAsync();
