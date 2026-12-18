namespace Mono.Net.Security;

[Token(Token = "0x2000046")]
internal class BufferOffsetSize
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000098")]
	public Byte[] Buffer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000099")]
	public int Offset; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400009A")]
	public int Size; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400009B")]
	public int TotalBytes; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400009C")]
	public bool Complete; //Field offset: 0x24

	[Token(Token = "0x17000018")]
	public int EndOffset
	{
		[Address(RVA = "0x142AD50", Offset = "0x142AD50", Length = "0xC")]
		[Token(Token = "0x60000AA")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000019")]
	public int Remaining
	{
		[Address(RVA = "0x142AD5C", Offset = "0x142AD5C", Length = "0x24")]
		[Token(Token = "0x60000AB")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x142AD80", Offset = "0x142AD80", Length = "0xF8")]
	[Token(Token = "0x60000AC")]
	public BufferOffsetSize(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142AD50", Offset = "0x142AD50", Length = "0xC")]
	[Token(Token = "0x60000AA")]
	public int get_EndOffset() { }

	[Address(RVA = "0x142AD5C", Offset = "0x142AD5C", Length = "0x24")]
	[Token(Token = "0x60000AB")]
	public int get_Remaining() { }

	[Address(RVA = "0x142AE78", Offset = "0x142AE78", Length = "0x94")]
	[Token(Token = "0x60000AD")]
	public virtual string ToString() { }

}

