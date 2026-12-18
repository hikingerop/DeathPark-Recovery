//Type is in global namespace

[Token(Token = "0x2000087")]
public class Lock : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000088")]
	private sealed class <>c
	{
		[Token(Token = "0x400026F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000270")]
		public static Func<Boolean, Boolean> <>9__8_0; //Field offset: 0x8

		[Address(RVA = "0xE26988", Offset = "0xE26988", Length = "0x5C")]
		[Token(Token = "0x6000280")]
		private static <>c() { }

		[Address(RVA = "0xE269E4", Offset = "0xE269E4", Length = "0x8")]
		[Token(Token = "0x6000281")]
		public <>c() { }

		[Address(RVA = "0xE269EC", Offset = "0xE269EC", Length = "0x8")]
		[Token(Token = "0x6000282")]
		internal bool <Start>b__8_0(bool x) { }

	}

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000267")]
	private readonly int _activeChains; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000268")]
	private int _currentActiveChains; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000269")]
	public Chain chainBoat; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400026A")]
	public Chain chainDoor; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400026B")]
	public GameObject chainShort; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400026C")]
	public GameObject chainLong; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400026D")]
	public GameObject chainFull; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400026E")]
	public GameObject lockChain; //Field offset: 0xA8

	[Address(RVA = "0xE26920", Offset = "0xE26920", Length = "0x68")]
	[Token(Token = "0x600027F")]
	public Lock() { }

	[Address(RVA = "0xE26654", Offset = "0xE26654", Length = "0xE0")]
	[Token(Token = "0x600027E")]
	private void ActivateLock() { }

	[Address(RVA = "0xE268A4", Offset = "0xE268A4", Length = "0x7C")]
	[Token(Token = "0x600027D")]
	private void ChainOn(object sender, EventArgs e) { }

	[Address(RVA = "0xE26734", Offset = "0xE26734", Length = "0x170")]
	[Token(Token = "0x600027C")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE264A4", Offset = "0xE264A4", Length = "0x1B0")]
	[Token(Token = "0x600027B")]
	public virtual void Start() { }

}

