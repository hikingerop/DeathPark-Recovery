//Type is in global namespace

[Token(Token = "0x20000C0")]
public class LeverEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000330")]
	public LeverType LeverType; //Field offset: 0x10

	[Address(RVA = "0xE2F670", Offset = "0xE2F670", Length = "0x6C")]
	[Token(Token = "0x6000394")]
	public LeverEventArgs(LeverType leverType) { }

}

