namespace UnityEngine.Rendering;

[Token(Token = "0x2000029")]
public static class ComponentSingleton
{
	[Token(Token = "0x40000A9")]
	private static TType s_Instance; //Field offset: 0x0

	[Token(Token = "0x17000029")]
	public static TType instance
	{
		[Address(RVA = "0xFAA18C", Offset = "0xFAA18C", Length = "0x25C")]
		[Token(Token = "0x60003CA")]
		 get { } //Length: 604
	}

	[Address(RVA = "0xFAA18C", Offset = "0xFAA18C", Length = "0x25C")]
	[Token(Token = "0x60003CA")]
	public static TType get_instance() { }

	[Address(RVA = "0xFAA3E8", Offset = "0xFAA3E8", Length = "0x14C")]
	[Token(Token = "0x60003CB")]
	public static void Release() { }

}

