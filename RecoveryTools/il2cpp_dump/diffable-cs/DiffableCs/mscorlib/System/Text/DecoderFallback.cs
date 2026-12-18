namespace System.Text;

[Token(Token = "0x2000273")]
public abstract class DecoderFallback
{
	[Token(Token = "0x4000ACC")]
	private static DecoderFallback s_replacementFallback; //Field offset: 0x0
	[Token(Token = "0x4000ACD")]
	private static DecoderFallback s_exceptionFallback; //Field offset: 0x8

	[Token(Token = "0x17000207")]
	public static DecoderFallback ExceptionFallback
	{
		[Address(RVA = "0x1317B24", Offset = "0x1317B24", Length = "0x9C")]
		[Token(Token = "0x60014CB")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000208")]
	public abstract int MaxCharCount
	{
		[Token(Token = "0x60014CD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000206")]
	public static DecoderFallback ReplacementFallback
	{
		[Address(RVA = "0x1314768", Offset = "0x1314768", Length = "0x94")]
		[Token(Token = "0x60014CA")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x13172B4", Offset = "0x13172B4", Length = "0x8")]
	[Token(Token = "0x60014CE")]
	protected DecoderFallback() { }

	[Token(Token = "0x60014CC")]
	public abstract DecoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x1317B24", Offset = "0x1317B24", Length = "0x9C")]
	[Token(Token = "0x60014CB")]
	public static DecoderFallback get_ExceptionFallback() { }

	[Token(Token = "0x60014CD")]
	public abstract int get_MaxCharCount() { }

	[Address(RVA = "0x1314768", Offset = "0x1314768", Length = "0x94")]
	[Token(Token = "0x60014CA")]
	public static DecoderFallback get_ReplacementFallback() { }

}

