namespace UnityEngine.Events;

[Token(Token = "0x20001D5")]
public sealed class UnityAction : MulticastDelegate
{

	[Address(RVA = "0x1A44670", Offset = "0x1A44670", Length = "0x88")]
	[Token(Token = "0x6000D01")]
	public UnityAction(object object, IntPtr method) { }

	[Address(RVA = "0x1A446F8", Offset = "0x1A446F8", Length = "0x14")]
	[Token(Token = "0x6000D02")]
	public override void Invoke() { }

}

