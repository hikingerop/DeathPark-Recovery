namespace System.Xml;

[Token(Token = "0x20000CF")]
internal class SafeAsciiDecoder : Decoder
{

	[Address(RVA = "0x1658AE8", Offset = "0x1658AE8", Length = "0x8")]
	[Token(Token = "0x6000B15")]
	public SafeAsciiDecoder() { }

	[Address(RVA = "0x1658B68", Offset = "0x1658B68", Length = "0x8C")]
	[Token(Token = "0x6000B18")]
	public virtual void Convert(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x1658AF0", Offset = "0x1658AF0", Length = "0x8")]
	[Token(Token = "0x6000B16")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1658AF8", Offset = "0x1658AF8", Length = "0x70")]
	[Token(Token = "0x6000B17")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

}

