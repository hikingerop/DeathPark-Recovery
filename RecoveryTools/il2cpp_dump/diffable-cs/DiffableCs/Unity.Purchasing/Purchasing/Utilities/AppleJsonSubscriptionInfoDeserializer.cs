namespace Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000009")]
internal class AppleJsonSubscriptionInfoDeserializer
{

	[Address(RVA = "0x187CF04", Offset = "0x187CF04", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public AppleJsonSubscriptionInfoDeserializer() { }

	[Address(RVA = "0x187CF0C", Offset = "0x187CF0C", Length = "0x528")]
	[Token(Token = "0x6000012")]
	internal IAppleSubscriptionInfo AppleSubscriptionInfoResponseToSubscriptionInfo(AppleSubscriptionInfoResponse response) { }

	[Address(RVA = "0x187D9A4", Offset = "0x187D9A4", Length = "0x70")]
	[Token(Token = "0x600000F")]
	internal AppleSubscriptionInfoResponse DeserializeAppleSubscriptionInfoResponse(Dictionary<String, Object> data) { }

	[Address(RVA = "0x187DA14", Offset = "0x187DA14", Length = "0x18C")]
	[Token(Token = "0x6000010")]
	private Nullable<AppleOfferInfoResponse> GetIntroductoryOffer(Dictionary<String, Object> data) { }

	[Address(RVA = "0x187DBA0", Offset = "0x187DBA0", Length = "0x400")]
	[Token(Token = "0x6000011")]
	private List<AppleOfferInfoResponse> GetPromotionalOffers(Dictionary<String, Object> data) { }

}

