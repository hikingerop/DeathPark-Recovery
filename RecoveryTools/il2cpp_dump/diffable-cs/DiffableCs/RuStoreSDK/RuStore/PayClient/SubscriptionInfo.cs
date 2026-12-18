namespace RuStore.PayClient;

[Token(Token = "0x200003B")]
public class SubscriptionInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400008E")]
	private readonly List<SubscriptionPeriod> <periods>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700004A")]
	public List<SubscriptionPeriod> periods
	{
		[Address(RVA = "0x13A0968", Offset = "0x13A0968", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600009D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0970", Offset = "0x13A0970", Length = "0x28")]
	[Token(Token = "0x600009E")]
	internal SubscriptionInfo(List<SubscriptionPeriod> periods) { }

	[Address(RVA = "0x13A0968", Offset = "0x13A0968", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600009D")]
	public List<SubscriptionPeriod> get_periods() { }

}

