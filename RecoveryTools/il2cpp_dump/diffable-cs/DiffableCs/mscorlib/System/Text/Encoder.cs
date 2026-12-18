namespace System.Text;

[Token(Token = "0x2000278")]
public abstract class Encoder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD8")]
	internal EncoderFallback _fallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AD9")]
	internal EncoderFallbackBuffer _fallbackBuffer; //Field offset: 0x18

	[Token(Token = "0x1700020F")]
	public EncoderFallback Fallback
	{
		[Address(RVA = "0x131906C", Offset = "0x131906C", Length = "0x8")]
		[Token(Token = "0x60014F6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000210")]
	public EncoderFallbackBuffer FallbackBuffer
	{
		[Address(RVA = "0x1315AF8", Offset = "0x1315AF8", Length = "0x3C")]
		[Token(Token = "0x60014F7")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000211")]
	internal bool InternalHasFallbackBuffer
	{
		[Address(RVA = "0x1315AE8", Offset = "0x1315AE8", Length = "0x10")]
		[Token(Token = "0x60014F8")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x1319064", Offset = "0x1319064", Length = "0x8")]
	[Token(Token = "0x60014F5")]
	protected Encoder() { }

	[Address(RVA = "0x13194B8", Offset = "0x13194B8", Length = "0x2DC")]
	[Token(Token = "0x60014FE")]
	public override void Convert(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[Address(RVA = "0x1319794", Offset = "0x1319794", Length = "0x220")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014FF")]
	public override void Convert(Char* chars, int charCount, Byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[Address(RVA = "0x131906C", Offset = "0x131906C", Length = "0x8")]
	[Token(Token = "0x60014F6")]
	public EncoderFallback get_Fallback() { }

	[Address(RVA = "0x1315AF8", Offset = "0x1315AF8", Length = "0x3C")]
	[Token(Token = "0x60014F7")]
	public EncoderFallbackBuffer get_FallbackBuffer() { }

	[Address(RVA = "0x1315AE8", Offset = "0x1315AE8", Length = "0x10")]
	[Token(Token = "0x60014F8")]
	internal bool get_InternalHasFallbackBuffer() { }

	[Token(Token = "0x60014FA")]
	public abstract int GetByteCount(Char[] chars, int index, int count, bool flush) { }

	[Address(RVA = "0x1319158", Offset = "0x1319158", Length = "0x15C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014FB")]
	public override int GetByteCount(Char* chars, int count, bool flush) { }

	[Token(Token = "0x60014FC")]
	public abstract int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex, bool flush) { }

	[Address(RVA = "0x13192B4", Offset = "0x13192B4", Length = "0x204")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014FD")]
	public override int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, bool flush) { }

	[Address(RVA = "0x1319074", Offset = "0x1319074", Length = "0xE4")]
	[Token(Token = "0x60014F9")]
	public override void Reset() { }

}

