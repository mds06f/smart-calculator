using System.Text.Json.Serialization;

namespace HelloWorldAgent.Models
{
	public enum SwitchTypes
	{
		[JsonPropertyName("light")]
		Light,
		[JsonPropertyName("fan")]
		Fan,
		[JsonPropertyName("ac")]
		AC,
		[JsonPropertyName("heater")]
		Heater,
		[JsonPropertyName("other")]
		Other
	}

	public class SwitchModel
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("room")]
		public string Room { get; set; }

		[JsonPropertyName("name")]
		public string Name { get; set; }

		[JsonPropertyName("type")]
		public SwitchTypes Type { get; set; }

		[JsonPropertyName("isOn")]
		public bool IsOn { get; set; }



		public override string ToString() => $"Switch Id={this.Id}, Room={this.Room}, Name={this.Name}, IsOn={this.IsOn}]";
	}
}
