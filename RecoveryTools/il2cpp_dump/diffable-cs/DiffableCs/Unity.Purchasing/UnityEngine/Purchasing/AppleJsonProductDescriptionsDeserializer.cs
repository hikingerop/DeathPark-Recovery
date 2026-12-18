namespace UnityEngine.Purchasing;

[Token(Token = "0x20000DE")]
internal class AppleJsonProductDescriptionsDeserializer : JsonProductDescriptionsDeserializer
{

	[Address(RVA = "0x1896BAC", Offset = "0x1896BAC", Length = "0x8")]
	[Token(Token = "0x60002DD")]
	public AppleJsonProductDescriptionsDeserializer() { }

	[Address(RVA = "0x1897630", Offset = "0x1897630", Length = "0xD8")]
	[Token(Token = "0x60002DC")]
	internal virtual ProductMetadata DeserializeMetadata(Dictionary<String, Object> data) { }

}

