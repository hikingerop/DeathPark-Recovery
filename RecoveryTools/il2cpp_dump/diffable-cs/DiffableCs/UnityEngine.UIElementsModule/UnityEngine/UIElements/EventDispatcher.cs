namespace UnityEngine.UIElements;

[Token(Token = "0x20001B2")]
public sealed class EventDispatcher
{
	[CompilerGenerated]
	[Token(Token = "0x20001B5")]
	private sealed class <>c
	{
		[Token(Token = "0x400080C")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C82284", Offset = "0x1C82284", Length = "0x5C")]
		[Token(Token = "0x6000CA3")]
		private static <>c() { }

		[Address(RVA = "0x1C822E0", Offset = "0x1C822E0", Length = "0x8")]
		[Token(Token = "0x6000CA4")]
		public <>c() { }

		[Address(RVA = "0x1C822E8", Offset = "0x1C822E8", Length = "0x68")]
		[Token(Token = "0x6000CA5")]
		internal Queue<EventRecord> <.cctor>b__35_0() { }

	}

	[Token(Token = "0x20001B4")]
	private struct DispatchContext
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400080A")]
		public uint m_GateCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400080B")]
		public Queue<EventRecord> m_Queue; //Field offset: 0x8

	}

	[Token(Token = "0x20001B3")]
	private struct EventRecord
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000808")]
		public EventBase m_Event; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000809")]
		public BaseVisualElementPanel m_Panel; //Field offset: 0x8

	}

	[Token(Token = "0x40007FB")]
	private static readonly ObjectPool<Queue`1<EventRecord>> k_EventQueuePool; //Field offset: 0x0
	[Token(Token = "0x4000800")]
	internal const int k_MaxGateDepth = 500; //Field offset: 0x0
	[Token(Token = "0x4000801")]
	internal const int k_NumberOfEventsWithStackInfo = 10; //Field offset: 0x0
	[Token(Token = "0x4000802")]
	internal const int k_NumberOfEventsWithEventInfo = 100; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007FA")]
	internal ClickDetector m_ClickDetector; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007FC")]
	private Queue<EventRecord> m_Queue; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007FD")]
	private readonly PointerDispatchState <pointerState>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007FE")]
	private uint m_GateCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40007FF")]
	private uint m_GateDepth; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000803")]
	private int m_DispatchStackFrame; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000804")]
	private EventBase m_CurrentEvent; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000805")]
	private Stack<DispatchContext> m_DispatchContexts; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000806")]
	private bool m_Immediate; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x4000807")]
	private bool <processingEvents>k__BackingField; //Field offset: 0x49

	[Token(Token = "0x17000242")]
	private bool dispatchImmediately
	{
		[Address(RVA = "0x1C8151C", Offset = "0x1C8151C", Length = "0x20")]
		[Token(Token = "0x6000C9A")]
		private get { } //Length: 32
	}

	[Token(Token = "0x17000241")]
	internal PointerDispatchState pointerState
	{
		[Address(RVA = "0x1C81374", Offset = "0x1C81374", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C97")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000243")]
	private bool processingEvents
	{
		[Address(RVA = "0x1C8153C", Offset = "0x1C8153C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C9B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C82174", Offset = "0x1C82174", Length = "0x110")]
	[Token(Token = "0x6000CA2")]
	private static EventDispatcher() { }

	[Address(RVA = "0x1C813CC", Offset = "0x1C813CC", Length = "0x150")]
	[Obsolete("Please use EventDispatcher.CreateDefault().")]
	[Token(Token = "0x6000C99")]
	internal EventDispatcher() { }

	[Address(RVA = "0x1C81118", Offset = "0x1C81118", Length = "0x14")]
	[Token(Token = "0x6000C9E")]
	internal void CloseGate() { }

	[Address(RVA = "0x1C8137C", Offset = "0x1C8137C", Length = "0x50")]
	[Token(Token = "0x6000C98")]
	internal static EventDispatcher CreateDefault() { }

	[Address(RVA = "0x1C81544", Offset = "0x1C81544", Length = "0x170")]
	[Token(Token = "0x6000C9C")]
	internal void Dispatch(EventBase evt, BaseVisualElementPanel panel, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1C8151C", Offset = "0x1C8151C", Length = "0x20")]
	[Token(Token = "0x6000C9A")]
	private bool get_dispatchImmediately() { }

	[Address(RVA = "0x1C81374", Offset = "0x1C81374", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C97")]
	internal PointerDispatchState get_pointerState() { }

	[Address(RVA = "0x1C819D4", Offset = "0x1C819D4", Length = "0x410")]
	[Token(Token = "0x6000C9D")]
	private bool HandleRecursiveState(EventBase evt) { }

	[Address(RVA = "0x1C81140", Offset = "0x1C81140", Length = "0x190")]
	[Token(Token = "0x6000C9F")]
	internal void OpenGate() { }

	[Address(RVA = "0x1C81754", Offset = "0x1C81754", Length = "0x280")]
	[Token(Token = "0x6000CA1")]
	private void ProcessEvent(EventBase evt, BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C81DE4", Offset = "0x1C81DE4", Length = "0x384")]
	[Token(Token = "0x6000CA0")]
	private void ProcessEventQueue() { }

	[Address(RVA = "0x1C8153C", Offset = "0x1C8153C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C9B")]
	private void set_processingEvents(bool value) { }

}

