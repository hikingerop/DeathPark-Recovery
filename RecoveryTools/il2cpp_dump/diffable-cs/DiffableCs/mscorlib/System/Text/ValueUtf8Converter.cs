namespace System.Text;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x2000297")]
internal struct ValueUtf8Converter
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B2F")]
	private Byte[] _arrayToReturnToPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B30")]
	private Span<Byte> _bytes; //Field offset: 0x8

	[Address(RVA = "0x115CD2C", Offset = "0x115CD2C", Length = "0xC")]
	[Token(Token = "0x6001650")]
	public ValueUtf8Converter(Span<Byte> initialBuffer) { }

	[Address(RVA = "0x115CD38", Offset = "0x115CD38", Length = "0x240")]
	[Token(Token = "0x6001651")]
	public Span<Byte> ConvertAndTerminateString(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x115D01C", Offset = "0x115D01C", Length = "0x104")]
	[Token(Token = "0x6001652")]
	public void Dispose() { }

}

