namespace UnityEngine.UIElements;

[Token(Token = "0x200004C")]
internal class ClampedDragger : Clickable
{
	[Flags]
	[Token(Token = "0x200004D")]
	internal enum DragDirection
	{
		None = 0,
		LowToHigh = 1,
		HighToLow = 2,
		Free = 4,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400016D")]
	private Action dragging; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400016E")]
	private Action draggingEnded; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400016F")]
	private DragDirection<T> <dragDirection>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000170")]
	private BaseSlider<T> <slider>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000171")]
	private Vector2 <startMousePosition>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x14000002")]
	public event Action dragging
	{
		[Address(RVA = "0xFA44A0", Offset = "0xFA44A0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600022D")]
		 add { } //Length: 156
		[Address(RVA = "0xFA453C", Offset = "0xFA453C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600022E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000003")]
	public event Action draggingEnded
	{
		[Address(RVA = "0xFA45D8", Offset = "0xFA45D8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600022F")]
		 add { } //Length: 156
		[Address(RVA = "0xFA4674", Offset = "0xFA4674", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000230")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1700004A")]
	public Vector2 delta
	{
		[Address(RVA = "0xFA4738", Offset = "0xFA4738", Length = "0x20")]
		[Token(Token = "0x6000236")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000047")]
	public DragDirection<T> dragDirection
	{
		[Address(RVA = "0xFA4710", Offset = "0xFA4710", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000231")]
		 get { } //Length: 8
		[Address(RVA = "0xFA4718", Offset = "0xFA4718", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000232")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	private BaseSlider<T> slider
	{
		[Address(RVA = "0xFA4720", Offset = "0xFA4720", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000233")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public private Vector2 startMousePosition
	{
		[Address(RVA = "0xFA4728", Offset = "0xFA4728", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000234")]
		 get { } //Length: 8
		[Address(RVA = "0xFA4730", Offset = "0xFA4730", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000235")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xFA4758", Offset = "0xFA4758", Length = "0x44")]
	[Token(Token = "0x6000237")]
	public ClampedDragger`1(BaseSlider<T> slider, Action clickHandler, Action dragHandler) { }

	[Address(RVA = "0xFA44A0", Offset = "0xFA44A0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600022D")]
	public void add_dragging(Action value) { }

	[Address(RVA = "0xFA45D8", Offset = "0xFA45D8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600022F")]
	public void add_draggingEnded(Action value) { }

	[Address(RVA = "0xFA4738", Offset = "0xFA4738", Length = "0x20")]
	[Token(Token = "0x6000236")]
	public Vector2 get_delta() { }

	[Address(RVA = "0xFA4710", Offset = "0xFA4710", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000231")]
	public DragDirection<T> get_dragDirection() { }

	[Address(RVA = "0xFA4728", Offset = "0xFA4728", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000234")]
	public Vector2 get_startMousePosition() { }

	[Address(RVA = "0xFA479C", Offset = "0xFA479C", Length = "0x3C")]
	[Token(Token = "0x6000238")]
	protected virtual void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0xFA4814", Offset = "0xFA4814", Length = "0x188")]
	[Token(Token = "0x600023A")]
	protected virtual void ProcessMoveEvent(EventBase evt, Vector2 localPosition) { }

	[Address(RVA = "0xFA47D8", Offset = "0xFA47D8", Length = "0x3C")]
	[Token(Token = "0x6000239")]
	protected virtual void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0xFA453C", Offset = "0xFA453C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600022E")]
	public void remove_dragging(Action value) { }

	[Address(RVA = "0xFA4674", Offset = "0xFA4674", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000230")]
	public void remove_draggingEnded(Action value) { }

	[Address(RVA = "0xFA4718", Offset = "0xFA4718", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000232")]
	public void set_dragDirection(DragDirection<T> value) { }

	[Address(RVA = "0xFA4720", Offset = "0xFA4720", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000233")]
	private void set_slider(BaseSlider<T> value) { }

	[Address(RVA = "0xFA4730", Offset = "0xFA4730", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000235")]
	private void set_startMousePosition(Vector2 value) { }

}

