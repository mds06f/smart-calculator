using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace HelloWorldAgent.Plugins;

public class SwitchesPlugin
{
	private readonly List<Models.SwitchModel> _lights =
	[
		new Models.SwitchModel { Id = 1, Room = "Living Room", Name = "Ceiling Light", Type = Models.SwitchTypes.Light, IsOn = false },
		new Models.SwitchModel { Id = 2, Room = "Bedroom", Name = "Ceiling Light", Type = Models.SwitchTypes.Light, IsOn = true },
		new Models.SwitchModel { Id = 3, Room = "Kitchen", Name = "Chimney Fan", Type = Models.SwitchTypes.Fan, IsOn = false },
		new Models.SwitchModel { Id = 4, Room = "Bathroom", Name = "Vanity Light", Type = Models.SwitchTypes.Light, IsOn = true },
	];



	[KernelFunction("get_switches")]
	[Description("Get the list of switches and their current states")]
	public async Task<IEnumerable<Models.SwitchModel>> GetSwitchesAsync()
	{
		return _lights;
	}

	[KernelFunction("change_switch_state")]
	[Description("Change the state of a specific switch by on or off")]
	public async Task<Models.SwitchModel?> ChangeSwitchStateAsync(int id, bool isOn)
	{
		var switchModel = _lights.FirstOrDefault(l => l.Id == id);
		switchModel?.IsOn = isOn;

		return switchModel;
	}
}
