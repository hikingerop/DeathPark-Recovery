namespace UnityEngine.UIElements;

[Token(Token = "0x20001D4")]
internal class EventCallbackListPool
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400084D")]
	private readonly Stack<EventCallbackList> m_Stack; //Field offset: 0x10

	[Address(RVA = "0x1C852EC", Offset = "0x1C852EC", Length = "0x7C")]
	[Token(Token = "0x6000D52")]
	public EventCallbackListPool() { }

	[Address(RVA = "0x1C84FDC", Offset = "0x1C84FDC", Length = "0xCC")]
	[Token(Token = "0x6000D50")]
	public EventCallbackList Get(EventCallbackList initializer) { }

	[Address(RVA = "0x1C85250", Offset = "0x1C85250", Length = "0x74")]
	[Token(Token = "0x6000D51")]
	public void Release(EventCallbackList element) { }

}

