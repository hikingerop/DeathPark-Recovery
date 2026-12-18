namespace System.Text;

[Token(Token = "0x200026D")]
public abstract class Decoder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AC0")]
	internal DecoderFallback _fallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AC1")]
	internal DecoderFallbackBuffer _fallbackBuffer; //Field offset: 0x18

	[Token(Token = "0x170001FE")]
	public DecoderFallback Fallback
	{
		[Address(RVA = "0x13167F4", Offset = "0x13167F4", Length = "0x8")]
		[Token(Token = "0x60014A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FF")]
	public DecoderFallbackBuffer FallbackBuffer
	{
		[Address(RVA = "0x1316110", Offset = "0x1316110", Length = "0x3C")]
		[Token(Token = "0x60014A4")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000200")]
	internal bool InternalHasFallbackBuffer
	{
		[Address(RVA = "0x13167FC", Offset = "0x13167FC", Length = "0x10")]
		[Token(Token = "0x60014A5")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x13167EC", Offset = "0x13167EC", Length = "0x8")]
	[Token(Token = "0x60014A2")]
	protected Decoder() { }

	[Address(RVA = "0x1316D88", Offset = "0x1316D88", Length = "0x2DC")]
	[Token(Token = "0x60014AE")]
	public override void Convert(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x1317064", Offset = "0x1317064", Length = "0x220")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014AF")]
	public override void Convert(Byte* bytes, int byteCount, Char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x13167F4", Offset = "0x13167F4", Length = "0x8")]
	[Token(Token = "0x60014A3")]
	public DecoderFallback get_Fallback() { }

	[Address(RVA = "0x1316110", Offset = "0x1316110", Length = "0x3C")]
	[Token(Token = "0x60014A4")]
	public DecoderFallbackBuffer get_FallbackBuffer() { }

	[Address(RVA = "0x13167FC", Offset = "0x13167FC", Length = "0x10")]
	[Token(Token = "0x60014A5")]
	internal bool get_InternalHasFallbackBuffer() { }

	[Token(Token = "0x60014A7")]
	public abstract int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x131692C", Offset = "0x131692C", Length = "0xC")]
	[Token(Token = "0x60014A8")]
	public override int GetCharCount(Byte[] bytes, int index, int count, bool flush) { }

	[Address(RVA = "0x1316938", Offset = "0x1316938", Length = "0x15C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014A9")]
	public override int GetCharCount(Byte* bytes, int count, bool flush) { }

	[Token(Token = "0x60014AA")]
	public abstract int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1316A94", Offset = "0x1316A94", Length = "0xC")]
	[Token(Token = "0x60014AB")]
	public override int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, bool flush) { }

	[Address(RVA = "0x1316AA0", Offset = "0x1316AA0", Length = "0x208")]
	[CLSCompliant(False)]
	[Token(Token = "0x60014AC")]
	public override int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, bool flush) { }

	[Address(RVA = "0x1316CA8", Offset = "0x1316CA8", Length = "0xE0")]
	[Token(Token = "0x60014AD")]
	public override int GetChars(ReadOnlySpan<Byte> bytes, Span<Char> chars, bool flush) { }

	[Address(RVA = "0x131680C", Offset = "0x131680C", Length = "0x120")]
	[Token(Token = "0x60014A6")]
	public override void Reset() { }

}

