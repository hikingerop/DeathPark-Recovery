namespace System.Runtime.CompilerServices;

[Token(Token = "0x200045C")]
public static class RuntimeFeature
{

	[Token(Token = "0x170003FD")]
	public static bool IsDynamicCodeSupported
	{
		[Address(RVA = "0x11DA698", Offset = "0x11DA698", Length = "0x8")]
		[Token(Token = "0x600201F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA698", Offset = "0x11DA698", Length = "0x8")]
	[Token(Token = "0x600201F")]
	public static bool get_IsDynamicCodeSupported() { }

}

