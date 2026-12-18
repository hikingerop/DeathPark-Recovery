namespace Microsoft.Win32;

[Token(Token = "0x2000057")]
internal static class Win32Native
{

	[Address(RVA = "0x1140D0C", Offset = "0x1140D0C", Length = "0x5C")]
	[Token(Token = "0x60001DD")]
	public static string GetMessage(int hr) { }

	[Address(RVA = "0x1140D68", Offset = "0x1140D68", Length = "0xC")]
	[Token(Token = "0x60001DE")]
	public static int MakeHRFromErrorCode(int errorCode) { }

}

