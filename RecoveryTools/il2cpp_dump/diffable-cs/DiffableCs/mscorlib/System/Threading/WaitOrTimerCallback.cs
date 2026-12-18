namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x200020A")]
public sealed class WaitOrTimerCallback : MulticastDelegate
{

	[Address(RVA = "0x130180C", Offset = "0x130180C", Length = "0x104")]
	[Token(Token = "0x600124F")]
	public WaitOrTimerCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1301910", Offset = "0x1301910", Length = "0x14")]
	[Token(Token = "0x6001250")]
	public override void Invoke(object state, bool timedOut) { }

}

