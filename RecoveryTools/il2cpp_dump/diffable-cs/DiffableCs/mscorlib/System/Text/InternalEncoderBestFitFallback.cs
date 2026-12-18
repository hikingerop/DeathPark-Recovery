namespace System.Text;

[Token(Token = "0x2000279")]
internal class InternalEncoderBestFitFallback : EncoderFallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ADA")]
	internal Encoding _encoding; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ADB")]
	internal Char[] _arrayBestFit; //Field offset: 0x18

	[Token(Token = "0x17000212")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x1319B64", Offset = "0x1319B64", Length = "0x8")]
		[Token(Token = "0x6001502")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13199B4", Offset = "0x13199B4", Length = "0x28")]
	[Token(Token = "0x6001500")]
	internal InternalEncoderBestFitFallback(Encoding encoding) { }

	[Address(RVA = "0x13199E4", Offset = "0x13199E4", Length = "0x58")]
	[Token(Token = "0x6001501")]
	public virtual EncoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x1319B6C", Offset = "0x1319B6C", Length = "0xC0")]
	[Token(Token = "0x6001503")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1319B64", Offset = "0x1319B64", Length = "0x8")]
	[Token(Token = "0x6001502")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x1319C2C", Offset = "0x1319C2C", Length = "0x20")]
	[Token(Token = "0x6001504")]
	public virtual int GetHashCode() { }

}

