namespace System;

[Token(Token = "0x2000101")]
public sealed class ResolveEventHandler : MulticastDelegate
{

	[Address(RVA = "0x12A91F4", Offset = "0x12A91F4", Length = "0x104")]
	[Token(Token = "0x6000937")]
	public ResolveEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x12A92F8", Offset = "0x12A92F8", Length = "0x14")]
	[Token(Token = "0x6000938")]
	public override Assembly Invoke(object sender, ResolveEventArgs args) { }

}

