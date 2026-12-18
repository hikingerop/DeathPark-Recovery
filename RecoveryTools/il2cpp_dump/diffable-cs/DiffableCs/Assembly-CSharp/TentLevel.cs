//Type is in global namespace

[Token(Token = "0x20001A5")]
public class TentLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006C5")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x17000162")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE597D8", Offset = "0xE597D8", Length = "0x8")]
		[Token(Token = "0x6000803")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE593D0", Offset = "0xE593D0", Length = "0x10C")]
	[Token(Token = "0x6000804")]
	public TentLevel(LevelInfo level) { }

	[Address(RVA = "0xE597D8", Offset = "0xE597D8", Length = "0x8")]
	[Token(Token = "0x6000803")]
	public virtual List<SceneInfo> get_Scenes() { }

}

