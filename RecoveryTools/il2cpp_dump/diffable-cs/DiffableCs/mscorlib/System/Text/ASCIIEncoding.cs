namespace System.Text;

[Token(Token = "0x200026B")]
public class ASCIIEncoding : Encoding
{
	[Token(Token = "0x200026C")]
	public sealed class ASCIIEncodingSealed : ASCIIEncoding
	{

		[Address(RVA = "0x1316790", Offset = "0x1316790", Length = "0x5C")]
		[Token(Token = "0x60014A1")]
		public ASCIIEncodingSealed() { }

	}

	[Token(Token = "0x4000ABF")]
	internal static readonly ASCIIEncodingSealed s_default; //Field offset: 0x0

	[Address(RVA = "0x1316724", Offset = "0x1316724", Length = "0x6C")]
	[Token(Token = "0x60014A0")]
	private static ASCIIEncoding() { }

	[Address(RVA = "0x13146A8", Offset = "0x13146A8", Length = "0xC")]
	[Token(Token = "0x600148B")]
	public ASCIIEncoding() { }

	[Address(RVA = "0x13147FC", Offset = "0x13147FC", Length = "0x188")]
	[Token(Token = "0x600148D")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x1314984", Offset = "0x1314984", Length = "0x8C")]
	[Token(Token = "0x600148E")]
	public virtual int GetByteCount(string chars) { }

	[Address(RVA = "0x1314A10", Offset = "0x1314A10", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x600148F")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x13157F0", Offset = "0x13157F0", Length = "0x2F8")]
	[Token(Token = "0x6001498")]
	internal virtual int GetByteCount(Char* chars, int charCount, EncoderNLS encoder) { }

	[Address(RVA = "0x1314AE0", Offset = "0x1314AE0", Length = "0x248")]
	[Token(Token = "0x6001490")]
	public virtual int GetBytes(string chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x1314D28", Offset = "0x1314D28", Length = "0x274")]
	[Token(Token = "0x6001491")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x1314F9C", Offset = "0x1314F9C", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001492")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x1315B7C", Offset = "0x1315B7C", Length = "0x444")]
	[Token(Token = "0x6001499")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS encoder) { }

	[Address(RVA = "0x1315094", Offset = "0x1315094", Length = "0x188")]
	[Token(Token = "0x6001493")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x131521C", Offset = "0x131521C", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001494")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x1315FC0", Offset = "0x1315FC0", Length = "0x150")]
	[Token(Token = "0x600149A")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS decoder) { }

	[Address(RVA = "0x1316154", Offset = "0x1316154", Length = "0x290")]
	[Token(Token = "0x600149B")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS decoder) { }

	[Address(RVA = "0x1315564", Offset = "0x1315564", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001496")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x13152EC", Offset = "0x13152EC", Length = "0x278")]
	[Token(Token = "0x6001495")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x13165EC", Offset = "0x13165EC", Length = "0x58")]
	[Token(Token = "0x600149E")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x1316688", Offset = "0x1316688", Length = "0x58")]
	[Token(Token = "0x600149F")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x13163F4", Offset = "0x13163F4", Length = "0xFC")]
	[Token(Token = "0x600149C")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x13164F0", Offset = "0x13164F0", Length = "0xFC")]
	[Token(Token = "0x600149D")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x131565C", Offset = "0x131565C", Length = "0x194")]
	[Token(Token = "0x6001497")]
	public virtual string GetString(Byte[] bytes, int byteIndex, int byteCount) { }

	[Address(RVA = "0x13146B4", Offset = "0x13146B4", Length = "0x20")]
	[Token(Token = "0x600148C")]
	internal virtual void SetDefaultFallbacks() { }

}

