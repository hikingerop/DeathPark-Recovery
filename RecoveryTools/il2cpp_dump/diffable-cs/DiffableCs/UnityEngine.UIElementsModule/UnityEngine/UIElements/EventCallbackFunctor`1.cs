namespace UnityEngine.UIElements;

[Token(Token = "0x20001D0")]
internal class EventCallbackFunctor : EventCallbackFunctorBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000843")]
	private EventCallback<TEventType> m_Callback; //Field offset: 0x0

	[Address(RVA = "0xFE67AC", Offset = "0xFE67AC", Length = "0x8")]
	[Token(Token = "0x6000D47")]
	public EventCallbackFunctor`1() { }

	[Address(RVA = "0xFE6608", Offset = "0xFE6608", Length = "0x60")]
	[Token(Token = "0x6000D43")]
	public virtual void Dispose() { }

	[Address(RVA = "0xFE6568", Offset = "0xFE6568", Length = "0xA0")]
	[Token(Token = "0x6000D42")]
	public static EventCallbackFunctor<TEventType> GetPooled(long eventTypeId, EventCallback<TEventType> callback, InvokePolicy invokePolicy = 0) { }

	[Address(RVA = "0xFE6668", Offset = "0xFE6668", Length = "0xF8")]
	[Token(Token = "0x6000D44")]
	public virtual void Invoke(EventBase evt) { }

	[Address(RVA = "0xFE6788", Offset = "0xFE6788", Length = "0x24")]
	[Token(Token = "0x6000D46")]
	public virtual bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	[Address(RVA = "0xFE6760", Offset = "0xFE6760", Length = "0x28")]
	[Token(Token = "0x6000D45")]
	public virtual void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

