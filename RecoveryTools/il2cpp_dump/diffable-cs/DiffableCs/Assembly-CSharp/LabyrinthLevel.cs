//Type is in global namespace

[Token(Token = "0x20001A0")]
public class LabyrinthLevel : LevelBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B4")]
	private List<SceneInfo> _info; //Field offset: 0x18

	[Token(Token = "0x1700015B")]
	public virtual List<SceneInfo> Scenes
	{
		[Address(RVA = "0xE58F54", Offset = "0xE58F54", Length = "0x8")]
		[Token(Token = "0x60007F3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE58F5C", Offset = "0xE58F5C", Length = "0x10C")]
	[Token(Token = "0x60007F4")]
	public LabyrinthLevel(LevelInfo level) { }

	[Address(RVA = "0xE58F54", Offset = "0xE58F54", Length = "0x8")]
	[Token(Token = "0x60007F3")]
	public virtual List<SceneInfo> get_Scenes() { }

}

