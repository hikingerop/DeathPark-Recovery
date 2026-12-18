namespace System.Net;

[Token(Token = "0x20001FA")]
public sealed class HttpContinueDelegate : MulticastDelegate
{

	[Address(RVA = "0x175F2AC", Offset = "0x175F2AC", Length = "0x8C")]
	[Token(Token = "0x6000D11")]
	public HttpContinueDelegate(object object, IntPtr method) { }

	[Address(RVA = "0x175F338", Offset = "0x175F338", Length = "0x14")]
	[Token(Token = "0x6000D12")]
	public override void Invoke(int StatusCode, WebHeaderCollection httpHeaders) { }

}

