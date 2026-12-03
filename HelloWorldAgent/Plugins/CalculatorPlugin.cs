using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace HelloWorldAgent.Plugins;

public class CalculatorPlugin
{
	[KernelFunction("calculate")]
	[Description("Perform a mathematical calculation with two numbers. operations are +, -, *, /, ^ (power)")]
	public async Task<double> CalculateAsync(double a, double b, string operation)
	{
		return operation switch
		{
			"+" => a + b,
			"-" => a - b,
			"*" => a * b,
			"/" => a / b,
			"^" => Math.Pow(a, b),
			_ => throw new ArgumentException("Invalid operation")
		};
	}
}