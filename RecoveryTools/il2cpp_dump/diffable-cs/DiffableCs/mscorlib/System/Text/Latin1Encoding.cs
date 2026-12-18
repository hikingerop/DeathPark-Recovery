namespace System.Text;

[Token(Token = "0x2000285")]
internal class Latin1Encoding : EncodingNLS, ISerializable
{
	[Token(Token = "0x4000AF9")]
	internal static readonly Latin1Encoding s_default; //Field offset: 0x0
	[Token(Token = "0x4000AFA")]
	private static readonly Char[] arrayCharBestFit; //Field offset: 0x8

	[Address(RVA = "0x114D1C4", Offset = "0x114D1C4", Length = "0xB8")]
	[Token(Token = "0x6001569")]
	private static Latin1Encoding() { }

	[Address(RVA = "0x114C850", Offset = "0x114C850", Length = "0xC")]
	[Token(Token = "0x600155F")]
	public Latin1Encoding() { }

	[Address(RVA = "0x114C85C", Offset = "0x114C85C", Length = "0x4C")]
	[Token(Token = "0x6001560")]
	internal Latin1Encoding(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x114D16C", Offset = "0x114D16C", Length = "0x58")]
	[Token(Token = "0x6001568")]
	internal virtual Char[] GetBestFitUnicodeToBytesData() { }

	[Address(RVA = "0x114C990", Offset = "0x114C990", Length = "0x1FC")]
	[Token(Token = "0x6001562")]
	internal virtual int GetByteCount(Char* chars, int charCount, EncoderNLS encoder) { }

	[Address(RVA = "0x114CB8C", Offset = "0x114CB8C", Length = "0x35C")]
	[Token(Token = "0x6001563")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS encoder) { }

	[Address(RVA = "0x114CEE8", Offset = "0x114CEE8", Length = "0x8")]
	[Token(Token = "0x6001564")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS decoder) { }

	[Address(RVA = "0x114CEF0", Offset = "0x114CEF0", Length = "0x84")]
	[Token(Token = "0x6001565")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS decoder) { }

	[Address(RVA = "0x114CF74", Offset = "0x114CF74", Length = "0xFC")]
	[Token(Token = "0x6001566")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x114D070", Offset = "0x114D070", Length = "0xFC")]
	[Token(Token = "0x6001567")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x114C8A8", Offset = "0x114C8A8", Length = "0xE8")]
	[Token(Token = "0x6001561")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

