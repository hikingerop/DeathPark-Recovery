namespace System.Threading;

[Token(Token = "0x20001CC")]
public sealed class ParameterizedThreadStart : MulticastDelegate
{

	[Address(RVA = "0x12F6CD4", Offset = "0x12F6CD4", Length = "0x100")]
	[Token(Token = "0x60010E2")]
	public ParameterizedThreadStart(object object, IntPtr method) { }

	[Address(RVA = "0x12F6DD4", Offset = "0x12F6DD4", Length = "0x14")]
	[Token(Token = "0x60010E3")]
	public override void Invoke(object obj) { }

}

