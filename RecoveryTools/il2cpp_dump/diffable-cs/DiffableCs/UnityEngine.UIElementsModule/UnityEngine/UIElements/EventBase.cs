namespace UnityEngine.UIElements;

[Token(Token = "0x20001C8")]
public abstract class EventBase : IDisposable
{
	[Flags]
	[Token(Token = "0x20001C9")]
	public enum EventPropagation
	{
		None = 0,
		Bubbles = 1,
		TricklesDown = 2,
		SkipDisabledElements = 4,
		BubblesOrTricklesDown = 3,
	}

	[Flags]
	[Token(Token = "0x20001CA")]
	private enum LifeCycleStatus
	{
		None = 0,
		PropagationStopped = 1,
		ImmediatePropagationStopped = 2,
		Dispatching = 4,
		Pooled = 8,
		IMGUIEventIsValid = 16,
		PropagateToIMGUI = 32,
		Dispatched = 64,
		Processed = 128,
		ProcessedByFocusController = 256,
	}

	[Token(Token = "0x400081E")]
	private static long s_LastTypeId; //Field offset: 0x0
	[Token(Token = "0x4000820")]
	private static ulong s_NextEventId; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400081F")]
	private readonly int <eventCategories>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000821")]
	private long <timestamp>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000822")]
	private ulong <eventId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000823")]
	private ulong <triggerEventId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000824")]
	private EventPropagation <propagation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000825")]
	private LifeCycleStatus <lifeCycleStatus>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000826")]
	private VisualElement <elementTarget>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000827")]
	private PropagationPhase <propagationPhase>k__BackingField; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000828")]
	private IEventHandler m_CurrentTarget; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000829")]
	private Event m_ImguiEvent; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400082A")]
	private Vector2 <originalMousePosition>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000250")]
	public bool bubbles
	{
		[Address(RVA = "0x1C84A44", Offset = "0x1C84A44", Length = "0xC")]
		[Token(Token = "0x6000CFE")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84A50", Offset = "0x1C84A50", Length = "0x10")]
		[Token(Token = "0x6000CFF")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000253")]
	internal bool bubblesOrTricklesDown
	{
		[Address(RVA = "0x1C84AB8", Offset = "0x1C84AB8", Length = "0x10")]
		[Token(Token = "0x6000D04")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000259")]
	public internal override IEventHandler currentTarget
	{
		[Address(RVA = "0x1C84BC4", Offset = "0x1C84BC4", Length = "0x8")]
		[Token(Token = "0x6000D10")]
		 get { } //Length: 8
		[Address(RVA = "0x1C84BCC", Offset = "0x1C84BCC", Length = "0xE8")]
		[Token(Token = "0x6000D11")]
		internal set { } //Length: 232
	}

	[Token(Token = "0x1700025A")]
	public internal bool dispatch
	{
		[Address(RVA = "0x1C84CB4", Offset = "0x1C84CB4", Length = "0xC")]
		[Token(Token = "0x6000D12")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84CC0", Offset = "0x1C84CC0", Length = "0x20")]
		[Token(Token = "0x6000D13")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x1700025B")]
	private bool dispatched
	{
		[Address(RVA = "0x1C84D00", Offset = "0x1C84D00", Length = "0xC")]
		[Token(Token = "0x6000D15")]
		private get { } //Length: 12
		[Address(RVA = "0x1C84CE0", Offset = "0x1C84CE0", Length = "0x20")]
		[Token(Token = "0x6000D16")]
		private set { } //Length: 32
	}

	[Token(Token = "0x17000254")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement elementTarget
	{
		[Address(RVA = "0x1C84AC8", Offset = "0x1C84AC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D05")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C84AD0", Offset = "0x1C84AD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D06")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700024A")]
	internal int eventCategories
	{
		[Address(RVA = "0x1C84964", Offset = "0x1C84964", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CEE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700024C")]
	internal ulong eventId
	{
		[Address(RVA = "0x1C8497C", Offset = "0x1C8497C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF1")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C84984", Offset = "0x1C84984", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF2")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000249")]
	public override long eventTypeId
	{
		[Address(RVA = "0x1C8495C", Offset = "0x1C8495C", Length = "0x8")]
		[Token(Token = "0x6000CED")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000260")]
	public Event imguiEvent
	{
		[Address(RVA = "0x1C8173C", Offset = "0x1C8173C", Length = "0x18")]
		[Token(Token = "0x6000D1F")]
		 get { } //Length: 24
		[Address(RVA = "0x1C84D9C", Offset = "0x1C84D9C", Length = "0xB0")]
		[Token(Token = "0x6000D20")]
		 set { } //Length: 176
	}

	[Token(Token = "0x1700025F")]
	private bool imguiEventIsValid
	{
		[Address(RVA = "0x1C84D70", Offset = "0x1C84D70", Length = "0xC")]
		[Token(Token = "0x6000D1D")]
		private get { } //Length: 12
		[Address(RVA = "0x1C84D7C", Offset = "0x1C84D7C", Length = "0x20")]
		[Token(Token = "0x6000D1E")]
		private set { } //Length: 32
	}

	[Token(Token = "0x17000257")]
	public private bool isImmediatePropagationStopped
	{
		[Address(RVA = "0x1C84B80", Offset = "0x1C84B80", Length = "0xC")]
		[Token(Token = "0x6000D0C")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84B8C", Offset = "0x1C84B8C", Length = "0x20")]
		[Token(Token = "0x6000D0D")]
		private set { } //Length: 32
	}

	[Token(Token = "0x17000256")]
	public private bool isPropagationStopped
	{
		[Address(RVA = "0x1C82168", Offset = "0x1C82168", Length = "0xC")]
		[Token(Token = "0x6000D09")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84B60", Offset = "0x1C84B60", Length = "0x10")]
		[Token(Token = "0x6000D0A")]
		private set { } //Length: 16
	}

	[Token(Token = "0x1700024F")]
	private LifeCycleStatus lifeCycleStatus
	{
		[Address(RVA = "0x1C849AC", Offset = "0x1C849AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF7")]
		private get { } //Length: 8
		[Address(RVA = "0x1C849B4", Offset = "0x1C849B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000261")]
	public private Vector2 originalMousePosition
	{
		[Address(RVA = "0x1C84E4C", Offset = "0x1C84E4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D21")]
		 get { } //Length: 8
		[Address(RVA = "0x1C84E54", Offset = "0x1C84E54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D22")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000262")]
	protected bool pooled
	{
		[Address(RVA = "0x1C84FC8", Offset = "0x1C84FC8", Length = "0xC")]
		[Token(Token = "0x6000D27")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84F48", Offset = "0x1C84F48", Length = "0x20")]
		[Token(Token = "0x6000D28")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700025C")]
	internal bool processed
	{
		[Address(RVA = "0x1C84D0C", Offset = "0x1C84D0C", Length = "0xC")]
		[Token(Token = "0x6000D17")]
		internal get { } //Length: 12
		[Address(RVA = "0x1C849EC", Offset = "0x1C849EC", Length = "0x20")]
		[Token(Token = "0x6000D18")]
		private set { } //Length: 32
	}

	[Token(Token = "0x1700025D")]
	internal bool processedByFocusController
	{
		[Address(RVA = "0x1C84D18", Offset = "0x1C84D18", Length = "0xC")]
		[Token(Token = "0x6000D19")]
		internal get { } //Length: 12
		[Address(RVA = "0x1C84D24", Offset = "0x1C84D24", Length = "0x20")]
		[Token(Token = "0x6000D1A")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x1700025E")]
	internal bool propagateToIMGUI
	{
		[Address(RVA = "0x1C84D44", Offset = "0x1C84D44", Length = "0xC")]
		[Token(Token = "0x6000D1B")]
		internal get { } //Length: 12
		[Address(RVA = "0x1C84D50", Offset = "0x1C84D50", Length = "0x20")]
		[Token(Token = "0x6000D1C")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x1700024E")]
	internal EventPropagation propagation
	{
		[Address(RVA = "0x1C8499C", Offset = "0x1C8499C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF5")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C849A4", Offset = "0x1C849A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF6")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000258")]
	internal PropagationPhase propagationPhase
	{
		[Address(RVA = "0x1C84BBC", Offset = "0x1C84BBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D0F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000252")]
	internal bool skipDisabledElements
	{
		[Address(RVA = "0x1C84A8C", Offset = "0x1C84A8C", Length = "0xC")]
		[Token(Token = "0x6000D02")]
		internal get { } //Length: 12
		[Address(RVA = "0x1C84A98", Offset = "0x1C84A98", Length = "0x20")]
		[Token(Token = "0x6000D03")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x17000255")]
	public IEventHandler target
	{
		[Address(RVA = "0x1C84AD8", Offset = "0x1C84AD8", Length = "0x8")]
		[Token(Token = "0x6000D07")]
		 get { } //Length: 8
		[Address(RVA = "0x1C84AE0", Offset = "0x1C84AE0", Length = "0x80")]
		[Token(Token = "0x6000D08")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700024B")]
	public private long timestamp
	{
		[Address(RVA = "0x1C8496C", Offset = "0x1C8496C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CEF")]
		 get { } //Length: 8
		[Address(RVA = "0x1C84974", Offset = "0x1C84974", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000251")]
	public bool tricklesDown
	{
		[Address(RVA = "0x1C84A60", Offset = "0x1C84A60", Length = "0xC")]
		[Token(Token = "0x6000D00")]
		 get { } //Length: 12
		[Address(RVA = "0x1C84A6C", Offset = "0x1C84A6C", Length = "0x20")]
		[Token(Token = "0x6000D01")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700024D")]
	private ulong triggerEventId
	{
		[Address(RVA = "0x1C8498C", Offset = "0x1C8498C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000CF3")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C84F68", Offset = "0x1C84F68", Length = "0x28")]
	[Token(Token = "0x6000D25")]
	protected EventBase() { }

	[Address(RVA = "0x1C84F90", Offset = "0x1C84F90", Length = "0x38")]
	[Token(Token = "0x6000D26")]
	internal EventBase(EventCategory category) { }

	[Token(Token = "0x6000D29")]
	internal abstract void Acquire() { }

	[Address(RVA = "0x1C84A0C", Offset = "0x1C84A0C", Length = "0x4")]
	[Token(Token = "0x6000CFD")]
	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[Token(Token = "0x6000D2A")]
	public abstract void Dispose() { }

	[Address(RVA = "0x1C84A44", Offset = "0x1C84A44", Length = "0xC")]
	[Token(Token = "0x6000CFE")]
	public bool get_bubbles() { }

	[Address(RVA = "0x1C84AB8", Offset = "0x1C84AB8", Length = "0x10")]
	[Token(Token = "0x6000D04")]
	internal bool get_bubblesOrTricklesDown() { }

	[Address(RVA = "0x1C84BC4", Offset = "0x1C84BC4", Length = "0x8")]
	[Token(Token = "0x6000D10")]
	public override IEventHandler get_currentTarget() { }

	[Address(RVA = "0x1C84CB4", Offset = "0x1C84CB4", Length = "0xC")]
	[Token(Token = "0x6000D12")]
	public bool get_dispatch() { }

	[Address(RVA = "0x1C84D00", Offset = "0x1C84D00", Length = "0xC")]
	[Token(Token = "0x6000D15")]
	private bool get_dispatched() { }

	[Address(RVA = "0x1C84AC8", Offset = "0x1C84AC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D05")]
	internal VisualElement get_elementTarget() { }

	[Address(RVA = "0x1C84964", Offset = "0x1C84964", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CEE")]
	internal int get_eventCategories() { }

	[Address(RVA = "0x1C8497C", Offset = "0x1C8497C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF1")]
	internal ulong get_eventId() { }

	[Address(RVA = "0x1C8495C", Offset = "0x1C8495C", Length = "0x8")]
	[Token(Token = "0x6000CED")]
	public override long get_eventTypeId() { }

	[Address(RVA = "0x1C8173C", Offset = "0x1C8173C", Length = "0x18")]
	[Token(Token = "0x6000D1F")]
	public Event get_imguiEvent() { }

	[Address(RVA = "0x1C84D70", Offset = "0x1C84D70", Length = "0xC")]
	[Token(Token = "0x6000D1D")]
	private bool get_imguiEventIsValid() { }

	[Address(RVA = "0x1C84B80", Offset = "0x1C84B80", Length = "0xC")]
	[Token(Token = "0x6000D0C")]
	public bool get_isImmediatePropagationStopped() { }

	[Address(RVA = "0x1C82168", Offset = "0x1C82168", Length = "0xC")]
	[Token(Token = "0x6000D09")]
	public bool get_isPropagationStopped() { }

	[Address(RVA = "0x1C849AC", Offset = "0x1C849AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF7")]
	private LifeCycleStatus get_lifeCycleStatus() { }

	[Address(RVA = "0x1C84E4C", Offset = "0x1C84E4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D21")]
	public Vector2 get_originalMousePosition() { }

	[Address(RVA = "0x1C84FC8", Offset = "0x1C84FC8", Length = "0xC")]
	[Token(Token = "0x6000D27")]
	protected bool get_pooled() { }

	[Address(RVA = "0x1C84D0C", Offset = "0x1C84D0C", Length = "0xC")]
	[Token(Token = "0x6000D17")]
	internal bool get_processed() { }

	[Address(RVA = "0x1C84D18", Offset = "0x1C84D18", Length = "0xC")]
	[Token(Token = "0x6000D19")]
	internal bool get_processedByFocusController() { }

	[Address(RVA = "0x1C84D44", Offset = "0x1C84D44", Length = "0xC")]
	[Token(Token = "0x6000D1B")]
	internal bool get_propagateToIMGUI() { }

	[Address(RVA = "0x1C8499C", Offset = "0x1C8499C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF5")]
	internal EventPropagation get_propagation() { }

	[Address(RVA = "0x1C84A8C", Offset = "0x1C84A8C", Length = "0xC")]
	[Token(Token = "0x6000D02")]
	internal bool get_skipDisabledElements() { }

	[Address(RVA = "0x1C84AD8", Offset = "0x1C84AD8", Length = "0x8")]
	[Token(Token = "0x6000D07")]
	public IEventHandler get_target() { }

	[Address(RVA = "0x1C8496C", Offset = "0x1C8496C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CEF")]
	public long get_timestamp() { }

	[Address(RVA = "0x1C84A60", Offset = "0x1C84A60", Length = "0xC")]
	[Token(Token = "0x6000D00")]
	public bool get_tricklesDown() { }

	[Address(RVA = "0x1C84E5C", Offset = "0x1C84E5C", Length = "0x4")]
	[Token(Token = "0x6000D23")]
	protected override void Init() { }

	[Address(RVA = "0x1C84E60", Offset = "0x1C84E60", Length = "0xE8")]
	[Token(Token = "0x6000D24")]
	private void LocalInit() { }

	[Address(RVA = "0x1C816B4", Offset = "0x1C816B4", Length = "0x88")]
	[Token(Token = "0x6000D14")]
	internal void MarkReceivedByDispatcher() { }

	[Address(RVA = "0x1C849C4", Offset = "0x1C849C4", Length = "0x28")]
	[Token(Token = "0x6000CFC")]
	protected private override void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1C849C0", Offset = "0x1C849C0", Length = "0x4")]
	[Obsolete("Override PostDispatch(IPanel panel) instead.")]
	[Token(Token = "0x6000CFB")]
	protected override void PostDispatch() { }

	[Address(RVA = "0x1C82498", Offset = "0x1C82498", Length = "0xC")]
	[Token(Token = "0x6000CFA")]
	protected private override void PreDispatch(IPanel panel) { }

	[Address(RVA = "0x1C849BC", Offset = "0x1C849BC", Length = "0x4")]
	[Obsolete("Override PreDispatch(IPanel panel) instead.")]
	[Token(Token = "0x6000CF9")]
	protected override void PreDispatch() { }

	[Address(RVA = "0x1C8490C", Offset = "0x1C8490C", Length = "0x50")]
	[Token(Token = "0x6000CEC")]
	protected static long RegisterEventType() { }

	[Address(RVA = "0x1C84A50", Offset = "0x1C84A50", Length = "0x10")]
	[Token(Token = "0x6000CFF")]
	protected void set_bubbles(bool value) { }

	[Address(RVA = "0x1C84BCC", Offset = "0x1C84BCC", Length = "0xE8")]
	[Token(Token = "0x6000D11")]
	internal override void set_currentTarget(IEventHandler value) { }

	[Address(RVA = "0x1C84CC0", Offset = "0x1C84CC0", Length = "0x20")]
	[Token(Token = "0x6000D13")]
	internal void set_dispatch(bool value) { }

	[Address(RVA = "0x1C84CE0", Offset = "0x1C84CE0", Length = "0x20")]
	[Token(Token = "0x6000D16")]
	private void set_dispatched(bool value) { }

	[Address(RVA = "0x1C84AD0", Offset = "0x1C84AD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D06")]
	internal void set_elementTarget(VisualElement value) { }

	[Address(RVA = "0x1C84984", Offset = "0x1C84984", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF2")]
	private void set_eventId(ulong value) { }

	[Address(RVA = "0x1C84D9C", Offset = "0x1C84D9C", Length = "0xB0")]
	[Token(Token = "0x6000D20")]
	protected void set_imguiEvent(Event value) { }

	[Address(RVA = "0x1C84D7C", Offset = "0x1C84D7C", Length = "0x20")]
	[Token(Token = "0x6000D1E")]
	private void set_imguiEventIsValid(bool value) { }

	[Address(RVA = "0x1C84B8C", Offset = "0x1C84B8C", Length = "0x20")]
	[Token(Token = "0x6000D0D")]
	private void set_isImmediatePropagationStopped(bool value) { }

	[Address(RVA = "0x1C84B60", Offset = "0x1C84B60", Length = "0x10")]
	[Token(Token = "0x6000D0A")]
	private void set_isPropagationStopped(bool value) { }

	[Address(RVA = "0x1C849B4", Offset = "0x1C849B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF8")]
	private void set_lifeCycleStatus(LifeCycleStatus value) { }

	[Address(RVA = "0x1C84E54", Offset = "0x1C84E54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D22")]
	private void set_originalMousePosition(Vector2 value) { }

	[Address(RVA = "0x1C84F48", Offset = "0x1C84F48", Length = "0x20")]
	[Token(Token = "0x6000D28")]
	protected void set_pooled(bool value) { }

	[Address(RVA = "0x1C849EC", Offset = "0x1C849EC", Length = "0x20")]
	[Token(Token = "0x6000D18")]
	private void set_processed(bool value) { }

	[Address(RVA = "0x1C84D24", Offset = "0x1C84D24", Length = "0x20")]
	[Token(Token = "0x6000D1A")]
	internal void set_processedByFocusController(bool value) { }

	[Address(RVA = "0x1C84D50", Offset = "0x1C84D50", Length = "0x20")]
	[Token(Token = "0x6000D1C")]
	internal void set_propagateToIMGUI(bool value) { }

	[Address(RVA = "0x1C849A4", Offset = "0x1C849A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF6")]
	internal void set_propagation(EventPropagation value) { }

	[Address(RVA = "0x1C84BBC", Offset = "0x1C84BBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D0F")]
	internal void set_propagationPhase(PropagationPhase value) { }

	[Address(RVA = "0x1C84A98", Offset = "0x1C84A98", Length = "0x20")]
	[Token(Token = "0x6000D03")]
	internal void set_skipDisabledElements(bool value) { }

	[Address(RVA = "0x1C84AE0", Offset = "0x1C84AE0", Length = "0x80")]
	[Token(Token = "0x6000D08")]
	public void set_target(IEventHandler value) { }

	[Address(RVA = "0x1C84974", Offset = "0x1C84974", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF0")]
	private void set_timestamp(long value) { }

	[Address(RVA = "0x1C84A6C", Offset = "0x1C84A6C", Length = "0x20")]
	[Token(Token = "0x6000D01")]
	protected void set_tricklesDown(bool value) { }

	[Address(RVA = "0x1C8498C", Offset = "0x1C8498C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CF3")]
	private void set_triggerEventId(ulong value) { }

	[Address(RVA = "0x1C84994", Offset = "0x1C84994", Length = "0x8")]
	[Token(Token = "0x6000CF4")]
	internal void SetTriggerEventId(ulong id) { }

	[Address(RVA = "0x1C84BAC", Offset = "0x1C84BAC", Length = "0x10")]
	[Token(Token = "0x6000D0E")]
	public void StopImmediatePropagation() { }

	[Address(RVA = "0x1C84B70", Offset = "0x1C84B70", Length = "0x10")]
	[Token(Token = "0x6000D0B")]
	public void StopPropagation() { }

}

