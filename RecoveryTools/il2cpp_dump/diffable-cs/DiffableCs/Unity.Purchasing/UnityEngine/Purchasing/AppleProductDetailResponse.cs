namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E3")]
internal struct AppleProductDetailResponse
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001EE")]
	public Nullable<AppleSubscriptionInfoResponse> subscriptionInfo; //Field offset: 0x0

	[Address(RVA = "0x18977A8", Offset = "0x18977A8", Length = "0x8")]
	[Token(Token = "0x60002E2")]
	internal AppleProductDetailResponse(Nullable<AppleSubscriptionInfoResponse> subscriptionInfo) { }

}

