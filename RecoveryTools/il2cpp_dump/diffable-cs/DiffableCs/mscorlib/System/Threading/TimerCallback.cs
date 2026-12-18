namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x2000220")]
public sealed class TimerCallback : MulticastDelegate
{

	[Address(RVA = "0x13078D8", Offset = "0x13078D8", Length = "0x100")]
	[Token(Token = "0x60012E5")]
	public TimerCallback(object object, IntPtr method) { }

	[Address(RVA = "0x13079D8", Offset = "0x13079D8", Length = "0x14")]
	[Token(Token = "0x60012E6")]
	public override void Invoke(object state) { }

}

