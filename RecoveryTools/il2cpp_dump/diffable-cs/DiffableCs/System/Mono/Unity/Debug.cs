namespace Mono.Unity;

[Token(Token = "0x2000009")]
internal static class Debug
{

	[Address(RVA = "0x142511C", Offset = "0x142511C", Length = "0x98")]
	[Token(Token = "0x6000025")]
	public static void CheckAndThrow(unitytls_errorstate errorState, string context, AlertDescription defaultAlert = 80) { }

	[Address(RVA = "0x14251B4", Offset = "0x14251B4", Length = "0xD0")]
	[Token(Token = "0x6000026")]
	public static void CheckAndThrow(unitytls_errorstate errorState, unitytls_x509verify_result verifyResult, string context, AlertDescription defaultAlert = 80) { }

}

