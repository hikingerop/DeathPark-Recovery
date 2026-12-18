namespace Mono.Net.Security;

[Token(Token = "0x200004E")]
internal class AsyncHandshakeRequest : AsyncProtocolRequest
{

	[Address(RVA = "0x142CA6C", Offset = "0x142CA6C", Length = "0x4")]
	[Token(Token = "0x60000C9")]
	public AsyncHandshakeRequest(MobileAuthenticatedStream parent, bool sync) { }

	[Address(RVA = "0x142CA70", Offset = "0x142CA70", Length = "0x18")]
	[Token(Token = "0x60000CA")]
	protected virtual AsyncOperationStatus Run(AsyncOperationStatus status) { }

}

