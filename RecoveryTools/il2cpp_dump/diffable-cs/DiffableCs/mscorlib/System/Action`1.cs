namespace System;

[Token(Token = "0x2000073")]
public sealed class Action : MulticastDelegate
{

	[Address(RVA = "0xF8389C", Offset = "0xF8389C", Length = "0x104")]
	[Token(Token = "0x6000363")]
	public Action`1(object object, IntPtr method) { }

	[Address(RVA = "0xF839A0", Offset = "0xF839A0", Length = "0x14")]
	[Token(Token = "0x6000364")]
	public override void Invoke(T obj) { }

}

