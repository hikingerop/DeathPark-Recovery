namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F3")]
internal static class X509Helper2
{

	[Address(RVA = "0x170AEA8", Offset = "0x170AEA8", Length = "0x58")]
	[Token(Token = "0x60005E5")]
	internal static X509ChainImpl CreateChainImpl(bool useMachineContext) { }

	[Address(RVA = "0x170BDF8", Offset = "0x170BDF8", Length = "0x80")]
	[Token(Token = "0x60005E8")]
	internal static Exception GetInvalidChainContextException() { }

	[Address(RVA = "0x170DCB8", Offset = "0x170DCB8", Length = "0xC8")]
	[MonoTODO("Investigate replacement; see comments in source.")]
	[Token(Token = "0x60005E4")]
	internal static X509Certificate GetMonoCertificate(X509Certificate2 certificate) { }

	[Address(RVA = "0x170FDD8", Offset = "0x170FDD8", Length = "0x14")]
	[Token(Token = "0x60005E6")]
	public static bool IsValid(X509ChainImpl impl) { }

	[Address(RVA = "0x170AE14", Offset = "0x170AE14", Length = "0x40")]
	[Token(Token = "0x60005E7")]
	internal static void ThrowIfContextInvalid(X509ChainImpl impl) { }

}

