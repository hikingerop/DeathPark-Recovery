namespace Unity.Services.Core.Internal.Serialization;

[Token(Token = "0x200003F")]
internal interface IJsonSerializer
{

	[Token(Token = "0x60000A0")]
	public T DeserializeObject(string value) { }

}

