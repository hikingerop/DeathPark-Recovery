namespace System.Text;

[Token(Token = "0x200027D")]
public sealed class EncoderFallbackException : ArgumentException
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000AE1")]
	private char _charUnknown; //Field offset: 0x98
	[FieldOffset(Offset = "0x9A")]
	[Token(Token = "0x4000AE2")]
	private char _charUnknownHigh; //Field offset: 0x9A
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000AE3")]
	private char _charUnknownLow; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000AE4")]
	private int _index; //Field offset: 0xA0

	[Address(RVA = "0x131A578", Offset = "0x131A578", Length = "0x5C")]
	[Token(Token = "0x6001519")]
	public EncoderFallbackException() { }

	[Address(RVA = "0x131A180", Offset = "0x131A180", Length = "0x30")]
	[Token(Token = "0x600151A")]
	internal EncoderFallbackException(string message, char charUnknown, int index) { }

	[Address(RVA = "0x131A3C4", Offset = "0x131A3C4", Length = "0x19C")]
	[Token(Token = "0x600151B")]
	internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index) { }

	[Address(RVA = "0x131A5D4", Offset = "0x131A5D4", Length = "0x8")]
	[Token(Token = "0x600151C")]
	private EncoderFallbackException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

