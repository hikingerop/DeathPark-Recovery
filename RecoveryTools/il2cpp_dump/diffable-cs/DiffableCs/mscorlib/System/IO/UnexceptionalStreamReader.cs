namespace System.IO;

[Token(Token = "0x2000648")]
internal class UnexceptionalStreamReader : StreamReader
{
	[Token(Token = "0x4001947")]
	private static Boolean[] newline; //Field offset: 0x0
	[Token(Token = "0x4001948")]
	private static char newlineChar; //Field offset: 0x8

	[Address(RVA = "0x1271C40", Offset = "0x1271C40", Length = "0xA0")]
	[Token(Token = "0x6002F84")]
	private static UnexceptionalStreamReader() { }

	[Address(RVA = "0x1271CE0", Offset = "0x1271CE0", Length = "0x70")]
	[Token(Token = "0x6002F85")]
	public UnexceptionalStreamReader(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x12720E4", Offset = "0x12720E4", Length = "0x198")]
	[Token(Token = "0x6002F89")]
	private bool CheckEOL(char current) { }

	[Address(RVA = "0x1271D50", Offset = "0x1271D50", Length = "0x88")]
	[Token(Token = "0x6002F86")]
	public virtual int Peek() { }

	[Address(RVA = "0x1271DD8", Offset = "0x1271DD8", Length = "0x88")]
	[Token(Token = "0x6002F87")]
	public virtual int Read() { }

	[Address(RVA = "0x1271E60", Offset = "0x1271E60", Length = "0x284")]
	[Token(Token = "0x6002F88")]
	public virtual int Read(out Char[] dest_buffer, int index, int count) { }

	[Address(RVA = "0x127227C", Offset = "0x127227C", Length = "0x88")]
	[Token(Token = "0x6002F8A")]
	public virtual string ReadLine() { }

	[Address(RVA = "0x1272304", Offset = "0x1272304", Length = "0x88")]
	[Token(Token = "0x6002F8B")]
	public virtual string ReadToEnd() { }

}

