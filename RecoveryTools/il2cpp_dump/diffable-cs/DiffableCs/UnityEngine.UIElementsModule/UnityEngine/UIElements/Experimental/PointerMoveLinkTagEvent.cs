namespace UnityEngine.UIElements.Experimental;

[EventCategory(EventCategory::PointerMove (2))]
[Token(Token = "0x20005E9")]
public class PointerMoveLinkTagEvent : PointerEventBase<PointerMoveLinkTagEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20005EA")]
	private sealed class <>c
	{
		[Token(Token = "0x40015D8")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C0CB58", Offset = "0x1C0CB58", Length = "0x5C")]
		[Token(Token = "0x6002925")]
		private static <>c() { }

		[Address(RVA = "0x1C0CBB4", Offset = "0x1C0CBB4", Length = "0x8")]
		[Token(Token = "0x6002926")]
		public <>c() { }

		[Address(RVA = "0x1C0CBBC", Offset = "0x1C0CBBC", Length = "0x50")]
		[Token(Token = "0x6002927")]
		internal PointerMoveLinkTagEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40015D6")]
	private string <linkID>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40015D7")]
	private string <linkText>k__BackingField; //Field offset: 0x100

	[Token(Token = "0x17000A90")]
	private string linkID
	{
		[Address(RVA = "0x1C0CA2C", Offset = "0x1C0CA2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600291F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A91")]
	private string linkText
	{
		[Address(RVA = "0x1C0CA34", Offset = "0x1C0CA34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002920")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C0C940", Offset = "0x1C0C940", Length = "0xEC")]
	[Token(Token = "0x600291E")]
	private static PointerMoveLinkTagEvent() { }

	[Address(RVA = "0x1C0CB04", Offset = "0x1C0CB04", Length = "0x54")]
	[Token(Token = "0x6002924")]
	public PointerMoveLinkTagEvent() { }

	[Address(RVA = "0x1C0CA9C", Offset = "0x1C0CA9C", Length = "0x68")]
	[Token(Token = "0x6002923")]
	public static PointerMoveLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	[Address(RVA = "0x1C0CA3C", Offset = "0x1C0CA3C", Length = "0x54")]
	[Token(Token = "0x6002921")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C0CA90", Offset = "0x1C0CA90", Length = "0xC")]
	[Token(Token = "0x6002922")]
	private void LocalInit() { }

	[Address(RVA = "0x1C0CA2C", Offset = "0x1C0CA2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600291F")]
	private void set_linkID(string value) { }

	[Address(RVA = "0x1C0CA34", Offset = "0x1C0CA34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002920")]
	private void set_linkText(string value) { }

}

