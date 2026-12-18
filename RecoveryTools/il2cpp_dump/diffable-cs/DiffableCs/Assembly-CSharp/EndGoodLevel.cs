//Type is in global namespace

[Token(Token = "0x200019E")]
public class EndGoodLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B2")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000159")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE58D2C", Offset = "0xE58D2C", Length = "0x8")]
		[Token(Token = "0x60007EF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58D34", Offset = "0xE58D34", Length = "0x10C")]
	[Token(Token = "0x60007F0")]
	public EndGoodLevel(LevelInfo level) { }

	[Address(RVA = "0xE58D2C", Offset = "0xE58D2C", Length = "0x8")]
	[Token(Token = "0x60007EF")]
	public virtual List<SceneInfo> get_Scenes() { }

}

