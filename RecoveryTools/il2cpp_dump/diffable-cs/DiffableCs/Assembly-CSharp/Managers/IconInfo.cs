namespace Managers;

[Token(Token = "0x20002D8")]
public class IconInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BD8")]
	public Sprite sprite; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BD9")]
	public GameLink game; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BDA")]
	public string location; //Field offset: 0x20

	[Token(Token = "0x170002E7")]
	public string Link
	{
		[Address(RVA = "0xEA7F10", Offset = "0xEA7F10", Length = "0xEC")]
		[Token(Token = "0x6000FCD")]
		 get { } //Length: 236
	}

	[Address(RVA = "0xEA7FFC", Offset = "0xEA7FFC", Length = "0x8")]
	[Token(Token = "0x6000FCE")]
	public IconInfo() { }

	[Address(RVA = "0xEA7F10", Offset = "0xEA7F10", Length = "0xEC")]
	[Token(Token = "0x6000FCD")]
	public string get_Link() { }

}

