namespace UnityEngine.UIElements;

[Token(Token = "0x20001D1")]
internal class EventCallbackFunctor : EventCallbackFunctorBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000844")]
	private EventCallback<TEventType, TCallbackArgs> m_Callback; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000845")]
	private TCallbackArgs <userArgs>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000264")]
	internal TCallbackArgs userArgs
	{
		[Address(RVA = "0xFE67B4", Offset = "0xFE67B4", Length = "0x40")]
		[CompilerGenerated]
		[Token(Token = "0x6000D48")]
		internal get { } //Length: 64
		[Address(RVA = "0xFE67F4", Offset = "0xFE67F4", Length = "0xB4")]
		[CompilerGenerated]
		[Token(Token = "0x6000D49")]
		internal set { } //Length: 180
	}

	[Address(RVA = "0xFE6E98", Offset = "0xFE6E98", Length = "0x8")]
	[Token(Token = "0x6000D4F")]
	public EventCallbackFunctor`2() { }

	[Address(RVA = "0xFE6AC0", Offset = "0xFE6AC0", Length = "0x144")]
	[Token(Token = "0x6000D4B")]
	public virtual void Dispose() { }

	[Address(RVA = "0xFE67B4", Offset = "0xFE67B4", Length = "0x40")]
	[CompilerGenerated]
	[Token(Token = "0x6000D48")]
	internal TCallbackArgs get_userArgs() { }

	[Address(RVA = "0xFE68A8", Offset = "0xFE68A8", Length = "0x218")]
	[Token(Token = "0x6000D4A")]
	public static EventCallbackFunctor<TEventType, TCallbackArgs> GetPooled(long eventTypeId, EventCallback<TEventType, TCallbackArgs> callback, TCallbackArgs userArgs, InvokePolicy invokePolicy = 0) { }

	[Address(RVA = "0xFE6C04", Offset = "0xFE6C04", Length = "0x1FC")]
	[Token(Token = "0x6000D4C")]
	public virtual void Invoke(EventBase evt) { }

	[Address(RVA = "0xFE6E54", Offset = "0xFE6E54", Length = "0x44")]
	[Token(Token = "0x6000D4E")]
	public virtual bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	[Address(RVA = "0xFE67F4", Offset = "0xFE67F4", Length = "0xB4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D49")]
	internal void set_userArgs(TCallbackArgs value) { }

	[Address(RVA = "0xFE6E00", Offset = "0xFE6E00", Length = "0x54")]
	[Token(Token = "0x6000D4D")]
	public virtual void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

