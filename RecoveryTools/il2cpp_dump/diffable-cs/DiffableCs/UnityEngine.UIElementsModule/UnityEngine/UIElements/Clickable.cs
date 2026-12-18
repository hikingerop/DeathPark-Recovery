namespace UnityEngine.UIElements;

[Token(Token = "0x2000050")]
public class Clickable : PointerManipulator
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017D")]
	private Action<EventBase> clickedWithEventInfo; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017E")]
	private Action clicked; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017F")]
	private readonly long m_Delay; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000180")]
	private readonly long m_Interval; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000181")]
	private bool <active>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000182")]
	private Vector2 <lastMousePosition>k__BackingField; //Field offset: 0x4C
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000183")]
	private int m_ActivePointerId; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000184")]
	private bool m_AcceptClicksIfDisabled; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000185")]
	private IVisualElementScheduledItem m_Repeater; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000186")]
	private IVisualElementScheduledItem m_PendingActivePseudoStateReset; //Field offset: 0x68

	[Token(Token = "0x14000005")]
	public event Action clicked
	{
		[Address(RVA = "0x1B3C10C", Offset = "0x1B3C10C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000249")]
		 add { } //Length: 156
		[Address(RVA = "0x1B3C1A8", Offset = "0x1B3C1A8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600024A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000004")]
	public event Action<EventBase> clickedWithEventInfo
	{
		[Address(RVA = "0x1B3BFAC", Offset = "0x1B3BFAC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000247")]
		 add { } //Length: 176
		[Address(RVA = "0x1B3C05C", Offset = "0x1B3C05C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000248")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x1700004E")]
	internal bool acceptClicksIfDisabled
	{
		[Address(RVA = "0x1B3C264", Offset = "0x1B3C264", Length = "0x8")]
		[Token(Token = "0x600024F")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B3C26C", Offset = "0x1B3C26C", Length = "0x70")]
		[Token(Token = "0x6000250")]
		internal set { } //Length: 112
	}

	[Token(Token = "0x1700004C")]
	protected bool active
	{
		[Address(RVA = "0x1B3C244", Offset = "0x1B3C244", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600024B")]
		 get { } //Length: 8
		[Address(RVA = "0x1B3C24C", Offset = "0x1B3C24C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600024C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	private InvokePolicy invokePolicy
	{
		[Address(RVA = "0x1B3C2DC", Offset = "0x1B3C2DC", Length = "0x8")]
		[Token(Token = "0x6000251")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public private Vector2 lastMousePosition
	{
		[Address(RVA = "0x1B3C254", Offset = "0x1B3C254", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600024D")]
		 get { } //Length: 8
		[Address(RVA = "0x1B3C25C", Offset = "0x1B3C25C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600024E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1B3C310", Offset = "0x1B3C310", Length = "0x88")]
	[Token(Token = "0x6000254")]
	public Clickable(Action handler) { }

	[Address(RVA = "0x1B3C398", Offset = "0x1B3C398", Length = "0x84")]
	[Token(Token = "0x6000253")]
	public Clickable(Action<EventBase> handler) { }

	[Address(RVA = "0x1B3C2E4", Offset = "0x1B3C2E4", Length = "0x2C")]
	[Token(Token = "0x6000252")]
	public Clickable(Action handler, long delay, long interval) { }

	[Address(RVA = "0x1B3C10C", Offset = "0x1B3C10C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000249")]
	public void add_clicked(Action value) { }

	[Address(RVA = "0x1B3BFAC", Offset = "0x1B3BFAC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000247")]
	public void add_clickedWithEventInfo(Action<EventBase> value) { }

	[Address(RVA = "0x1B3C51C", Offset = "0x1B3C51C", Length = "0x80")]
	[Token(Token = "0x600025E")]
	private bool ContainsPointer(int pointerId) { }

	[Address(RVA = "0x1B3C264", Offset = "0x1B3C264", Length = "0x8")]
	[Token(Token = "0x600024F")]
	internal bool get_acceptClicksIfDisabled() { }

	[Address(RVA = "0x1B3C244", Offset = "0x1B3C244", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600024B")]
	protected bool get_active() { }

	[Address(RVA = "0x1B3C2DC", Offset = "0x1B3C2DC", Length = "0x8")]
	[Token(Token = "0x6000251")]
	private InvokePolicy get_invokePolicy() { }

	[Address(RVA = "0x1B3C254", Offset = "0x1B3C254", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600024D")]
	public Vector2 get_lastMousePosition() { }

	[Address(RVA = "0x1B3C59C", Offset = "0x1B3C59C", Length = "0x58")]
	[Token(Token = "0x600025F")]
	protected void Invoke(EventBase evt) { }

	[Address(RVA = "0x1B3C4F8", Offset = "0x1B3C4F8", Length = "0x24")]
	[Token(Token = "0x6000256")]
	private bool IsRepeatable() { }

	[Address(RVA = "0x1B3CD74", Offset = "0x1B3CD74", Length = "0x80")]
	[Token(Token = "0x600025C")]
	private void OnPointerCancel(PointerCancelEvent evt) { }

	[Address(RVA = "0x1B3CDF4", Offset = "0x1B3CDF4", Length = "0x6C")]
	[Token(Token = "0x600025D")]
	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	[Address(RVA = "0x1B3CBF0", Offset = "0x1B3CBF0", Length = "0x88")]
	[Token(Token = "0x6000259")]
	protected void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1B3CC78", Offset = "0x1B3CC78", Length = "0x6C")]
	[Token(Token = "0x600025A")]
	protected void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1B3CCE4", Offset = "0x1B3CCE4", Length = "0x90")]
	[Token(Token = "0x600025B")]
	protected void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1B3C41C", Offset = "0x1B3C41C", Length = "0xDC")]
	[Token(Token = "0x6000255")]
	private void OnTimer(TimerState timerState) { }

	[Address(RVA = "0x1B3D5F8", Offset = "0x1B3D5F8", Length = "0x174")]
	[Token(Token = "0x6000265")]
	protected override void ProcessCancelEvent(EventBase evt, int pointerId) { }

	[Address(RVA = "0x1B3D030", Offset = "0x1B3D030", Length = "0x388")]
	[Token(Token = "0x6000262")]
	protected override void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1B3D3B8", Offset = "0x1B3D3B8", Length = "0x88")]
	[Token(Token = "0x6000263")]
	protected override void ProcessMoveEvent(EventBase evt, Vector2 localPosition) { }

	[Address(RVA = "0x1B3D440", Offset = "0x1B3D440", Length = "0x1B8")]
	[Token(Token = "0x6000264")]
	protected override void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1B3C5F4", Offset = "0x1B3C5F4", Length = "0x2DC")]
	[Token(Token = "0x6000257")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1B3C1A8", Offset = "0x1B3C1A8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600024A")]
	public void remove_clicked(Action value) { }

	[Address(RVA = "0x1B3C05C", Offset = "0x1B3C05C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000248")]
	public void remove_clickedWithEventInfo(Action<EventBase> value) { }

	[Address(RVA = "0x1B3CBA0", Offset = "0x1B3CBA0", Length = "0x50")]
	[Token(Token = "0x6000261")]
	private void ResetActivePseudoState() { }

	[Address(RVA = "0x1B3C26C", Offset = "0x1B3C26C", Length = "0x70")]
	[Token(Token = "0x6000250")]
	internal void set_acceptClicksIfDisabled(bool value) { }

	[Address(RVA = "0x1B3C24C", Offset = "0x1B3C24C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600024C")]
	protected void set_active(bool value) { }

	[Address(RVA = "0x1B3C25C", Offset = "0x1B3C25C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600024E")]
	private void set_lastMousePosition(Vector2 value) { }

	[Address(RVA = "0x1B3CE60", Offset = "0x1B3CE60", Length = "0x1D0")]
	[Token(Token = "0x6000260")]
	internal void SimulateSingleClick(EventBase evt, int delayMs = 100) { }

	[Address(RVA = "0x1B3C8D0", Offset = "0x1B3C8D0", Length = "0x2D0")]
	[Token(Token = "0x6000258")]
	protected virtual void UnregisterCallbacksFromTarget() { }

}

