namespace System;

[Token(Token = "0x200008F")]
internal sealed class IOAsyncCallback : MulticastDelegate
{

	[Address(RVA = "0x16DDF98", Offset = "0x16DDF98", Length = "0x100")]
	[Token(Token = "0x6000270")]
	public IOAsyncCallback(object object, IntPtr method) { }

	[Address(RVA = "0x16DE098", Offset = "0x16DE098", Length = "0x14")]
	[Token(Token = "0x6000271")]
	public override void Invoke(IOAsyncResult ioares) { }

}

