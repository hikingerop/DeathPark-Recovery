//Type is in global namespace

[Token(Token = "0x200007D")]
public class DoorWithKey : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x200007E")]
	private sealed class <>c
	{
		[Token(Token = "0x400023E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400023F")]
		public static Func<Boolean, Boolean> <>9__0_0; //Field offset: 0x8

		[Address(RVA = "0xE24AEC", Offset = "0xE24AEC", Length = "0x5C")]
		[Token(Token = "0x600024C")]
		private static <>c() { }

		[Address(RVA = "0xE24B48", Offset = "0xE24B48", Length = "0x8")]
		[Token(Token = "0x600024D")]
		public <>c() { }

		[Address(RVA = "0xE24B50", Offset = "0xE24B50", Length = "0x8")]
		[Token(Token = "0x600024E")]
		internal bool <Start>b__0_0(bool x) { }

	}


	[Address(RVA = "0xE24A8C", Offset = "0xE24A8C", Length = "0x60")]
	[Token(Token = "0x600024B")]
	public DoorWithKey() { }

	[Address(RVA = "0xE249D4", Offset = "0xE249D4", Length = "0xB8")]
	[Token(Token = "0x6000249")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE247E4", Offset = "0xE247E4", Length = "0x124")]
	[Token(Token = "0x6000248")]
	public virtual void Start() { }

	[Address(RVA = "0xE24908", Offset = "0xE24908", Length = "0xCC")]
	[Token(Token = "0x600024A")]
	private void Unlock() { }

}

