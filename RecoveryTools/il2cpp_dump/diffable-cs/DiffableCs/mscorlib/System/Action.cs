namespace System;

[Token(Token = "0x2000072")]
public sealed class Action : MulticastDelegate
{

	[Address(RVA = "0x1224448", Offset = "0x1224448", Length = "0x88")]
	[Token(Token = "0x6000361")]
	public Action(object object, IntPtr method) { }

	[Address(RVA = "0x12244D0", Offset = "0x12244D0", Length = "0x14")]
	[Token(Token = "0x6000362")]
	public override void Invoke() { }

}

