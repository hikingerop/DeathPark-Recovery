namespace System.IO;

[Token(Token = "0x200064B")]
internal class CStreamWriter : StreamWriter
{
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400194A")]
	private TermInfoDriver driver; //Field offset: 0x70

	[Address(RVA = "0x1272BD8", Offset = "0x1272BD8", Length = "0x12C")]
	[Token(Token = "0x6002F98")]
	public CStreamWriter(Stream stream, Encoding encoding, bool leaveOpen) { }

	[Address(RVA = "0x1273234", Offset = "0x1273234", Length = "0x84")]
	[Token(Token = "0x6002F9C")]
	public void InternalWriteChar(char val) { }

	[Address(RVA = "0x127333C", Offset = "0x127333C", Length = "0x8C")]
	[Token(Token = "0x6002F9D")]
	public void InternalWriteChars(Char[] buffer, int n) { }

	[Address(RVA = "0x12732B8", Offset = "0x12732B8", Length = "0x84")]
	[Token(Token = "0x6002F9B")]
	public void InternalWriteString(string val) { }

	[Address(RVA = "0x1272D04", Offset = "0x1272D04", Length = "0x39C")]
	[Token(Token = "0x6002F99")]
	public virtual void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x12730A0", Offset = "0x12730A0", Length = "0x194")]
	[Token(Token = "0x6002F9A")]
	public virtual void Write(char val) { }

	[Address(RVA = "0x12733C8", Offset = "0x12733C8", Length = "0x24")]
	[Token(Token = "0x6002F9E")]
	public virtual void Write(Char[] val) { }

	[Address(RVA = "0x12733EC", Offset = "0x12733EC", Length = "0xCC")]
	[Token(Token = "0x6002F9F")]
	public virtual void Write(string val) { }

	[Address(RVA = "0x12734B8", Offset = "0x12734B8", Length = "0x44")]
	[Token(Token = "0x6002FA0")]
	public virtual void WriteLine(string val) { }

}

