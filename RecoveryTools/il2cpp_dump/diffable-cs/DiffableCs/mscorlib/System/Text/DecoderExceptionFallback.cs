namespace System.Text;

[Token(Token = "0x2000270")]
public sealed class DecoderExceptionFallback : DecoderFallback
{

	[Token(Token = "0x17000204")]
	public virtual int MaxCharCount
	{
		[Address(RVA = "0x13177F8", Offset = "0x13177F8", Length = "0x8")]
		[Token(Token = "0x60014BF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1317794", Offset = "0x1317794", Length = "0x8")]
	[Token(Token = "0x60014BD")]
	public DecoderExceptionFallback() { }

	[Address(RVA = "0x131779C", Offset = "0x131779C", Length = "0x54")]
	[Token(Token = "0x60014BE")]
	public virtual DecoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x1317800", Offset = "0x1317800", Length = "0x5C")]
	[Token(Token = "0x60014C0")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x13177F8", Offset = "0x13177F8", Length = "0x8")]
	[Token(Token = "0x60014BF")]
	public virtual int get_MaxCharCount() { }

	[Address(RVA = "0x131785C", Offset = "0x131785C", Length = "0x8")]
	[Token(Token = "0x60014C1")]
	public virtual int GetHashCode() { }

}

