namespace Mono.Net.Security;

[Token(Token = "0x2000051")]
internal class AsyncWriteRequest : AsyncReadOrWriteRequest
{

	[Address(RVA = "0x142D0EC", Offset = "0x142D0EC", Length = "0x4")]
	[Token(Token = "0x60000D2")]
	public AsyncWriteRequest(MobileAuthenticatedStream parent, bool sync, Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142D0F0", Offset = "0x142D0F0", Length = "0x78")]
	[Token(Token = "0x60000D3")]
	protected virtual AsyncOperationStatus Run(AsyncOperationStatus status) { }

}

