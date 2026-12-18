namespace Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000A")]
internal class AppleJsonSubscriptionOfferDeserializer
{

	[Address(RVA = "0x187DFC8", Offset = "0x187DFC8", Length = "0x8")]
	[Token(Token = "0x600001A")]
	public AppleJsonSubscriptionOfferDeserializer() { }

	[Address(RVA = "0x187E2E8", Offset = "0x187E2E8", Length = "0x2CC")]
	[Token(Token = "0x6000015")]
	internal IAppleOffer AppleOfferInfoResponseToOffer(AppleOfferInfoResponse response) { }

	[Address(RVA = "0x187E844", Offset = "0x187E844", Length = "0x388")]
	[NullableContext(2)]
	[Token(Token = "0x6000017")]
	private TimeSpanUnits CreateTimeSpanFromApplePeriod(SubscriptionPeriodUnit periodUnit, Nullable<Int64> periodValue) { }

	[Address(RVA = "0x187DFD0", Offset = "0x187DFD0", Length = "0x318")]
	[Token(Token = "0x6000014")]
	internal AppleOfferInfoResponse DeserializeAppleOfferInfoResponse(Dictionary<String, Object> data) { }

	[Address(RVA = "0x187E5E0", Offset = "0x187E5E0", Length = "0xBC")]
	[NullableContext(2)]
	[Token(Token = "0x6000019")]
	private AppleOfferType OfferTypeFromString(string offerTypeString) { }

	[Address(RVA = "0x187E758", Offset = "0x187E758", Length = "0xEC")]
	[Token(Token = "0x6000016")]
	internal SubscriptionPeriodUnit ParseSubscriptionPeriodUnit(string periodUnit) { }

	[Address(RVA = "0x187E69C", Offset = "0x187E69C", Length = "0xBC")]
	[NullableContext(2)]
	[Token(Token = "0x6000018")]
	private ApplePaymentMode PaymentModeFromString(string paymentModeString) { }

}

