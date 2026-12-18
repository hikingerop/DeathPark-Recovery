//Type is in global namespace

[Token(Token = "0x2000199")]
public class BedroomLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AD")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000154")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE5873C", Offset = "0xE5873C", Length = "0x8")]
		[Token(Token = "0x60007E5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58744", Offset = "0xE58744", Length = "0x10C")]
	[Token(Token = "0x60007E6")]
	public BedroomLevel(LevelInfo level) { }

	[Address(RVA = "0xE5873C", Offset = "0xE5873C", Length = "0x8")]
	[Token(Token = "0x60007E5")]
	public virtual List<SceneInfo> get_Scenes() { }

}

