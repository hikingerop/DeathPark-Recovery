namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x200063C")]
public class StringReader : TextReader
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40018F1")]
	private string _s; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40018F2")]
	private int _pos; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40018F3")]
	private int _length; //Field offset: 0x24

	[Address(RVA = "0x1268F68", Offset = "0x1268F68", Length = "0xC0")]
	[Token(Token = "0x6002EFD")]
	public StringReader(string s) { }

	[Address(RVA = "0x1269028", Offset = "0x1269028", Length = "0x10")]
	[Token(Token = "0x6002EFE")]
	public virtual void Close() { }

	[Address(RVA = "0x1269038", Offset = "0x1269038", Length = "0x8")]
	[Token(Token = "0x6002EFF")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1269040", Offset = "0x1269040", Length = "0x3C")]
	[Token(Token = "0x6002F00")]
	public virtual int Peek() { }

	[Address(RVA = "0x126907C", Offset = "0x126907C", Length = "0x44")]
	[Token(Token = "0x6002F01")]
	public virtual int Read() { }

	[Address(RVA = "0x12690C0", Offset = "0x12690C0", Length = "0x1A8")]
	[Token(Token = "0x6002F02")]
	public virtual int Read(out Char[] buffer, int index, int count) { }

	[Address(RVA = "0x12692A4", Offset = "0x12692A4", Length = "0x114")]
	[Token(Token = "0x6002F04")]
	public virtual string ReadLine() { }

	[Address(RVA = "0x1269268", Offset = "0x1269268", Length = "0x3C")]
	[Token(Token = "0x6002F03")]
	public virtual string ReadToEnd() { }

}

