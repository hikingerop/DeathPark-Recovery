namespace UnityEngine.Assertions;

[Token(Token = "0x20002BE")]
internal class AssertionMessageUtil
{

	[Address(RVA = "0x1A4BF98", Offset = "0x1A4BF98", Length = "0xA0")]
	[Token(Token = "0x6000EAF")]
	public static string BooleanFailureMessage(bool expected) { }

	[Address(RVA = "0x1A4C1E4", Offset = "0x1A4C1E4", Length = "0x1F4")]
	[Token(Token = "0x6000EAD")]
	public static string GetEqualityMessage(object actual, object expected, bool expectEqual) { }

	[Address(RVA = "0x1A4C808", Offset = "0x1A4C808", Length = "0xEC")]
	[Token(Token = "0x6000EAB")]
	public static string GetMessage(string failureMessage) { }

	[Address(RVA = "0x1A4C8F4", Offset = "0x1A4C8F4", Length = "0x158")]
	[Token(Token = "0x6000EAC")]
	public static string GetMessage(string failureMessage, string expected) { }

	[Address(RVA = "0x1A4C494", Offset = "0x1A4C494", Length = "0x168")]
	[Token(Token = "0x6000EAE")]
	public static string NullFailureMessage(object value, bool expectNull) { }

}

