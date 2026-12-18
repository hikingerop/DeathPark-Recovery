//Type is in global namespace

[Token(Token = "0x200019C")]
public class EndBonusJackLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B0")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000157")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE58B04", Offset = "0xE58B04", Length = "0x8")]
		[Token(Token = "0x60007EB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58B0C", Offset = "0xE58B0C", Length = "0x10C")]
	[Token(Token = "0x60007EC")]
	public EndBonusJackLevel(LevelInfo level) { }

	[Address(RVA = "0xE58B04", Offset = "0xE58B04", Length = "0x8")]
	[Token(Token = "0x60007EB")]
	public virtual List<SceneInfo> get_Scenes() { }

}

