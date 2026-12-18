namespace System.Text;

[Token(Token = "0x200027E")]
public abstract class EncoderFallback
{
	[Token(Token = "0x4000AE5")]
	private static EncoderFallback s_replacementFallback; //Field offset: 0x0
	[Token(Token = "0x4000AE6")]
	private static EncoderFallback s_exceptionFallback; //Field offset: 0x8

	[Token(Token = "0x17000218")]
	public static EncoderFallback ExceptionFallback
	{
		[Address(RVA = "0x131A5DC", Offset = "0x131A5DC", Length = "0x98")]
		[Token(Token = "0x600151E")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000219")]
	public abstract int MaxCharCount
	{
		[Token(Token = "0x6001520")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000217")]
	public static EncoderFallback ReplacementFallback
	{
		[Address(RVA = "0x13146D4", Offset = "0x13146D4", Length = "0x94")]
		[Token(Token = "0x600151D")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x13199DC", Offset = "0x13199DC", Length = "0x8")]
	[Token(Token = "0x6001521")]
	protected EncoderFallback() { }

	[Token(Token = "0x600151F")]
	public abstract EncoderFallbackBuffer CreateFallbackBuffer() { }

	[Address(RVA = "0x131A5DC", Offset = "0x131A5DC", Length = "0x98")]
	[Token(Token = "0x600151E")]
	public static EncoderFallback get_ExceptionFallback() { }

	[Token(Token = "0x6001520")]
	public abstract int get_MaxCharCount() { }

	[Address(RVA = "0x13146D4", Offset = "0x13146D4", Length = "0x94")]
	[Token(Token = "0x600151D")]
	public static EncoderFallback get_ReplacementFallback() { }

}

