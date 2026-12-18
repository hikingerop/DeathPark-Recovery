//Type is in global namespace

[Token(Token = "0x20001A3")]
public class ParkLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006C2")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x1700015F")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE597B0", Offset = "0xE597B0", Length = "0x8")]
		[Token(Token = "0x60007FC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE592C4", Offset = "0xE592C4", Length = "0x10C")]
	[Token(Token = "0x60007FD")]
	public ParkLevel(LevelInfo level) { }

	[Address(RVA = "0xE597B0", Offset = "0xE597B0", Length = "0x8")]
	[Token(Token = "0x60007FC")]
	public virtual List<SceneInfo> get_Scenes() { }

}

