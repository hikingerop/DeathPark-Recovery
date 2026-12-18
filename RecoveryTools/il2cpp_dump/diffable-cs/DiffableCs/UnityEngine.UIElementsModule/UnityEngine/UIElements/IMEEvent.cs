namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Keyboard (6))]
[Token(Token = "0x20001E5")]
internal class IMEEvent : EventBase<IMEEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001E6")]
	private sealed class <>c
	{
		[Token(Token = "0x4000870")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C89538", Offset = "0x1C89538", Length = "0x5C")]
		[Token(Token = "0x6000DC7")]
		private static <>c() { }

		[Address(RVA = "0x1C89594", Offset = "0x1C89594", Length = "0x8")]
		[Token(Token = "0x6000DC8")]
		public <>c() { }

		[Address(RVA = "0x1C8959C", Offset = "0x1C8959C", Length = "0x50")]
		[Token(Token = "0x6000DC9")]
		internal IMEEvent <.cctor>b__4_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400086F")]
	private string <compositionString>k__BackingField; //Field offset: 0x68

	[Token(Token = "0x1700026A")]
	protected string compositionString
	{
		[Address(RVA = "0x1C892E8", Offset = "0x1C892E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DC1")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C892F0", Offset = "0x1C892F0", Length = "0xEC")]
	[Token(Token = "0x6000DC2")]
	private static IMEEvent() { }

	[Address(RVA = "0x1C894BC", Offset = "0x1C894BC", Length = "0x7C")]
	[Token(Token = "0x6000DC6")]
	public IMEEvent() { }

	[Address(RVA = "0x1C893DC", Offset = "0x1C893DC", Length = "0x78")]
	[Token(Token = "0x6000DC3")]
	public static IMEEvent GetPooled(string compositionString) { }

	[Address(RVA = "0x1C89454", Offset = "0x1C89454", Length = "0x58")]
	[Token(Token = "0x6000DC4")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C894AC", Offset = "0x1C894AC", Length = "0x10")]
	[Token(Token = "0x6000DC5")]
	private void LocalInit() { }

	[Address(RVA = "0x1C892E8", Offset = "0x1C892E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC1")]
	protected void set_compositionString(string value) { }

}

