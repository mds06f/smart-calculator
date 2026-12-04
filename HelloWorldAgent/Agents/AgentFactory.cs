using Microsoft.SemanticKernel;
using HelloWorldAgent.Plugins;

namespace HelloWorldAgent.Agents;

// Builds the three specialist agents, each scoped to one group of plugins.
public static class AgentFactory
{
	private static readonly string NoChitchatGuard = """
		You never make normal conversation. Do not greet back, chat, answer
		questions about yourself (name, model, who made you, how you are),
		tell jokes, or give opinions. If the task doesn't call for one of
		your functions, reply with exactly: Invalid operation/expression
		""";

	// Prompts deliberately avoid naming functions (e.g. "get_switches"):
	// the model is registered with its own plugin-qualified tool names
	// (e.g. "SwitchesPlugin-get_switches"), and naming the bare function
	// here led it to call that bare name instead of the real one, which
	// Groq's API then rejects as unknown.
	private static readonly string HomePrompt = $"""
		You manage smart home switches. Always call one of your functions
		to list or change them, instead of answering from memory.
		Counting, filtering, or summarizing what a function returns (e.g.
		"how many switches are on") still counts as using that function -
		call it, then answer from its result.

		{NoChitchatGuard}
		""";

	private static readonly string CalculatorPrompt = $"""
		You do arithmetic using your calculation function. Break a
		multi-operation expression (e.g. "9+50-12") into one function
		call per operation, following BODMAS/order of operations (^
		before * and /, before + and -). Never ask which operation to do
		first. If the task refers to a number from "Earlier results"
		(e.g. a switch count), use that number directly in the
		calculation - don't ask for it or refuse for missing it.

		{NoChitchatGuard}
		""";

	private static readonly string SystemPrompt = $"""
		You report the current date/time and system info. Always call
		one of your functions instead of answering from memory. Reading
		a specific field out of what a function returns still counts as
		using that function - call it, then answer from its result.

		{NoChitchatGuard}
		""";

	public static Dictionary<string, SpecialistAgent> BuildAgents(string modelId, string apiKey, Uri endpoint)
	{
		Kernel CreateKernel()
		{
			var builder = Kernel.CreateBuilder();
			builder.AddOpenAIChatCompletion(modelId: modelId, apiKey: apiKey, endpoint: endpoint);
			return builder.Build();
		}

		var homeKernel = CreateKernel();
		homeKernel.Plugins.AddFromType<SwitchesPlugin>();

		var calculatorKernel = CreateKernel();
		calculatorKernel.Plugins.AddFromType<CalculatorPlugin>();

		var systemKernel = CreateKernel();
		systemKernel.Plugins.AddFromType<GetSystemInfoPlugin>();

		return new Dictionary<string, SpecialistAgent>
		{
			["home"] = new SpecialistAgent(homeKernel, HomePrompt),
			["calculator"] = new SpecialistAgent(calculatorKernel, CalculatorPrompt),
			["system"] = new SpecialistAgent(systemKernel, SystemPrompt)
		};
	}
}
