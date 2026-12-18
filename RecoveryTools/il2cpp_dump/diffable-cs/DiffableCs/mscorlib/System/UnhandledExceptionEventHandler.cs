namespace System;

[Token(Token = "0x2000125")]
public sealed class UnhandledExceptionEventHandler : MulticastDelegate
{

	[Address(RVA = "0x12B5B20", Offset = "0x12B5B20", Length = "0x104")]
	[Token(Token = "0x6000B34")]
	public UnhandledExceptionEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x12B5C24", Offset = "0x12B5C24", Length = "0x14")]
	[Token(Token = "0x6000B35")]
	public override void Invoke(object sender, UnhandledExceptionEventArgs e) { }

}

