//Type is in global namespace

[Token(Token = "0x200019A")]
public class BuildingLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AE")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000155")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE588B0", Offset = "0xE588B0", Length = "0x8")]
		[Token(Token = "0x60007E7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE588B8", Offset = "0xE588B8", Length = "0x10C")]
	[Token(Token = "0x60007E8")]
	public BuildingLevel(LevelInfo level) { }

	[Address(RVA = "0xE588B0", Offset = "0xE588B0", Length = "0x8")]
	[Token(Token = "0x60007E7")]
	public virtual List<SceneInfo> get_Scenes() { }

}

