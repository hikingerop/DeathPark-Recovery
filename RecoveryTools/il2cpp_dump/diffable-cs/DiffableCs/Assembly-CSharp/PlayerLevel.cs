//Type is in global namespace

[Token(Token = "0x20000EC")]
public class PlayerLevel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000418")]
	public LevelInfo level; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000419")]
	public PlayerStartPoint startPoint; //Field offset: 0x14

	[Address(RVA = "0xE37C44", Offset = "0xE37C44", Length = "0x2C")]
	[Token(Token = "0x6000483")]
	public PlayerLevel(LevelInfo level, PlayerStartPoint startPoint) { }

}

