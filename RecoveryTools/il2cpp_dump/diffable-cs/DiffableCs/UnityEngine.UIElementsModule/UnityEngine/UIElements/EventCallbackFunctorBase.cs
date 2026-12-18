namespace UnityEngine.UIElements;

[Token(Token = "0x20001CF")]
internal abstract class EventCallbackFunctorBase : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000841")]
	public long eventTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000842")]
	public InvokePolicy invokePolicy; //Field offset: 0x18

	[Address(RVA = "0x1C84FD4", Offset = "0x1C84FD4", Length = "0x8")]
	[Token(Token = "0x6000D41")]
	protected EventCallbackFunctorBase() { }

	[Token(Token = "0x6000D3F")]
	public abstract void Dispose() { }

	[Token(Token = "0x6000D3D")]
	public abstract void Invoke(EventBase evt) { }

	[Token(Token = "0x6000D40")]
	public abstract bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	[Token(Token = "0x6000D3E")]
	public abstract void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

