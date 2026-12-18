namespace UnityEngine.UIElements.Experimental;

[EventCategory(EventCategory::EnterLeave (4))]
[Token(Token = "0x20005E7")]
public class PointerOverLinkTagEvent : PointerEventBase<PointerOverLinkTagEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20005E8")]
	private sealed class <>c
	{
		[Token(Token = "0x40015D5")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C0C88C", Offset = "0x1C0C88C", Length = "0x5C")]
		[Token(Token = "0x600291B")]
		private static <>c() { }

		[Address(RVA = "0x1C0C8E8", Offset = "0x1C0C8E8", Length = "0x8")]
		[Token(Token = "0x600291C")]
		public <>c() { }

		[Address(RVA = "0x1C0C8F0", Offset = "0x1C0C8F0", Length = "0x50")]
		[Token(Token = "0x600291D")]
		internal PointerOverLinkTagEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40015D3")]
	private string <linkID>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40015D4")]
	private string <linkText>k__BackingField; //Field offset: 0x100

	[Token(Token = "0x17000A8E")]
	private string linkID
	{
		[Address(RVA = "0x1C0C760", Offset = "0x1C0C760", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002915")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A8F")]
	private string linkText
	{
		[Address(RVA = "0x1C0C768", Offset = "0x1C0C768", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002916")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C0C674", Offset = "0x1C0C674", Length = "0xEC")]
	[Token(Token = "0x6002914")]
	private static PointerOverLinkTagEvent() { }

	[Address(RVA = "0x1C0C838", Offset = "0x1C0C838", Length = "0x54")]
	[Token(Token = "0x600291A")]
	public PointerOverLinkTagEvent() { }

	[Address(RVA = "0x1C0C7D0", Offset = "0x1C0C7D0", Length = "0x68")]
	[Token(Token = "0x6002919")]
	public static PointerOverLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	[Address(RVA = "0x1C0C770", Offset = "0x1C0C770", Length = "0x54")]
	[Token(Token = "0x6002917")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C0C7C4", Offset = "0x1C0C7C4", Length = "0xC")]
	[Token(Token = "0x6002918")]
	private void LocalInit() { }

	[Address(RVA = "0x1C0C760", Offset = "0x1C0C760", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002915")]
	private void set_linkID(string value) { }

	[Address(RVA = "0x1C0C768", Offset = "0x1C0C768", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002916")]
	private void set_linkText(string value) { }

}

