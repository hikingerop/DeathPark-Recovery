namespace UnityEngine.InputForUI;

[Token(Token = "0x200001C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct TextInputEvent : IEventProperties
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009D")]
	public char character; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400009E")]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009F")]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000A0")]
	private uint <playerId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A1")]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000030")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9BC28", Offset = "0x1A9BC28", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600006A")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9BC30", Offset = "0x1A9BC30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A9BC10", Offset = "0x1A9BC10", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000067")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9BC18", Offset = "0x1A9BC18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000068")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public uint playerId
	{
		[Address(RVA = "0x1A9BC20", Offset = "0x1A9BC20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000069")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public DiscreteTime timestamp
	{
		[Address(RVA = "0x1A9BC08", Offset = "0x1A9BC08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000066")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A9BC28", Offset = "0x1A9BC28", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600006A")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A9BC10", Offset = "0x1A9BC10", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000067")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A9BC30", Offset = "0x1A9BC30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006B")]
	public void set_eventModifiers(EventModifiers value) { }

	[Address(RVA = "0x1A9BC18", Offset = "0x1A9BC18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000068")]
	public void set_eventSource(EventSource value) { }

	[Address(RVA = "0x1A9BC20", Offset = "0x1A9BC20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000069")]
	public void set_playerId(uint value) { }

	[Address(RVA = "0x1A9BC08", Offset = "0x1A9BC08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000066")]
	public void set_timestamp(DiscreteTime value) { }

	[Address(RVA = "0x1A9BC38", Offset = "0x1A9BC38", Length = "0xB8")]
	[Token(Token = "0x600006C")]
	public virtual string ToString() { }

}

