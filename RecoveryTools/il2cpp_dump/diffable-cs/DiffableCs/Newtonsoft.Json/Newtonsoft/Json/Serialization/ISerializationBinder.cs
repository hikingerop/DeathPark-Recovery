namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
[Token(Token = "0x20000AF")]
public interface ISerializationBinder
{

	[NullableContext(2)]
	[Token(Token = "0x6000464")]
	public void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	[Token(Token = "0x6000463")]
	public Type BindToType(string assemblyName, string typeName) { }

}

