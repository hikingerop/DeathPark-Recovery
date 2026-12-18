namespace System;

[Token(Token = "0x20000AA")]
public sealed class EventHandler : MulticastDelegate
{

	[Address(RVA = "0x127FB74", Offset = "0x127FB74", Length = "0x104")]
	[Token(Token = "0x6000651")]
	public EventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x127FC78", Offset = "0x127FC78", Length = "0x14")]
	[Token(Token = "0x6000652")]
	public override void Invoke(object sender, EventArgs e) { }

}

