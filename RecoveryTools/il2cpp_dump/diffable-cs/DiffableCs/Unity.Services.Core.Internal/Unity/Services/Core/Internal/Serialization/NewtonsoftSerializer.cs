namespace Unity.Services.Core.Internal.Serialization;

[Token(Token = "0x2000040")]
internal class NewtonsoftSerializer : IJsonSerializer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005D")]
	private readonly JsonSerializer m_Serializer; //Field offset: 0x10

	[Address(RVA = "0x19A1AB8", Offset = "0x19A1AB8", Length = "0x38")]
	[Token(Token = "0x60000A1")]
	public NewtonsoftSerializer(JsonSerializerSettings settings = null) { }

	[Address(RVA = "0x19A1AF0", Offset = "0x19A1AF0", Length = "0x28")]
	[Token(Token = "0x60000A2")]
	internal NewtonsoftSerializer(JsonSerializer serializer) { }

	[Address(RVA = "0xF413F4", Offset = "0xF413F4", Length = "0x2DC")]
	[Token(Token = "0x60000A3")]
	public override T DeserializeObject(string value) { }

}

