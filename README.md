# Smart Agent (C#)

A console chat agent built with **Microsoft Semantic Kernel**, talking to
Groq's LLMs (OpenAI-compatible). An orchestrator splits each request into
tasks for three specialist agents, runs independent tasks concurrently and
dependent ones afterward, then combines their results — the plugins in
`Plugins/` do the actual work, the model never computes or looks anything
up itself.

## Features

- Console chat loop with conversational memory (last 5 lines kept as context)
- Three specialist agents, each scoped to one plugin:
  - `home` — `SwitchesPlugin` (list/toggle a few fake smart-home switches)
  - `calculator` — `CalculatorPlugin` (basic arithmetic: `+`, `-`, `*`, `/`, `^`)
  - `system` — `GetSystemInfoPlugin` (current date/time, basic OS/.NET info)
- Requests that don't match any task get exactly: `Invalid operation/expression`

## Getting started

Requires .NET 10 SDK.

Set your Groq API key in `HelloWorldAgent/appsettings.Local.json`
(gitignored, overlays `appsettings.json`):

```json
{
  "GroqCloud": {
    "Key": "..."
  }
}
```

```bash
dotnet run --project HelloWorldAgent
```

## Project structure

```
HelloWorldAgent/
├── Program.cs                      # Builds the agents, runs the chat loop
├── Orchestrator.cs                 # Routes a request into tasks and combines results
├── Agents/
│   ├── SpecialistAgent.cs          # One kernel + system prompt, runs a single task
│   └── AgentFactory.cs             # Builds the home/calculator/system agents
├── Plugins/
│   ├── CalculatorPlugin.cs         # calculate
│   ├── SwitchesPlugin.cs           # get_switches, change_switch_state
│   └── GetSystemInfoPlugin.cs      # get_current_time, get_system_info
├── Models/
│   ├── SwitchModel.cs
│   ├── AgentTask.cs                # {agent, task, depends} parsed from the router's reply
│   └── AgentResult.cs
├── appsettings.json                # Model/endpoint config (key left blank, committed)
└── appsettings.Local.json          # Real API key (gitignored, not committed)
```

## How it works

1. **Plugins/** define each capability as a `[KernelFunction]` — the only
   way any agent does math, reads/changes switch state, or looks anything
   up.
2. **Agents/AgentFactory.cs** builds three `SpecialistAgent`s, each with its
   own kernel scoped to one plugin and its own system prompt.
3. **Orchestrator.cs** asks the model to split the request into tasks
   tagged `depends: true/false`. Tasks with `depends: false` run
   concurrently first; tasks with `depends: true` run afterward, given the
   earlier results as context. Results are combined into one final reply
   (returned directly if there's only one, or combined by the model if
   there are several). No tasks means the request didn't match any agent,
   so the orchestrator replies `Invalid operation/expression`.
4. **Program.cs** just wires the console chat loop to `Orchestrator.RunAsync`,
   keeping the last 5 lines of conversation as context for the router.
