namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x20001F6")]
public sealed class ContextCallback : MulticastDelegate
{

	[Address(RVA = "0x12FAE48", Offset = "0x12FAE48", Length = "0x100")]
	[Token(Token = "0x60011A3")]
	public ContextCallback(object object, IntPtr method) { }

	[Address(RVA = "0x12FDF6C", Offset = "0x12FDF6C", Length = "0x14")]
	[Token(Token = "0x60011A4")]
	public override void Invoke(object state) { }

}

