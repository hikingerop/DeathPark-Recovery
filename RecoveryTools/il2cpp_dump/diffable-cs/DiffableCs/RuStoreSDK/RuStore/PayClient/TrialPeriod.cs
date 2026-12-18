namespace RuStore.PayClient;

[Token(Token = "0x200003D")]
public sealed class TrialPeriod : SubscriptionPeriod
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400008F")]
	private readonly string <duration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000090")]
	private readonly string <currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000091")]
	private readonly int <price>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700004C")]
	public string currency
	{
		[Address(RVA = "0x13A09A0", Offset = "0x13A09A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public string duration
	{
		[Address(RVA = "0x13A0998", Offset = "0x13A0998", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600009F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public int price
	{
		[Address(RVA = "0x13A09A8", Offset = "0x13A09A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A09B0", Offset = "0x13A09B0", Length = "0x3C")]
	[Token(Token = "0x60000A2")]
	internal TrialPeriod(string duration, string currency, int price) { }

	[Address(RVA = "0x13A09A0", Offset = "0x13A09A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A0")]
	public string get_currency() { }

	[Address(RVA = "0x13A0998", Offset = "0x13A0998", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600009F")]
	public string get_duration() { }

	[Address(RVA = "0x13A09A8", Offset = "0x13A09A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000A1")]
	public int get_price() { }

}

