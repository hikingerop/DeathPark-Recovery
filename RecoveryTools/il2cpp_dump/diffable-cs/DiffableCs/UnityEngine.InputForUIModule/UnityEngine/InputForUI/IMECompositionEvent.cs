namespace UnityEngine.InputForUI;

[Token(Token = "0x200000F")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct IMECompositionEvent : IEventProperties
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400004C")]
	public string compositionString; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400004D")]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004E")]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400004F")]
	private uint <playerId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000050")]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700001B")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9A5D0", Offset = "0x1A9A5D0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000033")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9A5D8", Offset = "0x1A9A5D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000034")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A9A5B8", Offset = "0x1A9A5B8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9A5C0", Offset = "0x1A9A5C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public uint playerId
	{
		[Address(RVA = "0x1A9A5C8", Offset = "0x1A9A5C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public DiscreteTime timestamp
	{
		[Address(RVA = "0x1A9A5B0", Offset = "0x1A9A5B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A9A5D0", Offset = "0x1A9A5D0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000033")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A9A5B8", Offset = "0x1A9A5B8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000030")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A9A5D8", Offset = "0x1A9A5D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000034")]
	public void set_eventModifiers(EventModifiers value) { }

	[Address(RVA = "0x1A9A5C0", Offset = "0x1A9A5C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000031")]
	public void set_eventSource(EventSource value) { }

	[Address(RVA = "0x1A9A5C8", Offset = "0x1A9A5C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000032")]
	public void set_playerId(uint value) { }

	[Address(RVA = "0x1A9A5B0", Offset = "0x1A9A5B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	public void set_timestamp(DiscreteTime value) { }

	[Address(RVA = "0x1A9A5E0", Offset = "0x1A9A5E0", Length = "0x6C")]
	[Token(Token = "0x6000035")]
	public virtual string ToString() { }

}

