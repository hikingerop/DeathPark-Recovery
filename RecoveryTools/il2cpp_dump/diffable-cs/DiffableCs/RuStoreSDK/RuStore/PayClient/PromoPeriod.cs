namespace RuStore.PayClient;

[Token(Token = "0x200003E")]
public sealed class PromoPeriod : SubscriptionPeriod
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000092")]
	private readonly string <duration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000093")]
	private readonly string <currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000094")]
	private readonly int <price>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700004F")]
	public string currency
	{
		[Address(RVA = "0x13A09F4", Offset = "0x13A09F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public string duration
	{
		[Address(RVA = "0x13A09EC", Offset = "0x13A09EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public int price
	{
		[Address(RVA = "0x13A09FC", Offset = "0x13A09FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0A04", Offset = "0x13A0A04", Length = "0x3C")]
	[Token(Token = "0x60000A6")]
	internal PromoPeriod(string duration, string currency, int price) { }

	[Address(RVA = "0x13A09F4", Offset = "0x13A09F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A4")]
	public string get_currency() { }

	[Address(RVA = "0x13A09EC", Offset = "0x13A09EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A3")]
	public string get_duration() { }

	[Address(RVA = "0x13A09FC", Offset = "0x13A09FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A5")]
	public int get_price() { }

}

