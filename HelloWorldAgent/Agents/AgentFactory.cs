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

	private static readonly string HomePrompt = $"""
		You manage smart home switches with get_switches and
		change_switch_state. Always call a function instead of answering
		from memory.

		{NoChitchatGuard}
		""";

	private static readonly string CalculatorPrompt = $"""
		You do arithmetic with the calculate function. Break a
		multi-operation expression (e.g. "9+50-12") into one calculate
		call per operation, following BODMAS/order of operations (^
		before * and /, before + and -). Never ask which operation to do
		first.

		{NoChitchatGuard}
		""";

	private static readonly string SystemPrompt = $"""
		You report the current date/time and system info using
		get_system_info. Always call a function instead of answering from
		memory.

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
