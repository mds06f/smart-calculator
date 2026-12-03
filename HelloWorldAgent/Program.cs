using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using HelloWorldAgent.Plugins;

// 1. Build the configuration object
IConfiguration config = new ConfigurationBuilder()
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
	.Build();

const string provider = "GroqCloud";

// 2. Read individual values using colons for nested keys
var modelName = config[$"{provider}:Model"] ?? throw new InvalidOperationException("Model name is not configured");
var apiKey = config[$"{provider}:Key"] ?? throw new InvalidOperationException("Open Ai key is not configured");

var builder = Kernel.CreateBuilder();

//builder.AddOpenAIChatCompletion(modelName, apiKey);
//builder.AddGoogleAIGeminiChatCompletion(
//	modelId: modelName,
//	apiKey: apiKey,
//	apiVersion: GoogleAIVersion.V1_Beta
//);
builder.AddOpenAIChatCompletion(
	modelId: modelName,
	apiKey: apiKey,
	endpoint: new Uri(config[$"{provider}:Url"] ?? throw new InvalidOperationException("GroqCloud URL is not configured"))
);

var kernel = builder.Build();
var chatService = kernel.GetRequiredService<IChatCompletionService>();

// Add plugin
kernel.Plugins.AddFromType<HelloWorldAgent.Plugins.SwitchesPlugin>();
kernel.Plugins.AddFromType<HelloWorldAgent.Plugins.CalculatorPlugin>();
kernel.Plugins.AddFromType<GetSystemInfoPlugin>();

//Enable Planning
var settings = new OpenAIPromptExecutionSettings()
{
	FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
	Temperature = 0.1
};

//var settings = new GeminiPromptExecutionSettings
//{
//	ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions
//};

//var result1 = await kernel.InvokePromptAsync("Give me a one-sentence summary of Semantic Kernel.");
//Console.WriteLine(result1);

ChatHistory history = [];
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

	// Adds the user input to the history
	history.AddUserMessage(userInput);

	// Calls LLM
	try
	{
		//var result = chatService.GetChatMessageContentAsync(
		//	chatHistory: history,
		//	executionSettings: settings,
		//	kernel: kernel
		//).ContinueWith(task =>
		//{
		//	if (task.Status == TaskStatus.Faulted)
		//		throw task.Exception ?? new Exception("Unknown error occurred while getting chat message content.");

		//	// Display the result and add it to the history
		//	Console.WriteLine($"Amber > {task.Result}");

		//	// Adds the message from LLM to the history
		//	history.AddMessage(task.Result.Role, task.Result.Content ?? string.Empty);
		//});

		var result = await chatService.GetChatMessageContentAsync(
			chatHistory: history,
			executionSettings: settings,
			kernel: kernel
		);

		// Display the result and add it to the history
		Console.WriteLine($"Amber > {result}");

		// Adds the message from LLM to the history
		history.AddMessage(result.Role, result.Content ?? string.Empty);
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Amber Disguise > {ex.Message}");
	}
} while (true);
