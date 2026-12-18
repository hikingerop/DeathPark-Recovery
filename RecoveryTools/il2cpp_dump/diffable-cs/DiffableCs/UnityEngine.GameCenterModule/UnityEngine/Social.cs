namespace UnityEngine;

[Obsolete("Social is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000002")]
public static class Social
{

	[Token(Token = "0x17000001")]
	public static ISocialPlatform Active
	{
		[Address(RVA = "0x1A727C0", Offset = "0x1A727C0", Length = "0x4")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 4
		[Address(RVA = "0x1A7282C", Offset = "0x1A7282C", Length = "0x4C")]
		[Token(Token = "0x6000002")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1A727C0", Offset = "0x1A727C0", Length = "0x4")]
	[Token(Token = "0x6000001")]
	public static ISocialPlatform get_Active() { }

	[Address(RVA = "0x1A7282C", Offset = "0x1A7282C", Length = "0x4C")]
	[Token(Token = "0x6000002")]
	public static void set_Active(ISocialPlatform value) { }

}

