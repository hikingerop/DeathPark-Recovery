namespace System.Net.Cache;

[Token(Token = "0x2000295")]
internal class RequestCacheBinding
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B14")]
	private RequestCache m_RequestCache; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B15")]
	private RequestCacheValidator m_CacheValidator; //Field offset: 0x18

	[Token(Token = "0x170003C6")]
	internal RequestCache Cache
	{
		[Address(RVA = "0x16C26D0", Offset = "0x16C26D0", Length = "0x8")]
		[Token(Token = "0x60010E3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003C7")]
	internal RequestCacheValidator Validator
	{
		[Address(RVA = "0x16C26D8", Offset = "0x16C26D8", Length = "0x8")]
		[Token(Token = "0x60010E4")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x16C26D0", Offset = "0x16C26D0", Length = "0x8")]
	[Token(Token = "0x60010E3")]
	internal RequestCache get_Cache() { }

	[Address(RVA = "0x16C26D8", Offset = "0x16C26D8", Length = "0x8")]
	[Token(Token = "0x60010E4")]
	internal RequestCacheValidator get_Validator() { }

}

