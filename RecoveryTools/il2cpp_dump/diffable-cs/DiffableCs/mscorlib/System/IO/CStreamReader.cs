namespace System.IO;

[Token(Token = "0x200064A")]
internal class CStreamReader : StreamReader
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001949")]
	private TermInfoDriver driver; //Field offset: 0x60

	[Address(RVA = "0x1272698", Offset = "0x1272698", Length = "0x118")]
	[Token(Token = "0x6002F92")]
	public CStreamReader(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x12727B0", Offset = "0x12727B0", Length = "0x88")]
	[Token(Token = "0x6002F93")]
	public virtual int Peek() { }

	[Address(RVA = "0x1272838", Offset = "0x1272838", Length = "0xD0")]
	[Token(Token = "0x6002F94")]
	public virtual int Read() { }

	[Address(RVA = "0x1272908", Offset = "0x1272908", Length = "0x1A0")]
	[Token(Token = "0x6002F95")]
	public virtual int Read(out Char[] dest, int index, int count) { }

	[Address(RVA = "0x1272AA8", Offset = "0x1272AA8", Length = "0x98")]
	[Token(Token = "0x6002F96")]
	public virtual string ReadLine() { }

	[Address(RVA = "0x1272B40", Offset = "0x1272B40", Length = "0x98")]
	[Token(Token = "0x6002F97")]
	public virtual string ReadToEnd() { }

}

