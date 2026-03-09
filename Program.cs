using BasicChat;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddFilter("Microsoft.Hosting.Lifetime", LogLevel.Warning);

//  Configure the host
builder.Configuration.AddUserSecrets<Program>();

//  The API Key for your provider
var apikey = builder.Configuration["Chat:TokenFactory:Key"] ?? throw new InvalidOperationException("Missing configuration: ApiKey. See the README for details.");

//  The Uri of your provider
var endpoint = "https://api.tokenfactory.us-central1.nebius.com/v1/";

string model = "deepseek-ai/DeepSeek-V3-0324-fast";

// Create OpenAI client with custom endpoint
var openAIClient = new OpenAI.OpenAIClient(
    credential: new System.ClientModel.ApiKeyCredential(apikey),
    options: new OpenAI.OpenAIClientOptions
    {
        Endpoint = new Uri(endpoint)
    });

// Create chat client from the OpenAI client
IChatClient chatClient = openAIClient
    .GetChatClient(model)
    .AsIChatClient();

// Setup IChatClient here
builder.Services.AddChatClient(chatClient);

builder.Services.AddHostedService<ConsoleChatApp>();

var app = builder.Build();

//  Run the app
await app.RunAsync();