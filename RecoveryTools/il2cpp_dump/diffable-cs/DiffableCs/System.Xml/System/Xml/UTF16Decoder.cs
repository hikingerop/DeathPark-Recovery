namespace System.Xml;

[Token(Token = "0x20000CE")]
internal class UTF16Decoder : Decoder
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400056F")]
	private bool bigEndian; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000570")]
	private int lastByte; //Field offset: 0x24

	[Address(RVA = "0x1658684", Offset = "0x1658684", Length = "0x30")]
	[Token(Token = "0x6000B10")]
	public UTF16Decoder(bool bigEndian) { }

	[Address(RVA = "0x1658918", Offset = "0x1658918", Length = "0x1D0")]
	[Token(Token = "0x6000B14")]
	public virtual void Convert(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x16586B4", Offset = "0x16586B4", Length = "0x10")]
	[Token(Token = "0x6000B11")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x16586C4", Offset = "0x16586C4", Length = "0xDC")]
	[Token(Token = "0x6000B12")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count, bool flush) { }

	[Address(RVA = "0x16587A0", Offset = "0x16587A0", Length = "0x178")]
	[Token(Token = "0x6000B13")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

}

