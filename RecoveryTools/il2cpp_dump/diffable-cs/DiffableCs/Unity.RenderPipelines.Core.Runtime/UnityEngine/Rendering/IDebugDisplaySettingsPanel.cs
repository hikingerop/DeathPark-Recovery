namespace UnityEngine.Rendering;

[Token(Token = "0x20000CD")]
public interface IDebugDisplaySettingsPanel
{

	[Token(Token = "0x170000A0")]
	public Flags Flags
	{
		[Token(Token = "0x60006DD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700009E")]
	public string PanelName
	{
		[Token(Token = "0x60006DB")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700009F")]
	public Widget[] Widgets
	{
		[Token(Token = "0x60006DC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60006DD")]
	public Flags get_Flags() { }

	[Token(Token = "0x60006DB")]
	public string get_PanelName() { }

	[Token(Token = "0x60006DC")]
	public Widget[] get_Widgets() { }

}

