namespace UnityEngine.InputForUI;

[Token(Token = "0x2000015")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct NavigationEvent : IEventProperties
{
	[Token(Token = "0x2000017")]
	internal enum Direction
	{
		None = 0,
		Left = 1,
		Up = 2,
		Right = 3,
		Down = 4,
		Next = 5,
		Previous = 6,
	}

	[Token(Token = "0x2000016")]
	internal enum Type
	{
		Move = 1,
		Submit = 2,
		Cancel = 3,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000065")]
	public Type type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000066")]
	public Direction direction; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000067")]
	public bool shouldBeUsed; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000068")]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000069")]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400006A")]
	private uint <playerId>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400006B")]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000025")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9AD64", Offset = "0x1A9AD64", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9AD6C", Offset = "0x1A9AD6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A9AD4C", Offset = "0x1A9AD4C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600004F")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9AD54", Offset = "0x1A9AD54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public uint playerId
	{
		[Address(RVA = "0x1A9AD5C", Offset = "0x1A9AD5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public DiscreteTime timestamp
	{
		[Address(RVA = "0x1A9AD44", Offset = "0x1A9AD44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A9AEE0", Offset = "0x1A9AEE0", Length = "0x54")]
	[Token(Token = "0x6000055")]
	internal static Direction DetermineMoveDirection(Vector2 vec, float deadZone = 0.6) { }

	[Address(RVA = "0x1A9AD64", Offset = "0x1A9AD64", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000052")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A9AD4C", Offset = "0x1A9AD4C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600004F")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A9AD6C", Offset = "0x1A9AD6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	public void set_eventModifiers(EventModifiers value) { }

	[Address(RVA = "0x1A9AD54", Offset = "0x1A9AD54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	public void set_eventSource(EventSource value) { }

	[Address(RVA = "0x1A9AD5C", Offset = "0x1A9AD5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	public void set_playerId(uint value) { }

	[Address(RVA = "0x1A9AD44", Offset = "0x1A9AD44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004E")]
	public void set_timestamp(DiscreteTime value) { }

	[Address(RVA = "0x1A9AD74", Offset = "0x1A9AD74", Length = "0x16C")]
	[Token(Token = "0x6000054")]
	public virtual string ToString() { }

}

