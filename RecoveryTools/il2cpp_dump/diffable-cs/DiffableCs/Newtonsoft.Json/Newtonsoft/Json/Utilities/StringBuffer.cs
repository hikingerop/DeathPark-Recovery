namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200008F")]
internal struct StringBuffer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000243")]
	private Char[] _buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000244")]
	private int _position; //Field offset: 0x8

	[Token(Token = "0x1700008C")]
	public Char[] InternalBuffer
	{
		[Address(RVA = "0x134A540", Offset = "0x134A540", Length = "0x8")]
		[Token(Token = "0x60003AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008B")]
	public bool IsEmpty
	{
		[Address(RVA = "0x134A340", Offset = "0x134A340", Length = "0x10")]
		[Token(Token = "0x60003A6")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700008A")]
	public int Position
	{
		[Address(RVA = "0x134A330", Offset = "0x134A330", Length = "0x8")]
		[Token(Token = "0x60003A4")]
		 get { } //Length: 8
		[Address(RVA = "0x134A338", Offset = "0x134A338", Length = "0x8")]
		[Token(Token = "0x60003A5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x134A350", Offset = "0x134A350", Length = "0x24")]
	[Token(Token = "0x60003A7")]
	public StringBuffer(IArrayPool<Char> bufferPool, int initalSize) { }

	[Address(RVA = "0x134A374", Offset = "0x134A374", Length = "0xC")]
	[NullableContext(1)]
	[Token(Token = "0x60003A8")]
	private StringBuffer(Char[] buffer) { }

	[Address(RVA = "0x134A380", Offset = "0x134A380", Length = "0x78")]
	[Token(Token = "0x60003A9")]
	public void Append(IArrayPool<Char> bufferPool, char value) { }

	[Address(RVA = "0x134A45C", Offset = "0x134A45C", Length = "0x80")]
	[NullableContext(1)]
	[Token(Token = "0x60003AA")]
	public void Append(IArrayPool<Char> bufferPool, Char[] buffer, int startIndex, int count) { }

	[Address(RVA = "0x134A4DC", Offset = "0x134A4DC", Length = "0x2C")]
	[Token(Token = "0x60003AB")]
	public void Clear(IArrayPool<Char> bufferPool) { }

	[Address(RVA = "0x134A3F8", Offset = "0x134A3F8", Length = "0x64")]
	[Token(Token = "0x60003AC")]
	private void EnsureSize(IArrayPool<Char> bufferPool, int appendLength) { }

	[Address(RVA = "0x134A540", Offset = "0x134A540", Length = "0x8")]
	[Token(Token = "0x60003AF")]
	public Char[] get_InternalBuffer() { }

	[Address(RVA = "0x134A340", Offset = "0x134A340", Length = "0x10")]
	[Token(Token = "0x60003A6")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x134A330", Offset = "0x134A330", Length = "0x8")]
	[Token(Token = "0x60003A4")]
	public int get_Position() { }

	[Address(RVA = "0x134A338", Offset = "0x134A338", Length = "0x8")]
	[Token(Token = "0x60003A5")]
	public void set_Position(int value) { }

	[Address(RVA = "0x134A508", Offset = "0x134A508", Length = "0x1C")]
	[NullableContext(1)]
	[Token(Token = "0x60003AD")]
	public virtual string ToString() { }

	[Address(RVA = "0x134A524", Offset = "0x134A524", Length = "0x1C")]
	[NullableContext(1)]
	[Token(Token = "0x60003AE")]
	public string ToString(int start, int length) { }

}

