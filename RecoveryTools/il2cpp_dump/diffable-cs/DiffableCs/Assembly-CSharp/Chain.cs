//Type is in global namespace

[Token(Token = "0x200007B")]
public class Chain : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x200007C")]
	private sealed class <>c
	{
		[Token(Token = "0x400023C")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400023D")]
		public static Func<Boolean, Boolean> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0xE24778", Offset = "0xE24778", Length = "0x5C")]
		[Token(Token = "0x6000245")]
		private static <>c() { }

		[Address(RVA = "0xE247D4", Offset = "0xE247D4", Length = "0x8")]
		[Token(Token = "0x6000246")]
		public <>c() { }

		[Address(RVA = "0xE247DC", Offset = "0xE247DC", Length = "0x8")]
		[Token(Token = "0x6000247")]
		internal bool <Start>b__5_0(bool x) { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000239")]
	public GameObject chain; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400023A")]
	public string targetName; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400023B")]
	private EventHandler ChainOn; //Field offset: 0x88

	[Token(Token = "0x14000001")]
	public event EventHandler ChainOn
	{
		[Address(RVA = "0xE24364", Offset = "0xE24364", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600023F")]
		 add { } //Length: 156
		[Address(RVA = "0xE24400", Offset = "0xE24400", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000240")]
		 remove { } //Length: 156
	}

	[Address(RVA = "0xE24718", Offset = "0xE24718", Length = "0x60")]
	[Token(Token = "0x6000244")]
	public Chain() { }

	[Address(RVA = "0xE245C0", Offset = "0xE245C0", Length = "0x58")]
	[Token(Token = "0x6000243")]
	private void ActivateChain() { }

	[Address(RVA = "0xE24364", Offset = "0xE24364", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600023F")]
	public void add_ChainOn(EventHandler value) { }

	[Address(RVA = "0xE24618", Offset = "0xE24618", Length = "0x100")]
	[Token(Token = "0x6000242")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE24400", Offset = "0xE24400", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000240")]
	public void remove_ChainOn(EventHandler value) { }

	[Address(RVA = "0xE2449C", Offset = "0xE2449C", Length = "0x124")]
	[Token(Token = "0x6000241")]
	public virtual void Start() { }

}

