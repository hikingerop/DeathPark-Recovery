//Type is in global namespace

[Token(Token = "0x200019D")]
public class EndEasyAfterGhostLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B1")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000158")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE58C18", Offset = "0xE58C18", Length = "0x8")]
		[Token(Token = "0x60007ED")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58C20", Offset = "0xE58C20", Length = "0x10C")]
	[Token(Token = "0x60007EE")]
	public EndEasyAfterGhostLevel(LevelInfo level) { }

	[Address(RVA = "0xE58C18", Offset = "0xE58C18", Length = "0x8")]
	[Token(Token = "0x60007ED")]
	public virtual List<SceneInfo> get_Scenes() { }

}

