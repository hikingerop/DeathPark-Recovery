namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E7")]
internal class AppleOffer : IAppleOffer
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F9")]
	private readonly AppleOfferType <OfferType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001FA")]
	private readonly string <Identifier>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001FB")]
	private readonly ApplePaymentMode <PaymentMode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001FC")]
	private readonly Nullable<Decimal> <Price>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001FD")]
	private readonly string <DisplayPrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001FE")]
	private readonly TimeSpanUnits <Period>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001FF")]
	private readonly Nullable<SubscriptionPeriodUnit> <PeriodUnit>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000200")]
	private readonly Nullable<Int32> <PeriodNumberOfUnits>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000201")]
	private readonly Nullable<Int32> <PeriodCount>k__BackingField; //Field offset: 0x60

	[Address(RVA = "0x187EBCC", Offset = "0x187EBCC", Length = "0x84")]
	[Token(Token = "0x60002E4")]
	internal AppleOffer(AppleOfferType offerType, string identifier, ApplePaymentMode paymentMode, Nullable<Decimal> price, string displayPrice, TimeSpanUnits period, Nullable<SubscriptionPeriodUnit> periodUnit, Nullable<Int32> periodNumberOfUnits, Nullable<Int32> periodCount) { }

}

