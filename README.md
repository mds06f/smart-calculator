# Smart Agent (C#)

A console chat agent built with **Microsoft Semantic Kernel**, talking to
Groq's LLMs (OpenAI-compatible). The model calls plugin functions to do
math, read/change switch state, or look up system info — it never computes
or looks anything up itself.

## Features

- Console chat loop with conversational memory (`ChatHistory`)
- Plugins the model can call:
  - `CalculatorPlugin` — basic arithmetic (`+`, `-`, `*`, `/`, `^`)
  - `SwitchesPlugin` — list and toggle a few fake smart-home switches
  - `GetSystemInfoPlugin` — basic OS/.NET info
- Auto function-calling via `FunctionChoiceBehavior.Auto()`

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
├── Program.cs                      # Builds the kernel, registers plugins, runs the chat loop
├── Plugins/
│   ├── CalculatorPlugin.cs         # calculate
│   ├── SwitchesPlugin.cs           # get_switches, change_switch_state
│   └── GetSystemInfoPlugin.cs      # get_system_info
├── Models/
│   └── SwitchModel.cs
├── appsettings.json                # Model/endpoint config (key left blank, committed)
└── appsettings.Local.json          # Real API key (gitignored, not committed)
```
