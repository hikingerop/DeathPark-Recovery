namespace UnityEngine.UIElements;

[Token(Token = "0x20001CE")]
public sealed class EventCallback : MulticastDelegate
{

	[Address(RVA = "0xFE6FB8", Offset = "0xFE6FB8", Length = "0x108")]
	[Token(Token = "0x6000D3B")]
	public EventCallback`2(object object, IntPtr method) { }

	[Address(RVA = "0xFE70C0", Offset = "0xFE70C0", Length = "0x14")]
	[Token(Token = "0x6000D3C")]
	public override void Invoke(TEventType evt, TCallbackArgs userArgs) { }

}

