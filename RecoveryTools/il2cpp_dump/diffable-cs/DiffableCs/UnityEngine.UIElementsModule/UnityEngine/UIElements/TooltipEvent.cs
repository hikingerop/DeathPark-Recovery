namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Tooltip (16))]
[Token(Token = "0x200023E")]
public class TooltipEvent : EventBase<TooltipEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x200023F")]
	private sealed class <>c
	{
		[Token(Token = "0x40008EE")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C93224", Offset = "0x1C93224", Length = "0x5C")]
		[Token(Token = "0x6000FBF")]
		private static <>c() { }

		[Address(RVA = "0x1C93280", Offset = "0x1C93280", Length = "0x8")]
		[Token(Token = "0x6000FC0")]
		public <>c() { }

		[Address(RVA = "0x1C93288", Offset = "0x1C93288", Length = "0x50")]
		[Token(Token = "0x6000FC1")]
		internal TooltipEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008EC")]
	private string <tooltip>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008ED")]
	private Rect <rect>k__BackingField; //Field offset: 0x70

	[Token(Token = "0x170002E3")]
	public Rect rect
	{
		[Address(RVA = "0x1C930EC", Offset = "0x1C930EC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000FBB")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170002E2")]
	public string tooltip
	{
		[Address(RVA = "0x1C930E4", Offset = "0x1C930E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FBA")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C92FF8", Offset = "0x1C92FF8", Length = "0xEC")]
	[Token(Token = "0x6000FB9")]
	private static TooltipEvent() { }

	[Address(RVA = "0x1C93190", Offset = "0x1C93190", Length = "0x94")]
	[Token(Token = "0x6000FBE")]
	public TooltipEvent() { }

	[Address(RVA = "0x1C930F8", Offset = "0x1C930F8", Length = "0x70")]
	[Token(Token = "0x6000FBC")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C93168", Offset = "0x1C93168", Length = "0x28")]
	[Token(Token = "0x6000FBD")]
	private void LocalInit() { }

	[Address(RVA = "0x1C930EC", Offset = "0x1C930EC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000FBB")]
	public void set_rect(Rect value) { }

	[Address(RVA = "0x1C930E4", Offset = "0x1C930E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FBA")]
	public void set_tooltip(string value) { }

}

