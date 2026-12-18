namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x2000209")]
public sealed class WaitCallback : MulticastDelegate
{

	[Address(RVA = "0x12FFB90", Offset = "0x12FFB90", Length = "0x100")]
	[Token(Token = "0x600124D")]
	public WaitCallback(object object, IntPtr method) { }

	[Address(RVA = "0x13017F8", Offset = "0x13017F8", Length = "0x14")]
	[Token(Token = "0x600124E")]
	public override void Invoke(object state) { }

}

