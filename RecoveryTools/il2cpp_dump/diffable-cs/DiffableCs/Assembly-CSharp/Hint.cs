//Type is in global namespace

[Token(Token = "0x2000155")]
public class Hint
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005B4")]
	public bool isDone; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005B5")]
	public HintInfo hintInfo; //Field offset: 0x18

	[Address(RVA = "0xE468E4", Offset = "0xE468E4", Length = "0x8")]
	[Token(Token = "0x600067C")]
	public Hint() { }

}

