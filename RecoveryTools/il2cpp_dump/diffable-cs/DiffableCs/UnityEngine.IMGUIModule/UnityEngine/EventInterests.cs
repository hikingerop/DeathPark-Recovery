namespace UnityEngine;

[Token(Token = "0x2000007")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct EventInterests
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003A")]
	private bool <wantsMouseMove>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x400003B")]
	private bool <wantsMouseEnterLeaveWindow>k__BackingField; //Field offset: 0x1
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x400003C")]
	private bool <wantsLessLayoutEvents>k__BackingField; //Field offset: 0x2

	[Token(Token = "0x17000020")]
	public bool wantsLessLayoutEvents
	{
		[Address(RVA = "0x1A7D9D0", Offset = "0x1A7D9D0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public bool wantsMouseEnterLeaveWindow
	{
		[Address(RVA = "0x1A7D9C0", Offset = "0x1A7D9C0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600005C")]
		 get { } //Length: 8
		[Address(RVA = "0x1A7D9C8", Offset = "0x1A7D9C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public bool wantsMouseMove
	{
		[Address(RVA = "0x1A7D9B0", Offset = "0x1A7D9B0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600005A")]
		 get { } //Length: 8
		[Address(RVA = "0x1A7D9B8", Offset = "0x1A7D9B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A7D9D0", Offset = "0x1A7D9D0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600005E")]
	public bool get_wantsLessLayoutEvents() { }

	[Address(RVA = "0x1A7D9C0", Offset = "0x1A7D9C0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600005C")]
	public bool get_wantsMouseEnterLeaveWindow() { }

	[Address(RVA = "0x1A7D9B0", Offset = "0x1A7D9B0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600005A")]
	public bool get_wantsMouseMove() { }

	[Address(RVA = "0x1A7D9C8", Offset = "0x1A7D9C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005D")]
	public void set_wantsMouseEnterLeaveWindow(bool value) { }

	[Address(RVA = "0x1A7D9B8", Offset = "0x1A7D9B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	public void set_wantsMouseMove(bool value) { }

	[Address(RVA = "0x1A7D9D8", Offset = "0x1A7D9D8", Length = "0x30")]
	[Token(Token = "0x600005F")]
	public bool WantsEvent(EventType type) { }

	[Address(RVA = "0x1A7DA08", Offset = "0x1A7DA08", Length = "0xF4")]
	[Token(Token = "0x6000060")]
	public bool WantsLayoutPass(EventType type) { }

}

