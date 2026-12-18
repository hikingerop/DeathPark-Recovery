//Type is in global namespace

[Token(Token = "0x200019F")]
public class EndMediumLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B3")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x1700015A")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE58E40", Offset = "0xE58E40", Length = "0x8")]
		[Token(Token = "0x60007F1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58E48", Offset = "0xE58E48", Length = "0x10C")]
	[Token(Token = "0x60007F2")]
	public EndMediumLevel(LevelInfo level) { }

	[Address(RVA = "0xE58E40", Offset = "0xE58E40", Length = "0x8")]
	[Token(Token = "0x60007F1")]
	public virtual List<SceneInfo> get_Scenes() { }

}

