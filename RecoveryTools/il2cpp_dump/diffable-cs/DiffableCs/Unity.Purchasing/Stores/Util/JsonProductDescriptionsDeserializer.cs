namespace Stores.Util;

[Token(Token = "0x2000005")]
internal class JsonProductDescriptionsDeserializer
{

	[Address(RVA = "0x187CA8C", Offset = "0x187CA8C", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public JsonProductDescriptionsDeserializer() { }

	[Address(RVA = "0x187C77C", Offset = "0x187C77C", Length = "0x2BC")]
	[Token(Token = "0x6000006")]
	internal override ProductMetadata DeserializeMetadata(Dictionary<String, Object> data) { }

	[Address(RVA = "0x187C238", Offset = "0x187C238", Length = "0x47C")]
	[Token(Token = "0x6000005")]
	public List<ProductDescription> DeserializeProductDescriptions(string json) { }

}

