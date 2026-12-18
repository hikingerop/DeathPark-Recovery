namespace Purchasing.Utilities;

[Token(Token = "0x2000008")]
internal class AppleJsonProductDetailDeserializer
{

	[Address(RVA = "0x187D7E0", Offset = "0x187D7E0", Length = "0x8")]
	[Token(Token = "0x600000E")]
	public AppleJsonProductDetailDeserializer() { }

	[Address(RVA = "0x187D7E8", Offset = "0x187D7E8", Length = "0x1B4")]
	[NullableContext(1)]
	[Token(Token = "0x600000D")]
	internal AppleProductDetailResponse DeserializeAppleProductDetailResponse(Dictionary<String, Object> data) { }

}

