namespace RuStore.PayClient;

[Token(Token = "0x200003F")]
public sealed class MainPeriod : SubscriptionPeriod
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000095")]
	private readonly string <duration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000096")]
	private readonly string <currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000097")]
	private readonly int <price>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000052")]
	public string currency
	{
		[Address(RVA = "0x13A0A48", Offset = "0x13A0A48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public string duration
	{
		[Address(RVA = "0x13A0A40", Offset = "0x13A0A40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000053")]
	public int price
	{
		[Address(RVA = "0x13A0A50", Offset = "0x13A0A50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0A58", Offset = "0x13A0A58", Length = "0x3C")]
	[Token(Token = "0x60000AA")]
	internal MainPeriod(string duration, string currency, int price) { }

	[Address(RVA = "0x13A0A48", Offset = "0x13A0A48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A8")]
	public string get_currency() { }

	[Address(RVA = "0x13A0A40", Offset = "0x13A0A40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A7")]
	public string get_duration() { }

	[Address(RVA = "0x13A0A50", Offset = "0x13A0A50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A9")]
	public int get_price() { }

}

