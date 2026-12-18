namespace System.Text;

[Token(Token = "0x2000271")]
public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer
{

	[Token(Token = "0x17000205")]
	public virtual int Remaining
	{
		[Address(RVA = "0x1317A40", Offset = "0x1317A40", Length = "0x8")]
		[Token(Token = "0x60014C4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13177F0", Offset = "0x13177F0", Length = "0x8")]
	[Token(Token = "0x60014C6")]
	public DecoderExceptionFallbackBuffer() { }

	[Address(RVA = "0x1317864", Offset = "0x1317864", Length = "0x8")]
	[Token(Token = "0x60014C2")]
	public virtual bool Fallback(Byte[] bytesUnknown, int index) { }

	[Address(RVA = "0x1317A40", Offset = "0x1317A40", Length = "0x8")]
	[Token(Token = "0x60014C4")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x1317A38", Offset = "0x1317A38", Length = "0x8")]
	[Token(Token = "0x60014C3")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x131786C", Offset = "0x131786C", Length = "0x1CC")]
	[Token(Token = "0x60014C5")]
	private void Throw(Byte[] bytesUnknown, int index) { }

}

