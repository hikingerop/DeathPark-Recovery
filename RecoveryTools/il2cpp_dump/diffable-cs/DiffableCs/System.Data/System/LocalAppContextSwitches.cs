namespace System;

[Token(Token = "0x2000006")]
internal static class LocalAppContextSwitches
{
	[Token(Token = "0x4000003")]
	private static int s_allowArbitraryTypeInstantiation; //Field offset: 0x0

	[Token(Token = "0x17000001")]
	public static bool AllowArbitraryTypeInstantiation
	{
		[Address(RVA = "0x1450194", Offset = "0x1450194", Length = "0x80")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 128
	}

	[Address(RVA = "0x1450194", Offset = "0x1450194", Length = "0x80")]
	[Token(Token = "0x6000008")]
	public static bool get_AllowArbitraryTypeInstantiation() { }

}

