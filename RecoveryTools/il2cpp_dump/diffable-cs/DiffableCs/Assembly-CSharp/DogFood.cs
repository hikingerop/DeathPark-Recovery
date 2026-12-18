//Type is in global namespace

[Token(Token = "0x200003F")]
public class DogFood : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000040")]
	private sealed class <>c
	{
		[Token(Token = "0x400016B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400016C")]
		public static Func<Boolean, Boolean> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0xE189A4", Offset = "0xE189A4", Length = "0x5C")]
		[Token(Token = "0x6000106")]
		private static <>c() { }

		[Address(RVA = "0xE18A00", Offset = "0xE18A00", Length = "0x8")]
		[Token(Token = "0x6000107")]
		public <>c() { }

		[Address(RVA = "0xE18A08", Offset = "0xE18A08", Length = "0x8")]
		[Token(Token = "0x6000108")]
		internal bool <Start>b__2_0(bool x) { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000169")]
	public GameObject EnterTrigger; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400016A")]
	public GameObject dogHouse; //Field offset: 0x80

	[Address(RVA = "0xE1894C", Offset = "0xE1894C", Length = "0x58")]
	[Token(Token = "0x6000105")]
	public DogFood() { }

	[Address(RVA = "0xE18780", Offset = "0xE18780", Length = "0x1C")]
	[Token(Token = "0x6000104")]
	private void DeactivateDog() { }

	[Address(RVA = "0xE1879C", Offset = "0xE1879C", Length = "0x1B0")]
	[Token(Token = "0x6000103")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE18658", Offset = "0xE18658", Length = "0x128")]
	[Token(Token = "0x6000102")]
	public virtual void Start() { }

}

