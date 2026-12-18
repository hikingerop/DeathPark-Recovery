namespace System.Xml;

[Token(Token = "0x2000019")]
internal class BitStack
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CA")]
	private UInt32[] bitStack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000CB")]
	private int stackPos; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000CC")]
	private uint curr; //Field offset: 0x1C

	[Address(RVA = "0x153F864", Offset = "0x153F864", Length = "0x20")]
	[Token(Token = "0x60000D8")]
	public BitStack() { }

	[Address(RVA = "0x153FA08", Offset = "0x153FA08", Length = "0xC")]
	[Token(Token = "0x60000DB")]
	public bool PeekBit() { }

	[Address(RVA = "0x153F99C", Offset = "0x153F99C", Length = "0x28")]
	[Token(Token = "0x60000DA")]
	public bool PopBit() { }

	[Address(RVA = "0x153F9C4", Offset = "0x153F9C4", Length = "0x44")]
	[Token(Token = "0x60000DD")]
	private void PopCurr() { }

	[Address(RVA = "0x153F884", Offset = "0x153F884", Length = "0x38")]
	[Token(Token = "0x60000D9")]
	public void PushBit(bool bit) { }

	[Address(RVA = "0x153F8BC", Offset = "0x153F8BC", Length = "0xE0")]
	[Token(Token = "0x60000DC")]
	private void PushCurr() { }

}

