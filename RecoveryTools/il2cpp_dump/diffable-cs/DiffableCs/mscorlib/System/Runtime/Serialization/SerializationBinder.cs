namespace System.Runtime.Serialization;

[Token(Token = "0x20003B6")]
public abstract class SerializationBinder
{

	[Address(RVA = "0x11B7F8C", Offset = "0x11B7F8C", Length = "0x8")]
	[Token(Token = "0x6001CFD")]
	protected SerializationBinder() { }

	[Address(RVA = "0x11B7F80", Offset = "0x11B7F80", Length = "0xC")]
	[Token(Token = "0x6001CFB")]
	public override void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	[Token(Token = "0x6001CFC")]
	public abstract Type BindToType(string assemblyName, string typeName) { }

}

