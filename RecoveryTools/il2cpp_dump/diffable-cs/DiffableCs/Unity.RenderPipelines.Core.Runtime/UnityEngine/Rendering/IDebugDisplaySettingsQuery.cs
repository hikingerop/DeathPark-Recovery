namespace UnityEngine.Rendering;

[Token(Token = "0x20000CF")]
public interface IDebugDisplaySettingsQuery
{

	[Token(Token = "0x170000A1")]
	public bool AreAnySettingsActive
	{
		[Token(Token = "0x60006DE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A3")]
	public bool IsLightingActive
	{
		[Address(RVA = "0x18F9078", Offset = "0x18F9078", Length = "0x8")]
		[Token(Token = "0x60006E0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A2")]
	public bool IsPostProcessingAllowed
	{
		[Address(RVA = "0x18F9070", Offset = "0x18F9070", Length = "0x8")]
		[Token(Token = "0x60006DF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x60006DE")]
	public bool get_AreAnySettingsActive() { }

	[Address(RVA = "0x18F9078", Offset = "0x18F9078", Length = "0x8")]
	[Token(Token = "0x60006E0")]
	public bool get_IsLightingActive() { }

	[Address(RVA = "0x18F9070", Offset = "0x18F9070", Length = "0x8")]
	[Token(Token = "0x60006DF")]
	public bool get_IsPostProcessingAllowed() { }

	[Address(RVA = "0x18F9080", Offset = "0x18F9080", Length = "0x8")]
	[Token(Token = "0x60006E1")]
	public bool TryGetScreenClearColor(ref Color color) { }

}

