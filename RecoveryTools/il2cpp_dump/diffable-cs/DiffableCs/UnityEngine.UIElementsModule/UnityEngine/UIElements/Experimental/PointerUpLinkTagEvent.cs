namespace UnityEngine.UIElements.Experimental;

[Token(Token = "0x20005EF")]
public class PointerUpLinkTagEvent : PointerEventBase<PointerUpLinkTagEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20005F0")]
	private sealed class <>c
	{
		[Token(Token = "0x40015DF")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C0D38C", Offset = "0x1C0D38C", Length = "0x5C")]
		[Token(Token = "0x6002941")]
		private static <>c() { }

		[Address(RVA = "0x1C0D3E8", Offset = "0x1C0D3E8", Length = "0x8")]
		[Token(Token = "0x6002942")]
		public <>c() { }

		[Address(RVA = "0x1C0D3F0", Offset = "0x1C0D3F0", Length = "0x50")]
		[Token(Token = "0x6002943")]
		internal PointerUpLinkTagEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40015DD")]
	private string <linkID>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40015DE")]
	private string <linkText>k__BackingField; //Field offset: 0x100

	[Token(Token = "0x17000A94")]
	private string linkID
	{
		[Address(RVA = "0x1C0D260", Offset = "0x1C0D260", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600293B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000A95")]
	private string linkText
	{
		[Address(RVA = "0x1C0D268", Offset = "0x1C0D268", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600293C")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C0D174", Offset = "0x1C0D174", Length = "0xEC")]
	[Token(Token = "0x600293A")]
	private static PointerUpLinkTagEvent() { }

	[Address(RVA = "0x1C0D338", Offset = "0x1C0D338", Length = "0x54")]
	[Token(Token = "0x6002940")]
	public PointerUpLinkTagEvent() { }

	[Address(RVA = "0x1C0D2D0", Offset = "0x1C0D2D0", Length = "0x68")]
	[Token(Token = "0x600293F")]
	public static PointerUpLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	[Address(RVA = "0x1C0D270", Offset = "0x1C0D270", Length = "0x54")]
	[Token(Token = "0x600293D")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C0D2C4", Offset = "0x1C0D2C4", Length = "0xC")]
	[Token(Token = "0x600293E")]
	private void LocalInit() { }

	[Address(RVA = "0x1C0D260", Offset = "0x1C0D260", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600293B")]
	private void set_linkID(string value) { }

	[Address(RVA = "0x1C0D268", Offset = "0x1C0D268", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600293C")]
	private void set_linkText(string value) { }

}

