namespace Mono.Unity;

[Token(Token = "0x2000044")]
internal class UnityTlsStream : MobileAuthenticatedStream
{

	[Address(RVA = "0x1429D30", Offset = "0x1429D30", Length = "0x94")]
	[Token(Token = "0x600009E")]
	public UnityTlsStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider) { }

	[Address(RVA = "0x142A85C", Offset = "0x142A85C", Length = "0x68")]
	[Token(Token = "0x600009F")]
	protected virtual MobileTlsContext CreateContext(MonoSslAuthenticationOptions options) { }

}

