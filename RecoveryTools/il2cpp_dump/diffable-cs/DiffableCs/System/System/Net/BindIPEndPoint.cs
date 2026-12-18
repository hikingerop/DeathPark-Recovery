namespace System.Net;

[Token(Token = "0x200023C")]
public sealed class BindIPEndPoint : MulticastDelegate
{

	[Address(RVA = "0x177788C", Offset = "0x177788C", Length = "0x104")]
	[Token(Token = "0x6000EB2")]
	public BindIPEndPoint(object object, IntPtr method) { }

	[Address(RVA = "0x1777990", Offset = "0x1777990", Length = "0x14")]
	[Token(Token = "0x6000EB3")]
	public override IPEndPoint Invoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount) { }

}

