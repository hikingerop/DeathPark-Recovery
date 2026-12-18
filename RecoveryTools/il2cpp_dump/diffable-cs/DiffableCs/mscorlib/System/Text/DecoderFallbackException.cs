namespace System.Text;

[Token(Token = "0x2000272")]
public sealed class DecoderFallbackException : ArgumentException
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000ACA")]
	private Byte[] _bytesUnknown; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000ACB")]
	private int _index; //Field offset: 0xA0

	[Address(RVA = "0x1317A78", Offset = "0x1317A78", Length = "0x5C")]
	[Token(Token = "0x60014C7")]
	public DecoderFallbackException() { }

	[Address(RVA = "0x1317A48", Offset = "0x1317A48", Length = "0x30")]
	[Token(Token = "0x60014C8")]
	public DecoderFallbackException(string message, Byte[] bytesUnknown, int index) { }

	[Address(RVA = "0x1317AD4", Offset = "0x1317AD4", Length = "0x8")]
	[Token(Token = "0x60014C9")]
	private DecoderFallbackException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

