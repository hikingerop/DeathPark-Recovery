namespace UnityEngine.UIElements;

[EventCategory(EventCategory::PointerMove (2))]
[Token(Token = "0x200022A")]
public sealed class PointerMoveEvent : PointerEventBase<PointerMoveEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x200022B")]
	private sealed class <>c
	{
		[Token(Token = "0x40008DF")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C90F8C", Offset = "0x1C90F8C", Length = "0x5C")]
		[Token(Token = "0x6000F71")]
		private static <>c() { }

		[Address(RVA = "0x1C90FE8", Offset = "0x1C90FE8", Length = "0x8")]
		[Token(Token = "0x6000F72")]
		public <>c() { }

		[Address(RVA = "0x1C90FF0", Offset = "0x1C90FF0", Length = "0x54")]
		[Token(Token = "0x6000F73")]
		internal PointerMoveEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40008DE")]
	private bool <isHandledByDraggable>k__BackingField; //Field offset: 0xF4

	[Token(Token = "0x170002DE")]
	internal bool isHandledByDraggable
	{
		[Address(RVA = "0x1C8FE1C", Offset = "0x1C8FE1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F68")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C8FE24", Offset = "0x1C8FE24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F69")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002DF")]
	internal bool isPointerDown
	{
		[Address(RVA = "0x1C8FE2C", Offset = "0x1C8FE2C", Length = "0x60")]
		[Token(Token = "0x6000F6A")]
		internal get { } //Length: 96
	}

	[Token(Token = "0x170002E0")]
	internal bool isPointerUp
	{
		[Address(RVA = "0x1C8FE8C", Offset = "0x1C8FE8C", Length = "0x64")]
		[Token(Token = "0x6000F6B")]
		internal get { } //Length: 100
	}

	[Address(RVA = "0x1C8FD30", Offset = "0x1C8FD30", Length = "0xEC")]
	[Token(Token = "0x6000F67")]
	private static PointerMoveEvent() { }

	[Address(RVA = "0x1C8FFEC", Offset = "0x1C8FFEC", Length = "0x50")]
	[Token(Token = "0x6000F6E")]
	public PointerMoveEvent() { }

	[Address(RVA = "0x1C8FE1C", Offset = "0x1C8FE1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F68")]
	internal bool get_isHandledByDraggable() { }

	[Address(RVA = "0x1C8FE2C", Offset = "0x1C8FE2C", Length = "0x60")]
	[Token(Token = "0x6000F6A")]
	internal bool get_isPointerDown() { }

	[Address(RVA = "0x1C8FE8C", Offset = "0x1C8FE8C", Length = "0x64")]
	[Token(Token = "0x6000F6B")]
	internal bool get_isPointerUp() { }

	[Address(RVA = "0x1C8FEF0", Offset = "0x1C8FEF0", Length = "0x50")]
	[Token(Token = "0x6000F6C")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8FF40", Offset = "0x1C8FF40", Length = "0xAC")]
	[Token(Token = "0x6000F6D")]
	private void LocalInit() { }

	[Address(RVA = "0x1C90270", Offset = "0x1C90270", Length = "0xD1C")]
	[Token(Token = "0x6000F70")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1C9003C", Offset = "0x1C9003C", Length = "0x234")]
	[Token(Token = "0x6000F6F")]
	protected private virtual void PreDispatch(IPanel panel) { }

	[Address(RVA = "0x1C8FE24", Offset = "0x1C8FE24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F69")]
	internal void set_isHandledByDraggable(bool value) { }

}

