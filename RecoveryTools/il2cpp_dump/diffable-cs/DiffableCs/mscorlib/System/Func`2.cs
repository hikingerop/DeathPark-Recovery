namespace System;

[Token(Token = "0x200007C")]
public sealed class Func : MulticastDelegate
{

	[Address(RVA = "0xFF052C", Offset = "0xFF052C", Length = "0x104")]
	[Token(Token = "0x6000375")]
	public Func`2(object object, IntPtr method) { }

	[Address(RVA = "0xFF0630", Offset = "0xFF0630", Length = "0x14")]
	[Token(Token = "0x6000376")]
	public override TResult Invoke(T arg) { }

}

