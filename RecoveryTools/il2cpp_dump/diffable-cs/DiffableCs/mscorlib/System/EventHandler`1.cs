namespace System;

[Token(Token = "0x20000AB")]
public sealed class EventHandler : MulticastDelegate
{

	[Address(RVA = "0xFE7288", Offset = "0xFE7288", Length = "0x108")]
	[Token(Token = "0x6000653")]
	public EventHandler`1(object object, IntPtr method) { }

	[Address(RVA = "0xFE7390", Offset = "0xFE7390", Length = "0x14")]
	[Token(Token = "0x6000654")]
	public override void Invoke(object sender, TEventArgs e) { }

}

