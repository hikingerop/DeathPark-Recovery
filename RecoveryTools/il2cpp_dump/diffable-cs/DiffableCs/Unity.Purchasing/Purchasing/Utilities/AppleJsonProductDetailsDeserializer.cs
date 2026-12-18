namespace Purchasing.Utilities;

[Token(Token = "0x2000007")]
internal class AppleJsonProductDetailsDeserializer
{

	[Address(RVA = "0x187D99C", Offset = "0x187D99C", Length = "0x8")]
	[Token(Token = "0x600000C")]
	public AppleJsonProductDetailsDeserializer() { }

	[Address(RVA = "0x187D43C", Offset = "0x187D43C", Length = "0x3A4")]
	[NullableContext(1)]
	[Token(Token = "0x600000B")]
	internal AppleProductDetailsResponse DeserializeAppleProductDetailsResponse(Dictionary<String, Object> data) { }

}

