//Type is in global namespace

[Token(Token = "0x2000144")]
public class GoldInfo
{
	[CompilerGenerated]
	[Token(Token = "0x2000145")]
	private sealed class <>c
	{
		[Token(Token = "0x4000584")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000585")]
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__12_0; //Field offset: 0x8

		[Address(RVA = "0xE441CC", Offset = "0xE441CC", Length = "0x5C")]
		[Token(Token = "0x6000619")]
		private static <>c() { }

		[Address(RVA = "0xE44228", Offset = "0xE44228", Length = "0x8")]
		[Token(Token = "0x600061A")]
		public <>c() { }

		[Address(RVA = "0xE44230", Offset = "0xE44230", Length = "0xC0")]
		[Token(Token = "0x600061B")]
		internal int <get_GoldCount>b__12_0(KeyValuePair<Int32, Int32> x) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000581")]
	private int _balance; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000582")]
	private LevelInfo <Level>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000583")]
	private Dictionary<Int32, Int32> <BalanceSpreading>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000106")]
	public int Balance
	{
		[Address(RVA = "0xE43D68", Offset = "0xE43D68", Length = "0x40")]
		[Token(Token = "0x6000613")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000107")]
	public private Dictionary<Int32, Int32> BalanceSpreading
	{
		[Address(RVA = "0xE43DA8", Offset = "0xE43DA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000614")]
		 get { } //Length: 8
		[Address(RVA = "0xE43DB0", Offset = "0xE43DB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000615")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000108")]
	public int GoldCount
	{
		[Address(RVA = "0xE43DB8", Offset = "0xE43DB8", Length = "0xF4")]
		[Token(Token = "0x6000616")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000105")]
	public private LevelInfo Level
	{
		[Address(RVA = "0xE43D58", Offset = "0xE43D58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000611")]
		 get { } //Length: 8
		[Address(RVA = "0xE43D60", Offset = "0xE43D60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000612")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE43EAC", Offset = "0xE43EAC", Length = "0x3C")]
	[Token(Token = "0x6000617")]
	public GoldInfo(LevelInfo level, int balance, Dictionary<Int32, Int32> balanceSpreading) { }

	[Address(RVA = "0xE43D68", Offset = "0xE43D68", Length = "0x40")]
	[Token(Token = "0x6000613")]
	public int get_Balance() { }

	[Address(RVA = "0xE43DA8", Offset = "0xE43DA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000614")]
	public Dictionary<Int32, Int32> get_BalanceSpreading() { }

	[Address(RVA = "0xE43DB8", Offset = "0xE43DB8", Length = "0xF4")]
	[Token(Token = "0x6000616")]
	public int get_GoldCount() { }

	[Address(RVA = "0xE43D58", Offset = "0xE43D58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000611")]
	public LevelInfo get_Level() { }

	[Address(RVA = "0xE43EE8", Offset = "0xE43EE8", Length = "0x2E4")]
	[Token(Token = "0x6000618")]
	public int GetPercentSpreading(int goldIndex) { }

	[Address(RVA = "0xE43DB0", Offset = "0xE43DB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000615")]
	private void set_BalanceSpreading(Dictionary<Int32, Int32> value) { }

	[Address(RVA = "0xE43D60", Offset = "0xE43D60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000612")]
	private void set_Level(LevelInfo value) { }

}

