using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using HelloWorldAgent;
using HelloWorldAgent.Agents;

const int contextMessages = 5; // only the most recent lines are sent, to cap cost

IConfiguration config = new ConfigurationBuilder()
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
	.Build();

const string provider = "GroqCloud";

var modelName = config[$"{provider}:Model"] ?? throw new InvalidOperationException("Model name is not configured");
var apiKey = config[$"{provider}:Key"] ?? throw new InvalidOperationException("Groq API key is not configured");
var endpoint = new Uri(config[$"{provider}:Url"] ?? throw new InvalidOperationException("GroqCloud URL is not configured"));

// Three specialist agents (one per plugin), plus a plain router/combiner kernel.
var agents = AgentFactory.BuildAgents(modelName, apiKey, endpoint);

var routerKernel = Kernel.CreateBuilder()
	.AddOpenAIChatCompletion(modelId: modelName, apiKey: apiKey, endpoint: endpoint)
	.Build();
var routerChat = routerKernel.GetRequiredService<IChatCompletionService>();

var historyLines = new List<string>();
string? userInput;
do
{
	Console.Write("You > ");
	userInput = Console.ReadLine();
	if (userInput is null
		|| userInput.Equals("quit", StringComparison.InvariantCultureIgnoreCase)
		|| userInput.Equals("exit", StringComparison.InvariantCultureIgnoreCase))
	{
		break;
	}

	try
	{
		var recentHistory = historyLines.Skip(Math.Max(0, historyLines.Count - contextMessages));
		var historyText = recentHistory.Any() ? string.Join("\n", recentHistory) : "(none)";

		var reply = await Orchestrator.RunAsync(userInput, historyText, agents, routerChat);

		Console.WriteLine($"Amber > {reply}");
		historyLines.Add($"user: {userInput}");
		historyLines.Add($"assistant: {reply}");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Amber Disguise > {ex.Message}");
	}
} while (true);
