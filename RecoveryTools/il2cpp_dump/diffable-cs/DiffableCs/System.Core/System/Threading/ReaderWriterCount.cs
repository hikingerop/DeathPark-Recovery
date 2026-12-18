namespace System.Threading;

[Token(Token = "0x200028C")]
internal class ReaderWriterCount
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004AB")]
	public long lockID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004AC")]
	public int readercount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004AD")]
	public int writercount; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004AE")]
	public int upgradecount; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AF")]
	public ReaderWriterCount next; //Field offset: 0x28

	[Address(RVA = "0x1421F84", Offset = "0x1421F84", Length = "0x8")]
	[Token(Token = "0x6000CE9")]
	public ReaderWriterCount() { }

}

