namespace RuStore.PayClient;

[Token(Token = "0x2000040")]
public sealed class GracePeriod : SubscriptionPeriod
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000098")]
	private readonly string <duration>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000054")]
	public string duration
	{
		[Address(RVA = "0x13A0A94", Offset = "0x13A0A94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0A9C", Offset = "0x13A0A9C", Length = "0x28")]
	[Token(Token = "0x60000AC")]
	internal GracePeriod(string duration) { }

	[Address(RVA = "0x13A0A94", Offset = "0x13A0A94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000AB")]
	public string get_duration() { }

}

