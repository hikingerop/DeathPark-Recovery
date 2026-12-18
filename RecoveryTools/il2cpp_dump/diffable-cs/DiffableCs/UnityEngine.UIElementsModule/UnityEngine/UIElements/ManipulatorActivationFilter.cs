namespace UnityEngine.UIElements;

[Token(Token = "0x2000276")]
public struct ManipulatorActivationFilter : IEquatable<ManipulatorActivationFilter>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009B4")]
	private MouseButton <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40009B5")]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40009B6")]
	private int <clickCount>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000332")]
	public MouseButton button
	{
		[Address(RVA = "0x1CA2234", Offset = "0x1CA2234", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600112C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA223C", Offset = "0x1CA223C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600112D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000334")]
	public int clickCount
	{
		[Address(RVA = "0x1CA2254", Offset = "0x1CA2254", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001130")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000333")]
	public EventModifiers modifiers
	{
		[Address(RVA = "0x1CA2244", Offset = "0x1CA2244", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600112E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA224C", Offset = "0x1CA224C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600112F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CA225C", Offset = "0x1CA225C", Length = "0x98")]
	[Token(Token = "0x6001131")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CA22F4", Offset = "0x1CA22F4", Length = "0x34")]
	[Token(Token = "0x6001132")]
	public override bool Equals(ManipulatorActivationFilter other) { }

	[Address(RVA = "0x1CA2234", Offset = "0x1CA2234", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600112C")]
	public MouseButton get_button() { }

	[Address(RVA = "0x1CA2254", Offset = "0x1CA2254", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001130")]
	public int get_clickCount() { }

	[Address(RVA = "0x1CA2244", Offset = "0x1CA2244", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600112E")]
	public EventModifiers get_modifiers() { }

	[Address(RVA = "0x1CA2328", Offset = "0x1CA2328", Length = "0x88")]
	[Token(Token = "0x6001133")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CA2500", Offset = "0x1CA2500", Length = "0x1F4")]
	[Token(Token = "0x6001135")]
	private bool HasModifiers(IPointerEvent e) { }

	[Address(RVA = "0x1CA23B0", Offset = "0x1CA23B0", Length = "0x150")]
	[Token(Token = "0x6001134")]
	public bool Matches(IPointerEvent e) { }

	[Address(RVA = "0x1CA26F4", Offset = "0x1CA26F4", Length = "0x54")]
	[Token(Token = "0x6001136")]
	private bool MatchModifiers(bool alt, bool ctrl, bool shift, bool command) { }

	[Address(RVA = "0x1CA223C", Offset = "0x1CA223C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600112D")]
	public void set_button(MouseButton value) { }

	[Address(RVA = "0x1CA224C", Offset = "0x1CA224C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600112F")]
	public void set_modifiers(EventModifiers value) { }

}

