namespace UnityEngine.UIElements;

[Token(Token = "0x2000456")]
public class PanelTextSettings : TextSettings
{
	[Token(Token = "0x4000E56")]
	private static PanelTextSettings s_DefaultPanelTextSettings; //Field offset: 0x0

	[Token(Token = "0x1700089E")]
	internal static PanelTextSettings defaultPanelTextSettings
	{
		[Address(RVA = "0x1B94988", Offset = "0x1B94988", Length = "0x4C")]
		[Token(Token = "0x6002033")]
		internal get { } //Length: 76
	}

	[Address(RVA = "0x1B94A7C", Offset = "0x1B94A7C", Length = "0x8")]
	[Token(Token = "0x6002035")]
	public PanelTextSettings() { }

	[Address(RVA = "0x1B94988", Offset = "0x1B94988", Length = "0x4C")]
	[Token(Token = "0x6002033")]
	internal static PanelTextSettings get_defaultPanelTextSettings() { }

	[Address(RVA = "0x1B949D4", Offset = "0x1B949D4", Length = "0xA8")]
	[Token(Token = "0x6002034")]
	internal static void InitializeDefaultPanelTextSettingsIfNull() { }

}

