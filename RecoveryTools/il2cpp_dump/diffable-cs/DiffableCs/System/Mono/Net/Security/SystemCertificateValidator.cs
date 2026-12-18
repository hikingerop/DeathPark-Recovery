namespace Mono.Net.Security;

[Token(Token = "0x2000064")]
internal static class SystemCertificateValidator
{
	[Token(Token = "0x4000129")]
	private static bool is_macosx; //Field offset: 0x0
	[Token(Token = "0x400012A")]
	private static X509KeyUsageFlags s_flags; //Field offset: 0x4

	[Address(RVA = "0x143310C", Offset = "0x143310C", Length = "0x50")]
	[Token(Token = "0x6000167")]
	private static SystemCertificateValidator() { }

	[Address(RVA = "0x142E118", Offset = "0x142E118", Length = "0x8")]
	[Token(Token = "0x6000168")]
	internal static bool NeedsChain(MonoTlsSettings settings) { }

}

