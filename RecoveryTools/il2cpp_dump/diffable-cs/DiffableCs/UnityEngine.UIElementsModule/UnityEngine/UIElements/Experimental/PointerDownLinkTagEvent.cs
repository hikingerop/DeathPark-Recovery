namespace UnityEngine.UIElements.Experimental;

[Token(Token = "0x20005ED")]
public sealed class PointerDownLinkTagEvent : PointerEventBase<PointerDownLinkTagEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20005EE")]
	private sealed class <>c
	{
		[Token(Token = "0x40015DC")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C0D0C0", Offset = "0x1C0D0C0", Length = "0x5C")]
		[Token(Token = "0x6002937")]
		private static <>c() { }

		[Address(RVA = "0x1C0D11C", Offset = "0x1C0D11C", Length = "0x8")]
		[Token(Token = "0x6002938")]
		public <>c() { }

		[Address(RVA = "0x1C0D124", Offset = "0x1C0D124", Length = "0x50")]
		[Token(Token = "0x6002939")]
		internal PointerDownLinkTagEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40015DA")]
	private string <linkID>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40015DB")]
	private string <linkText>k__BackingField; //Field offset: 0x100

	[Token(Token = "0x17000A92")]
	private string linkID
	{
		[Address(RVA = "0x1C0CF94", Offset = "0x1C0CF94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002931")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A93")]
	private string linkText
	{
		[Address(RVA = "0x1C0CF9C", Offset = "0x1C0CF9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002932")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C0CEA8", Offset = "0x1C0CEA8", Length = "0xEC")]
	[Token(Token = "0x6002930")]
	private static PointerDownLinkTagEvent() { }

	[Address(RVA = "0x1C0D06C", Offset = "0x1C0D06C", Length = "0x54")]
	[Token(Token = "0x6002936")]
	public PointerDownLinkTagEvent() { }

	[Address(RVA = "0x1C0D004", Offset = "0x1C0D004", Length = "0x68")]
	[Token(Token = "0x6002935")]
	public static PointerDownLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	[Address(RVA = "0x1C0CFA4", Offset = "0x1C0CFA4", Length = "0x54")]
	[Token(Token = "0x6002933")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C0CFF8", Offset = "0x1C0CFF8", Length = "0xC")]
	[Token(Token = "0x6002934")]
	private void LocalInit() { }

	[Address(RVA = "0x1C0CF94", Offset = "0x1C0CF94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002931")]
	private void set_linkID(string value) { }

	[Address(RVA = "0x1C0CF9C", Offset = "0x1C0CF9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002932")]
	private void set_linkText(string value) { }

}

