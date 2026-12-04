using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace HelloWorldAgent.Agents;

// One specialist agent, scoped to a single kernel/plugin and its own system prompt.
public class SpecialistAgent
{
	private readonly Kernel _kernel;
	private readonly IChatCompletionService _chatService;
	private readonly string _systemPrompt;
	private readonly OpenAIPromptExecutionSettings _settings = new()
	{
		FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
		Temperature = 0
	};

	public SpecialistAgent(Kernel kernel, string systemPrompt)
	{
		_kernel = kernel;
		_chatService = kernel.GetRequiredService<IChatCompletionService>();
		_systemPrompt = systemPrompt;
	}

	public async Task<string> RunAsync(string task, string context = "")
	{
		// The model occasionally calls its function but returns no final text;
		// one retry clears this up almost every time. Auto function-calling
		// mutates the ChatHistory it's given (appending the tool call and its
		// result), so a retry must start from a fresh one - reusing the same
		// instance sends an already-resolved tool call back to the API and
		// gets rejected with "tool call validation failed".
		for (var attempt = 0; attempt < 2; attempt++)
		{
			var history = new ChatHistory(_systemPrompt);
			if (!string.IsNullOrEmpty(context))
				history.AddUserMessage($"Earlier results:\n{context}");
			history.AddUserMessage(task);

			var result = await _chatService.GetChatMessageContentAsync(history, _settings, _kernel);
			if (!string.IsNullOrWhiteSpace(result.Content))
				return result.Content;
		}

		return "Invalid operation/expression";
	}
}
