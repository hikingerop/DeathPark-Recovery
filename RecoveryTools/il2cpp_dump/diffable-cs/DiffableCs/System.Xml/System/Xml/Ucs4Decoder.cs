namespace System.Xml;

[Token(Token = "0x20000D5")]
internal abstract class Ucs4Decoder : Decoder
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000572")]
	internal Byte[] lastBytes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000573")]
	internal int lastBytesCount; //Field offset: 0x28

	[Address(RVA = "0x16596EC", Offset = "0x16596EC", Length = "0x5C")]
	[Token(Token = "0x6000B3A")]
	protected Ucs4Decoder() { }

	[Address(RVA = "0x1659460", Offset = "0x1659460", Length = "0x234")]
	[Token(Token = "0x6000B38")]
	public virtual void Convert(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x1659294", Offset = "0x1659294", Length = "0x1C")]
	[Token(Token = "0x6000B35")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x16592B0", Offset = "0x16592B0", Length = "0x1B0")]
	[Token(Token = "0x6000B37")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Token(Token = "0x6000B36")]
	internal abstract int GetFullChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1659694", Offset = "0x1659694", Length = "0x58")]
	[Token(Token = "0x6000B39")]
	internal void Ucs4ToUTF16(uint code, Char[] chars, int charIndex) { }

}

