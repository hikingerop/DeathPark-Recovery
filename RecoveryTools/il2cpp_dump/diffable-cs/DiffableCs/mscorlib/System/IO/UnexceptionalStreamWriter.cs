namespace System.IO;

[Token(Token = "0x2000649")]
internal class UnexceptionalStreamWriter : StreamWriter
{

	[Address(RVA = "0x127238C", Offset = "0x127238C", Length = "0x78")]
	[Token(Token = "0x6002F8C")]
	public UnexceptionalStreamWriter(Stream stream, Encoding encoding) { }

	[Address(RVA = "0x1272404", Offset = "0x1272404", Length = "0x84")]
	[Token(Token = "0x6002F8D")]
	public virtual void Flush() { }

	[Address(RVA = "0x1272488", Offset = "0x1272488", Length = "0x84")]
	[Token(Token = "0x6002F8E")]
	public virtual void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x127250C", Offset = "0x127250C", Length = "0x84")]
	[Token(Token = "0x6002F8F")]
	public virtual void Write(char value) { }

	[Address(RVA = "0x1272590", Offset = "0x1272590", Length = "0x84")]
	[Token(Token = "0x6002F90")]
	public virtual void Write(Char[] value) { }

	[Address(RVA = "0x1272614", Offset = "0x1272614", Length = "0x84")]
	[Token(Token = "0x6002F91")]
	public virtual void Write(string value) { }

}

