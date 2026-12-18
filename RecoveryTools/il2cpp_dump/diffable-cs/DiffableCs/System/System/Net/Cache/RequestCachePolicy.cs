namespace System.Net.Cache;

[Token(Token = "0x2000297")]
public class RequestCachePolicy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B1E")]
	private RequestCacheLevel m_Level; //Field offset: 0x10

	[Token(Token = "0x170003C8")]
	public RequestCacheLevel Level
	{
		[Address(RVA = "0x16C2758", Offset = "0x16C2758", Length = "0x8")]
		[Token(Token = "0x60010E6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16C26E0", Offset = "0x16C26E0", Length = "0x78")]
	[Token(Token = "0x60010E5")]
	public RequestCachePolicy(RequestCacheLevel level) { }

	[Address(RVA = "0x16C2758", Offset = "0x16C2758", Length = "0x8")]
	[Token(Token = "0x60010E6")]
	public RequestCacheLevel get_Level() { }

	[Address(RVA = "0x16C2760", Offset = "0x16C2760", Length = "0x98")]
	[Token(Token = "0x60010E7")]
	public virtual string ToString() { }

}

