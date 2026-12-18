namespace System.Xml;

[Token(Token = "0x20000E5")]
internal static class BinaryCompatibility
{

	[Token(Token = "0x170002E2")]
	public static bool TargetsAtLeast_Desktop_V4_5_2
	{
		[Address(RVA = "0x165D138", Offset = "0x165D138", Length = "0x8")]
		[Token(Token = "0x6000B95")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x165D138", Offset = "0x165D138", Length = "0x8")]
	[Token(Token = "0x6000B95")]
	public static bool get_TargetsAtLeast_Desktop_V4_5_2() { }

}

