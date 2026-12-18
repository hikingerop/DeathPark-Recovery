namespace Mono.Net.Security;

[Token(Token = "0x2000050")]
internal class AsyncReadRequest : AsyncReadOrWriteRequest
{

	[Address(RVA = "0x142CF30", Offset = "0x142CF30", Length = "0x4")]
	[Token(Token = "0x60000D0")]
	public AsyncReadRequest(MobileAuthenticatedStream parent, bool sync, Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142CF34", Offset = "0x142CF34", Length = "0x68")]
	[Token(Token = "0x60000D1")]
	protected virtual AsyncOperationStatus Run(AsyncOperationStatus status) { }

}

