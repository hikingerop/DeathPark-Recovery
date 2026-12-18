namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x200063D")]
public class StringWriter : TextWriter
{
	[Token(Token = "0x40018F4")]
	private static UnicodeEncoding m_encoding; //Field offset: 0x0
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40018F5")]
	private StringBuilder _sb; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40018F6")]
	private bool _isOpen; //Field offset: 0x38

	[Token(Token = "0x17000779")]
	public virtual Encoding Encoding
	{
		[Address(RVA = "0x1269620", Offset = "0x1269620", Length = "0xA4")]
		[Token(Token = "0x6002F0B")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x12693B8", Offset = "0x12693B8", Length = "0x94")]
	[Token(Token = "0x6002F05")]
	public StringWriter() { }

	[Address(RVA = "0x126952C", Offset = "0x126952C", Length = "0x6C")]
	[Token(Token = "0x6002F06")]
	public StringWriter(IFormatProvider formatProvider) { }

	[Address(RVA = "0x1269598", Offset = "0x1269598", Length = "0x70")]
	[Token(Token = "0x6002F07")]
	public StringWriter(StringBuilder sb) { }

	[Address(RVA = "0x126944C", Offset = "0x126944C", Length = "0xE0")]
	[Token(Token = "0x6002F08")]
	public StringWriter(StringBuilder sb, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1269608", Offset = "0x1269608", Length = "0x10")]
	[Token(Token = "0x6002F09")]
	public virtual void Close() { }

	[Address(RVA = "0x1269618", Offset = "0x1269618", Length = "0x8")]
	[Token(Token = "0x6002F0A")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1269620", Offset = "0x1269620", Length = "0xA4")]
	[Token(Token = "0x6002F0B")]
	public virtual Encoding get_Encoding() { }

	[Address(RVA = "0x1269894", Offset = "0x1269894", Length = "0x1C")]
	[Token(Token = "0x6002F0F")]
	public virtual string ToString() { }

	[Address(RVA = "0x12696C4", Offset = "0x12696C4", Length = "0x28")]
	[Token(Token = "0x6002F0C")]
	public virtual void Write(char value) { }

	[Address(RVA = "0x12696EC", Offset = "0x12696EC", Length = "0x174")]
	[Token(Token = "0x6002F0D")]
	public virtual void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1269860", Offset = "0x1269860", Length = "0x34")]
	[Token(Token = "0x6002F0E")]
	public virtual void Write(string value) { }

}

