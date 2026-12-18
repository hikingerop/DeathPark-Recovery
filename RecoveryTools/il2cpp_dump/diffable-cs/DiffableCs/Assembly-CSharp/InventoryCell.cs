//Type is in global namespace

[Token(Token = "0x2000173")]
public class InventoryCell
{
	[CompilerGenerated]
	[Token(Token = "0x2000174")]
	private sealed class <>c
	{
		[Token(Token = "0x400063E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400063F")]
		public static Func<Boolean, Boolean> <>9__11_0; //Field offset: 0x8

		[Address(RVA = "0xE503AC", Offset = "0xE503AC", Length = "0x5C")]
		[Token(Token = "0x6000721")]
		private static <>c() { }

		[Address(RVA = "0xE50408", Offset = "0xE50408", Length = "0x8")]
		[Token(Token = "0x6000722")]
		public <>c() { }

		[Address(RVA = "0xE50410", Offset = "0xE50410", Length = "0xC")]
		[Token(Token = "0x6000723")]
		internal bool <OnApply>b__11_0(bool x) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000634")]
	private float _distanceToApply; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000635")]
	public string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000636")]
	public Sprite image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000637")]
	public bool notDropped; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000638")]
	public bool notShowInInventory; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000639")]
	public bool reusable; //Field offset: 0x2A
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400063A")]
	public string messageOnDrop; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400063B")]
	public string messageOnPickup; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400063C")]
	public string hintIdPickup; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400063D")]
	public string hintIdDrop; //Field offset: 0x48

	[Address(RVA = "0xE4FE60", Offset = "0xE4FE60", Length = "0x60")]
	[Token(Token = "0x600071F")]
	public InventoryCell(ItemData item) { }

	[Address(RVA = "0xE4FEC0", Offset = "0xE4FEC0", Length = "0x4E4")]
	[Token(Token = "0x6000720")]
	public bool OnApply() { }

}

