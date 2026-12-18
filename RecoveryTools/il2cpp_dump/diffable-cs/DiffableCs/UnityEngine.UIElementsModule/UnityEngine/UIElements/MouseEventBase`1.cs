namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Pointer (1))]
[Token(Token = "0x20001F4")]
public abstract class MouseEventBase : EventBase<T>, IMouseEvent, IMouseEventInternal, IPointerOrMouseEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400087D")]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400087E")]
	private Vector2 <mousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400087F")]
	private Vector2 <localMousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000880")]
	private Vector2 <mouseDelta>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000881")]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000882")]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000883")]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000884")]
	private bool <UnityEngine.UIElements.IMouseEventInternal.triggeredByOS>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000885")]
	private IPointerEvent <UnityEngine.UIElements.IMouseEventInternal.sourcePointerEvent>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700028A")]
	public override int button
	{
		[Address(RVA = "0x101D718", Offset = "0x101D718", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E1B")]
		 get { } //Length: 8
		[Address(RVA = "0x101D720", Offset = "0x101D720", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E1C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000289")]
	public override int clickCount
	{
		[Address(RVA = "0x101D708", Offset = "0x101D708", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E19")]
		 get { } //Length: 8
		[Address(RVA = "0x101D710", Offset = "0x101D710", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E1A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700028D")]
	public override bool commandKey
	{
		[Address(RVA = "0x101D744", Offset = "0x101D744", Length = "0xC")]
		[Token(Token = "0x6000E20")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700028C")]
	public override bool ctrlKey
	{
		[Address(RVA = "0x101D738", Offset = "0x101D738", Length = "0xC")]
		[Token(Token = "0x6000E1F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000292")]
	public internal virtual IEventHandler currentTarget
	{
		[Address(RVA = "0x101D968", Offset = "0x101D968", Length = "0x14")]
		[Token(Token = "0x6000E29")]
		 get { } //Length: 20
		[Address(RVA = "0x101D97C", Offset = "0x101D97C", Length = "0xB4")]
		[Token(Token = "0x6000E2A")]
		internal set { } //Length: 180
	}

	[Token(Token = "0x17000287")]
	public internal override Vector2 localMousePosition
	{
		[Address(RVA = "0x101D6E8", Offset = "0x101D6E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E15")]
		 get { } //Length: 8
		[Address(RVA = "0x101D6F0", Offset = "0x101D6F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E16")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000285")]
	public override EventModifiers modifiers
	{
		[Address(RVA = "0x101D6C8", Offset = "0x101D6C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E11")]
		 get { } //Length: 8
		[Address(RVA = "0x101D6D0", Offset = "0x101D6D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E12")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000288")]
	public override Vector2 mouseDelta
	{
		[Address(RVA = "0x101D6F8", Offset = "0x101D6F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E17")]
		 get { } //Length: 8
		[Address(RVA = "0x101D700", Offset = "0x101D700", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E18")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000286")]
	public override Vector2 mousePosition
	{
		[Address(RVA = "0x101D6D8", Offset = "0x101D6D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E13")]
		 get { } //Length: 8
		[Address(RVA = "0x101D6E0", Offset = "0x101D6E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E14")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700028B")]
	public override int pressedButtons
	{
		[Address(RVA = "0x101D728", Offset = "0x101D728", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E1D")]
		 get { } //Length: 8
		[Address(RVA = "0x101D730", Offset = "0x101D730", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E1E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700028F")]
	private override IPointerEvent UnityEngine.UIElements.IMouseEventInternal.sourcePointerEvent
	{
		[Address(RVA = "0x101D760", Offset = "0x101D760", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E23")]
		private get { } //Length: 8
		[Address(RVA = "0x101D768", Offset = "0x101D768", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E24")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700028E")]
	private override bool UnityEngine.UIElements.IMouseEventInternal.triggeredByOS
	{
		[Address(RVA = "0x101D750", Offset = "0x101D750", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E21")]
		private get { } //Length: 8
		[Address(RVA = "0x101D758", Offset = "0x101D758", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E22")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000290")]
	private override int UnityEngine.UIElements.IPointerOrMouseEvent.pointerId
	{
		[Address(RVA = "0x101D770", Offset = "0x101D770", Length = "0x58")]
		[Token(Token = "0x6000E25")]
		private get { } //Length: 88
	}

	[Token(Token = "0x17000291")]
	private override Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.position
	{
		[Address(RVA = "0x101D7C8", Offset = "0x101D7C8", Length = "0xC")]
		[Token(Token = "0x6000E26")]
		private get { } //Length: 12
	}

	[Address(RVA = "0x101EE44", Offset = "0x101EE44", Length = "0x68")]
	[Token(Token = "0x6000E32")]
	protected MouseEventBase`1() { }

	[Address(RVA = "0x101DE18", Offset = "0x101DE18", Length = "0x78")]
	[Token(Token = "0x6000E2D")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x101D718", Offset = "0x101D718", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E1B")]
	public override int get_button() { }

	[Address(RVA = "0x101D708", Offset = "0x101D708", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E19")]
	public override int get_clickCount() { }

	[Address(RVA = "0x101D744", Offset = "0x101D744", Length = "0xC")]
	[Token(Token = "0x6000E20")]
	public override bool get_commandKey() { }

	[Address(RVA = "0x101D738", Offset = "0x101D738", Length = "0xC")]
	[Token(Token = "0x6000E1F")]
	public override bool get_ctrlKey() { }

	[Address(RVA = "0x101D968", Offset = "0x101D968", Length = "0x14")]
	[Token(Token = "0x6000E29")]
	public virtual IEventHandler get_currentTarget() { }

	[Address(RVA = "0x101D6E8", Offset = "0x101D6E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E15")]
	public override Vector2 get_localMousePosition() { }

	[Address(RVA = "0x101D6C8", Offset = "0x101D6C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E11")]
	public override EventModifiers get_modifiers() { }

	[Address(RVA = "0x101D6F8", Offset = "0x101D6F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E17")]
	public override Vector2 get_mouseDelta() { }

	[Address(RVA = "0x101D6D8", Offset = "0x101D6D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E13")]
	public override Vector2 get_mousePosition() { }

	[Address(RVA = "0x101D728", Offset = "0x101D728", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E1D")]
	public override int get_pressedButtons() { }

	[Address(RVA = "0x101E794", Offset = "0x101E794", Length = "0x6B0")]
	[Token(Token = "0x6000E31")]
	protected static T GetPooled(IPointerEvent pointerEvent) { }

	[Address(RVA = "0x101E23C", Offset = "0x101E23C", Length = "0x558")]
	[Token(Token = "0x6000E30")]
	public static T GetPooled(IMouseEvent triggerEvent) { }

	[Address(RVA = "0x101E150", Offset = "0x101E150", Length = "0xEC")]
	[Token(Token = "0x6000E2F")]
	internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition) { }

	[Address(RVA = "0x101DE90", Offset = "0x101DE90", Length = "0x2C0")]
	[Token(Token = "0x6000E2E")]
	public static T GetPooled(Event systemEvent) { }

	[Address(RVA = "0x101D7D4", Offset = "0x101D7D4", Length = "0x2C")]
	[Token(Token = "0x6000E27")]
	protected virtual void Init() { }

	[Address(RVA = "0x101D800", Offset = "0x101D800", Length = "0x168")]
	[Token(Token = "0x6000E28")]
	private void LocalInit() { }

	[Address(RVA = "0x101DC4C", Offset = "0x101DC4C", Length = "0x1CC")]
	[Token(Token = "0x6000E2C")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x101DA30", Offset = "0x101DA30", Length = "0x21C")]
	[Token(Token = "0x6000E2B")]
	protected private virtual void PreDispatch(IPanel panel) { }

	[Address(RVA = "0x101D720", Offset = "0x101D720", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E1C")]
	protected void set_button(int value) { }

	[Address(RVA = "0x101D710", Offset = "0x101D710", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E1A")]
	protected void set_clickCount(int value) { }

	[Address(RVA = "0x101D97C", Offset = "0x101D97C", Length = "0xB4")]
	[Token(Token = "0x6000E2A")]
	internal virtual void set_currentTarget(IEventHandler value) { }

	[Address(RVA = "0x101D6F0", Offset = "0x101D6F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E16")]
	internal void set_localMousePosition(Vector2 value) { }

	[Address(RVA = "0x101D6D0", Offset = "0x101D6D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E12")]
	protected void set_modifiers(EventModifiers value) { }

	[Address(RVA = "0x101D700", Offset = "0x101D700", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E18")]
	protected void set_mouseDelta(Vector2 value) { }

	[Address(RVA = "0x101D6E0", Offset = "0x101D6E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E14")]
	protected void set_mousePosition(Vector2 value) { }

	[Address(RVA = "0x101D730", Offset = "0x101D730", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E1E")]
	protected void set_pressedButtons(int value) { }

	[Address(RVA = "0x101D760", Offset = "0x101D760", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E23")]
	private override IPointerEvent UnityEngine.UIElements.IMouseEventInternal.get_sourcePointerEvent() { }

	[Address(RVA = "0x101D750", Offset = "0x101D750", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E21")]
	private override bool UnityEngine.UIElements.IMouseEventInternal.get_triggeredByOS() { }

	[Address(RVA = "0x101D768", Offset = "0x101D768", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E24")]
	private override void UnityEngine.UIElements.IMouseEventInternal.set_sourcePointerEvent(IPointerEvent value) { }

	[Address(RVA = "0x101D758", Offset = "0x101D758", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E22")]
	private override void UnityEngine.UIElements.IMouseEventInternal.set_triggeredByOS(bool value) { }

	[Address(RVA = "0x101D770", Offset = "0x101D770", Length = "0x58")]
	[Token(Token = "0x6000E25")]
	private override int UnityEngine.UIElements.IPointerOrMouseEvent.get_pointerId() { }

	[Address(RVA = "0x101D7C8", Offset = "0x101D7C8", Length = "0xC")]
	[Token(Token = "0x6000E26")]
	private override Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.get_position() { }

}

