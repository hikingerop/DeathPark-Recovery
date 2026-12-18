//Type is in global namespace

[Token(Token = "0x200019B")]
public class EndBadLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AF")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000156")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE589F0", Offset = "0xE589F0", Length = "0x8")]
		[Token(Token = "0x60007E9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE589F8", Offset = "0xE589F8", Length = "0x10C")]
	[Token(Token = "0x60007EA")]
	public EndBadLevel(LevelInfo level) { }

	[Address(RVA = "0xE589F0", Offset = "0xE589F0", Length = "0x8")]
	[Token(Token = "0x60007E9")]
	public virtual List<SceneInfo> get_Scenes() { }

}

