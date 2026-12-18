namespace UnityEngine.UIElements;

[Token(Token = "0x20001D6")]
internal class EventCallbackRegistry
{
	[Token(Token = "0x20001D7")]
	public struct DynamicCallbackList
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000855")]
		private TrickleDown m_UseTrickleDown; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[NotNull]
		[Token(Token = "0x4000856")]
		private EventCallbackList m_Callbacks; //Field offset: 0x8
		[CanBeNull]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000857")]
		private EventCallbackList m_TemporaryCallbacks; //Field offset: 0x10
		[CanBeNull]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000858")]
		private List<EventCallbackFunctorBase> m_UnregisteredCallbacksDuringInvoke; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000859")]
		private int m_IsInvoking; //Field offset: 0x20

		[Address(RVA = "0x1C85D14", Offset = "0x1C85D14", Length = "0x10")]
		[Token(Token = "0x6000D6A")]
		private void BeginInvoke() { }

		[Address(RVA = "0x1C85834", Offset = "0x1C85834", Length = "0x74")]
		[Token(Token = "0x6000D65")]
		public static DynamicCallbackList Create(TrickleDown useTrickleDown) { }

		[Address(RVA = "0x1C85D24", Offset = "0x1C85D24", Length = "0x2C4")]
		[Token(Token = "0x6000D6B")]
		private void EndInvoke() { }

		[Address(RVA = "0x1C859F0", Offset = "0x1C859F0", Length = "0x18")]
		[IsReadOnly]
		[NotNull]
		[Token(Token = "0x6000D67")]
		public EventCallbackList GetCallbackListForReading() { }

		[Address(RVA = "0x1C85914", Offset = "0x1C85914", Length = "0xDC")]
		[NotNull]
		[Token(Token = "0x6000D66")]
		public EventCallbackList GetCallbackListForWriting() { }

		[Address(RVA = "0x1C85B08", Offset = "0x1C85B08", Length = "0x20C")]
		[Token(Token = "0x6000D69")]
		public void Invoke(EventBase evt, BaseVisualElementPanel panel, VisualElement target) { }

		[Address(RVA = "0x1C85A08", Offset = "0x1C85A08", Length = "0x100")]
		[Token(Token = "0x6000D68")]
		public bool UnregisterCallback(long eventTypeId, Delegate callback) { }

	}

	[Token(Token = "0x4000852")]
	private static readonly EventCallbackListPool s_ListPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000853")]
	internal DynamicCallbackList m_TrickleDownCallbacks; //Field offset: 0x10
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000854")]
	internal DynamicCallbackList m_BubbleUpCallbacks; //Field offset: 0x38

	[Address(RVA = "0x1C858A8", Offset = "0x1C858A8", Length = "0x6C")]
	[Token(Token = "0x6000D64")]
	private static EventCallbackRegistry() { }

	[Address(RVA = "0x1C857D4", Offset = "0x1C857D4", Length = "0x60")]
	[Token(Token = "0x6000D63")]
	public EventCallbackRegistry() { }

	[Address(RVA = "0x1C856F0", Offset = "0x1C856F0", Length = "0x68")]
	[Token(Token = "0x6000D5C")]
	private static EventCallbackList GetCallbackList(EventCallbackList initializer = null) { }

	[Address(RVA = "0x1C857C0", Offset = "0x1C857C0", Length = "0x14")]
	[Token(Token = "0x6000D5E")]
	private DynamicCallbackList GetDynamicCallbackList(TrickleDown useTrickleDown) { }

	[Address(RVA = "0xF216CC", Offset = "0xF216CC", Length = "0x150")]
	[Token(Token = "0x6000D5F")]
	public void RegisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = 0, InvokePolicy invokePolicy = 0) { }

	[Address(RVA = "0xF2181C", Offset = "0xF2181C", Length = "0x244")]
	[Token(Token = "0x6000D60")]
	public void RegisterCallback(EventCallback<TEventType, TCallbackArgs> callback, TCallbackArgs userArgs, TrickleDown useTrickleDown = 0, InvokePolicy invokePolicy = 0) { }

	[Address(RVA = "0x1C85758", Offset = "0x1C85758", Length = "0x68")]
	[Token(Token = "0x6000D5D")]
	private static void ReleaseCallbackList(EventCallbackList toRelease) { }

	[Address(RVA = "0xF21A60", Offset = "0xF21A60", Length = "0x9C")]
	[Token(Token = "0x6000D61")]
	public bool UnregisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = 0) { }

	[Address(RVA = "0xF21AFC", Offset = "0xF21AFC", Length = "0x9C")]
	[Token(Token = "0x6000D62")]
	public bool UnregisterCallback(EventCallback<TEventType, TCallbackArgs> callback, TrickleDown useTrickleDown = 0) { }

}

