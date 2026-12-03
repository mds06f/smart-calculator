using System.Text.Json.Serialization;

namespace HelloWorldAgent.Models;

public class AgentTask
{
	[JsonPropertyName("agent")]
	public string Agent { get; set; } = "";

	[JsonPropertyName("task")]
	public string Task { get; set; } = "";

	[JsonPropertyName("depends")]
	public bool Depends { get; set; }
}
