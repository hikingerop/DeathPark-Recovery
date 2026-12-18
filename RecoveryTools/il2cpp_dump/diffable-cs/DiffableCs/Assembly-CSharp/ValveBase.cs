//Type is in global namespace

[Token(Token = "0x200009A")]
public class ValveBase : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x200009B")]
	private sealed class <>c
	{
		[Token(Token = "0x40002B9")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002BA")]
		public static Func<Boolean, Boolean> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0xE2994C", Offset = "0xE2994C", Length = "0x5C")]
		[Token(Token = "0x60002DE")]
		private static <>c() { }

		[Address(RVA = "0xE299A8", Offset = "0xE299A8", Length = "0x8")]
		[Token(Token = "0x60002DF")]
		public <>c() { }

		[Address(RVA = "0xE299B0", Offset = "0xE299B0", Length = "0x8")]
		[Token(Token = "0x60002E0")]
		internal bool <Start>b__1_0(bool x) { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002B8")]
	public GameObject valve; //Field offset: 0x78

	[Address(RVA = "0xE298EC", Offset = "0xE298EC", Length = "0x60")]
	[Token(Token = "0x60002DD")]
	public ValveBase() { }

	[Address(RVA = "0xE29828", Offset = "0xE29828", Length = "0xC4")]
	[Token(Token = "0x60002DC")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE296F4", Offset = "0xE296F4", Length = "0x134")]
	[Token(Token = "0x60002DB")]
	public virtual void Start() { }

}

