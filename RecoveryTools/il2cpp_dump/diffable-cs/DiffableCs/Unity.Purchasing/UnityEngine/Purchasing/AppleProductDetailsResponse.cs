namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E2")]
internal struct AppleProductDetailsResponse
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001ED")]
	public Dictionary<String, AppleProductDetailResponse> productDetails; //Field offset: 0x0

	[Address(RVA = "0x18977A0", Offset = "0x18977A0", Length = "0x8")]
	[Token(Token = "0x60002E1")]
	internal AppleProductDetailsResponse(Dictionary<String, AppleProductDetailResponse> productDetails) { }

}

