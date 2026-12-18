namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E4")]
internal struct AppleSubscriptionInfoResponse
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001EF")]
	public Nullable<AppleOfferInfoResponse> introductoryOffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001F0")]
	public IList<AppleOfferInfoResponse> promotionalOffers; //Field offset: 0x68

	[Address(RVA = "0x187DFA0", Offset = "0x187DFA0", Length = "0x28")]
	[Token(Token = "0x60002E3")]
	internal AppleSubscriptionInfoResponse(Nullable<AppleOfferInfoResponse> introductoryOffer, IList<AppleOfferInfoResponse> promotionalOffers) { }

}

