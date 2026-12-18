namespace System.Text;

[Token(Token = "0x200026E")]
internal sealed class InternalDecoderBestFitFallback : DecoderFallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AC2")]
	internal Encoding _encoding; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AC3")]
	internal Char[] _arrayBestFit; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AC4")]
	internal char _cReplacement; //Field offset: 0x20

	[Token(Token = "0x17000201")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x131743C", Offset = "0x131743C", Length = "0x8")]
		[Token(Token = "0x60014B2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1317284", Offset = "0x1317284", Length = "0x30")]
	[Token(Token = "0x60014B0")]
	internal InternalDecoderBestFitFallback(Encoding encoding) { }

	[Address(RVA = "0x13172BC", Offset = "0x13172BC", Length = "0x58")]
	[Token(Token = "0x60014B1")]
	public virtual DecoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x1317444", Offset = "0x1317444", Length = "0xA4")]
	[Token(Token = "0x60014B3")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x131743C", Offset = "0x131743C", Length = "0x8")]
	[Token(Token = "0x60014B2")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x13174E8", Offset = "0x13174E8", Length = "0x20")]
	[Token(Token = "0x60014B4")]
	public virtual int GetHashCode() { }

}

