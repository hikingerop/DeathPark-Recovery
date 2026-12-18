namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000A9")]
public class DefaultSerializationBinder : SerializationBinder, ISerializationBinder
{
	[Token(Token = "0x400027A")]
	internal static readonly DefaultSerializationBinder Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 2, 1, 1})]
	[Token(Token = "0x400027B")]
	private readonly ThreadSafeStore<StructMultiKey`2<String, String>, Type> _typeCache; //Field offset: 0x10

	[Address(RVA = "0x1353FB8", Offset = "0x1353FB8", Length = "0x58")]
	[Token(Token = "0x6000457")]
	private static DefaultSerializationBinder() { }

	[Address(RVA = "0x1353704", Offset = "0x1353704", Length = "0xD0")]
	[Token(Token = "0x6000451")]
	public DefaultSerializationBinder() { }

	[Address(RVA = "0x1353F50", Offset = "0x1353F50", Length = "0x68")]
	[NullableContext(2)]
	[Token(Token = "0x6000456")]
	public virtual void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	[Address(RVA = "0x1353ED4", Offset = "0x1353ED4", Length = "0x7C")]
	[Token(Token = "0x6000455")]
	public virtual Type BindToType(string assemblyName, string typeName) { }

	[Address(RVA = "0x1353BF0", Offset = "0x1353BF0", Length = "0x26C")]
	[Token(Token = "0x6000453")]
	private Type GetGenericTypeFromTypeName(string typeName, Assembly assembly) { }

	[Address(RVA = "0x1353E5C", Offset = "0x1353E5C", Length = "0x78")]
	[Token(Token = "0x6000454")]
	private Type GetTypeByName(StructMultiKey<String, String> typeNameKey) { }

	[Address(RVA = "0x13537D4", Offset = "0x13537D4", Length = "0x41C")]
	[Token(Token = "0x6000452")]
	private Type GetTypeFromTypeNameKey(StructMultiKey<String, String> typeNameKey) { }

}

