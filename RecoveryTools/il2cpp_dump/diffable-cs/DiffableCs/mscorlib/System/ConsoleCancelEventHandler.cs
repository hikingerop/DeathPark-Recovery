namespace System;

[Token(Token = "0x2000132")]
public sealed class ConsoleCancelEventHandler : MulticastDelegate
{

	[Address(RVA = "0x12B7760", Offset = "0x12B7760", Length = "0x104")]
	[Token(Token = "0x6000BBF")]
	public ConsoleCancelEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x12B7864", Offset = "0x12B7864", Length = "0x14")]
	[Token(Token = "0x6000BC0")]
	public override void Invoke(object sender, ConsoleCancelEventArgs e) { }

}

