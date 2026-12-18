namespace RuStore.PayClient;

[Token(Token = "0x2000041")]
public sealed class HoldPeriod : SubscriptionPeriod
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000099")]
	private readonly string <duration>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000055")]
	public string duration
	{
		[Address(RVA = "0x13A0AC4", Offset = "0x13A0AC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0ACC", Offset = "0x13A0ACC", Length = "0x28")]
	[Token(Token = "0x60000AE")]
	internal HoldPeriod(string duration) { }

	[Address(RVA = "0x13A0AC4", Offset = "0x13A0AC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000AD")]
	public string get_duration() { }

}

