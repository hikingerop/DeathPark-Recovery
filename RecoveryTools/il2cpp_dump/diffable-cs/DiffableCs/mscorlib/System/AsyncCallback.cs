namespace System;

[Token(Token = "0x2000092")]
public sealed class AsyncCallback : MulticastDelegate
{

	[Address(RVA = "0x12265C8", Offset = "0x12265C8", Length = "0x100")]
	[Token(Token = "0x60003DB")]
	public AsyncCallback(object object, IntPtr method) { }

	[Address(RVA = "0x12266DC", Offset = "0x12266DC", Length = "0x20")]
	[Token(Token = "0x60003DD")]
	public override IAsyncResult BeginInvoke(IAsyncResult ar, AsyncCallback callback, object object) { }

	[Address(RVA = "0x12266FC", Offset = "0x12266FC", Length = "0xC")]
	[Token(Token = "0x60003DE")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x12266C8", Offset = "0x12266C8", Length = "0x14")]
	[Token(Token = "0x60003DC")]
	public override void Invoke(IAsyncResult ar) { }

}

