using System.Text.Json;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using HelloWorldAgent.Agents;
using HelloWorldAgent.Models;

namespace HelloWorldAgent;

// Splits a user request into tasks for the specialist agents in Agents/.
// Independent tasks run concurrently; tasks that depend on another task's
// result run afterward, with that result given to them as context. Results
// are then combined into one final reply.
public static class Orchestrator
{
	private const string RouterPromptTemplate = """
		You split a user request into tasks for three specialist agents:
		- "home": lists/controls smart switches (lights, fans)
		- "calculator": does arithmetic
		- "system": reports the current date/time or system info

		Only create a task when the request genuinely needs one of those
		three things done. Greetings, small talk, opinions, jokes, general
		knowledge questions, and questions about you (your name, model, who
		made you, how you work) are NOT tasks, even if a word like "system"
		or "time" appears in them in passing - reply with [] for those.

		Reply with ONLY a JSON list of tasks, as {{"agent": "home"|"calculator"|"system",
		"task": "...", "depends": true|false}}. Set "depends" to true only
		when the task needs the result of another task in this same list
		(e.g. multiplying by a switch count that another task looks up);
		otherwise false. Each task's instruction must be self-contained,
		resolving any "it"/"that" from the conversation below. If no task
		applies, reply with [].

		Switch states, the time, and system info can change between
		messages - never reuse an old value for these from the conversation
		history, even if it was just reported. Instead, always add a fresh
		"home" or "system" task to look it up again. Only reuse a value
		from history when it's a plain number the user explicitly refers
		back to (e.g. "add 5 to it" after being told a sum).

		Conversation so far:
		{0}

		User request: {1}
		""";

	// Temperature 0 so the router/combiner give consistent wording run to run.
	private static readonly OpenAIPromptExecutionSettings RouterSettings = new() { Temperature = 0 };

	public static async Task<string> RunAsync(
		string request,
		string historyText,
		Dictionary<string, SpecialistAgent> agents,
		IChatCompletionService routerChat)
	{
		var prompt = string.Format(RouterPromptTemplate, historyText, request);
		var routerReply = await routerChat.GetChatMessageContentAsync(prompt, RouterSettings);
		var tasks = ParseTasks(routerReply.Content ?? "");
		// Console.Error.WriteLine($"[DEBUG] router raw: {routerReply.Content}");

		var independent = tasks.Where(t => !t.Depends).ToList();
		var dependent = tasks.Where(t => t.Depends).ToList();

		var results = new List<AgentResult>();

		if (independent.Count > 0)
			results.AddRange(await Task.WhenAll(independent.Select(t => RunTaskAsync(agents, t))));

		if (dependent.Count > 0)
		{
			var context = string.Join("\n", results.Select(r => $"- {r.Result}"));
			// Console.Error.WriteLine($"[DEBUG] dependent context: {context}");
			results.AddRange(await Task.WhenAll(dependent.Select(t => RunTaskAsync(agents, t, context))));
		}

		// Console.Error.WriteLine($"[DEBUG] results: {JsonSerializer.Serialize(results)}");

		if (results.Count == 0)
			return "Invalid operation/expression";

		if (results.Count == 1)
			return results[0].Result;

		var combinedPrompt = "These are already-final results from different tools. State them "
			+ "plainly for the user in one short reply. Do not recompute them, combine them "
			+ "mathematically, or add them together:\n"
			+ string.Join("\n", results.Select(r => $"- {r.Result}"));
		var combined = await routerChat.GetChatMessageContentAsync(combinedPrompt, RouterSettings);
		return combined.Content ?? "";
	}

	private static async Task<AgentResult> RunTaskAsync(Dictionary<string, SpecialistAgent> agents, AgentTask task, string context = "")
	{
		if (!agents.TryGetValue(task.Agent, out var agent))
			return new AgentResult { Agent = task.Agent, Task = task.Task, Result = $"Unknown agent '{task.Agent}'." };

		var result = await agent.RunAsync(task.Task, context);
		return new AgentResult { Agent = task.Agent, Task = task.Task, Result = result };
	}

	private static List<AgentTask> ParseTasks(string reply)
	{
		reply = reply.Trim();
		if (reply.StartsWith("```"))
		{
			reply = reply.Trim('`');
			if (reply.StartsWith("json"))
				reply = reply[4..].Trim();
		}

		try
		{
			return JsonSerializer.Deserialize<List<AgentTask>>(reply) ?? [];
		}
		catch (JsonException)
		{
			return [];
		}
	}
}
