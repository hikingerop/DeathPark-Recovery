namespace UnityEngine.UIElements;

[Token(Token = "0x20001CD")]
public sealed class EventCallback : MulticastDelegate
{

	[Address(RVA = "0xFE6EA0", Offset = "0xFE6EA0", Length = "0x104")]
	[Token(Token = "0x6000D39")]
	public EventCallback`1(object object, IntPtr method) { }

	[Address(RVA = "0xFE6FA4", Offset = "0xFE6FA4", Length = "0x14")]
	[Token(Token = "0x6000D3A")]
	public override void Invoke(TEventType evt) { }

}

