namespace UnityEngine.InputForUI;

[Token(Token = "0x2000018")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct PointerEvent : IEventProperties
{
	[Flags]
	[Token(Token = "0x200001A")]
	internal enum Button
	{
		None = 0,
		Primary = 1,
		FingerInTouch = 1,
		PenTipInTouch = 1,
		PenEraserInTouch = 2,
		PenBarrelButton = 4,
		MouseLeft = 1,
		MouseRight = 2,
		MouseMiddle = 4,
		MouseForward = 8,
		MouseBack = 16,
	}

	[Token(Token = "0x200001B")]
	internal struct ButtonsState
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009C")]
		private uint _state; //Field offset: 0x0

		[Address(RVA = "0x1A9BB78", Offset = "0x1A9BB78", Length = "0x10")]
		[Token(Token = "0x6000063")]
		public bool Get(Button button) { }

		[Address(RVA = "0x1A9BB88", Offset = "0x1A9BB88", Length = "0x8")]
		[Token(Token = "0x6000064")]
		public void Reset() { }

		[Address(RVA = "0x1A9BB5C", Offset = "0x1A9BB5C", Length = "0x1C")]
		[Token(Token = "0x6000062")]
		public void Set(Button button, bool pressed) { }

		[Address(RVA = "0x1A9BB90", Offset = "0x1A9BB90", Length = "0x78")]
		[Token(Token = "0x6000065")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000019")]
	internal enum Type
	{
		PointerMoved = 1,
		Scroll = 2,
		ButtonPressed = 3,
		ButtonReleased = 4,
		State = 5,
		TouchCanceled = 6,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000078")]
	public Type type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000079")]
	public int pointerIndex; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400007A")]
	public Vector2 position; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400007B")]
	public Vector2 deltaPosition; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007C")]
	public Vector2 scroll; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007D")]
	public int displayIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400007E")]
	public Vector2 tilt; //Field offset: 0x24
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400007F")]
	public float twist; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000080")]
	public float pressure; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000081")]
	public bool isInverted; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000082")]
	public Button button; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000083")]
	public ButtonsState buttonsState; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000084")]
	public int clickCount; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000085")]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000086")]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000087")]
	private uint <playerId>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000088")]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000028")]
	public float altitude
	{
		[Address(RVA = "0x1A9AFF4", Offset = "0x1A9AFF4", Length = "0x3C")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000027")]
	public float azimuth
	{
		[Address(RVA = "0x1A9AF44", Offset = "0x1A9AF44", Length = "0x8")]
		[Token(Token = "0x6000057")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9B094", Offset = "0x1A9B094", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9B09C", Offset = "0x1A9B09C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A9B07C", Offset = "0x1A9B07C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600005B")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9B084", Offset = "0x1A9B084", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	public bool isPrimaryPointer
	{
		[Address(RVA = "0x1A9AF34", Offset = "0x1A9AF34", Length = "0x10")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700002B")]
	public uint playerId
	{
		[Address(RVA = "0x1A9B08C", Offset = "0x1A9B08C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public override DiscreteTime timestamp
	{
		[Address(RVA = "0x1A9B06C", Offset = "0x1A9B06C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000059")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9B074", Offset = "0x1A9B074", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A9BB48", Offset = "0x1A9BB48", Length = "0x14")]
	[Token(Token = "0x6000061")]
	internal static Button ButtonFromButtonIndex(int index) { }

	[Address(RVA = "0x1A9AFF4", Offset = "0x1A9AFF4", Length = "0x3C")]
	[Token(Token = "0x6000058")]
	public float get_altitude() { }

	[Address(RVA = "0x1A9AF44", Offset = "0x1A9AF44", Length = "0x8")]
	[Token(Token = "0x6000057")]
	public float get_azimuth() { }

	[Address(RVA = "0x1A9B094", Offset = "0x1A9B094", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600005E")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A9B07C", Offset = "0x1A9B07C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600005B")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A9AF34", Offset = "0x1A9AF34", Length = "0x10")]
	[Token(Token = "0x6000056")]
	public bool get_isPrimaryPointer() { }

	[Address(RVA = "0x1A9B06C", Offset = "0x1A9B06C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000059")]
	public override DiscreteTime get_timestamp() { }

	[Address(RVA = "0x1A9B09C", Offset = "0x1A9B09C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005F")]
	public void set_eventModifiers(EventModifiers value) { }

	[Address(RVA = "0x1A9B084", Offset = "0x1A9B084", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005C")]
	public void set_eventSource(EventSource value) { }

	[Address(RVA = "0x1A9B08C", Offset = "0x1A9B08C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005D")]
	public void set_playerId(uint value) { }

	[Address(RVA = "0x1A9B074", Offset = "0x1A9B074", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005A")]
	public void set_timestamp(DiscreteTime value) { }

	[Address(RVA = "0x1A9B0A4", Offset = "0x1A9B0A4", Length = "0xAA4")]
	[Token(Token = "0x6000060")]
	public virtual string ToString() { }

}

