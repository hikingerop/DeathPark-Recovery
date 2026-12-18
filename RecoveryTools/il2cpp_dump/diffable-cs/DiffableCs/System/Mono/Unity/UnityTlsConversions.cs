namespace Mono.Unity;

[Token(Token = "0x2000042")]
internal static class UnityTlsConversions
{

	[Address(RVA = "0x14286C0", Offset = "0x14286C0", Length = "0x20")]
	[Token(Token = "0x600008F")]
	public static TlsProtocols ConvertProtocolVersion(unitytls_protocol protocol) { }

	[Address(RVA = "0x1427994", Offset = "0x1427994", Length = "0x38")]
	[Token(Token = "0x600008E")]
	public static unitytls_protocol GetMaxProtocol(SslProtocols protocols) { }

	[Address(RVA = "0x1427964", Offset = "0x1427964", Length = "0x30")]
	[Token(Token = "0x600008D")]
	public static unitytls_protocol GetMinProtocol(SslProtocols protocols) { }

	[Address(RVA = "0x1425284", Offset = "0x1425284", Length = "0x54")]
	[Token(Token = "0x6000090")]
	public static AlertDescription VerifyResultToAlertDescription(unitytls_x509verify_result verifyResult, AlertDescription defaultAlert = 80) { }

	[Address(RVA = "0x1429B48", Offset = "0x1429B48", Length = "0x3C")]
	[Token(Token = "0x6000092")]
	public static X509ChainStatusFlags VerifyResultToChainStatus(unitytls_x509verify_result verifyResult) { }

	[Address(RVA = "0x1429B18", Offset = "0x1429B18", Length = "0x30")]
	[Token(Token = "0x6000091")]
	public static SslPolicyErrors VerifyResultToPolicyErrror(unitytls_x509verify_result verifyResult) { }

}

