namespace System.Xml.Serialization;

[Token(Token = "0x2000103")]
internal class TypeTranslator
{
	[Token(Token = "0x4000603")]
	private static Hashtable nameCache; //Field offset: 0x0
	[Token(Token = "0x4000604")]
	private static Hashtable primitiveTypes; //Field offset: 0x8
	[Token(Token = "0x4000605")]
	private static Hashtable primitiveArrayTypes; //Field offset: 0x10
	[Token(Token = "0x4000606")]
	private static Hashtable nullableTypes; //Field offset: 0x18

	[Address(RVA = "0x1663CA0", Offset = "0x1663CA0", Length = "0x2344")]
	[Token(Token = "0x6000C22")]
	private static TypeTranslator() { }

	[Address(RVA = "0x1666B44", Offset = "0x1666B44", Length = "0xC0")]
	[Token(Token = "0x6000C27")]
	public static TypeData FindPrimitiveTypeData(string typeName) { }

	[Address(RVA = "0x1661FEC", Offset = "0x1661FEC", Length = "0x104")]
	[Token(Token = "0x6000C28")]
	public static string GetArrayName(string elemName) { }

	[Address(RVA = "0x16668EC", Offset = "0x16668EC", Length = "0x58")]
	[Token(Token = "0x6000C25")]
	public static TypeData GetPrimitiveTypeData(string typeName) { }

	[Address(RVA = "0x1666944", Offset = "0x1666944", Length = "0x200")]
	[Token(Token = "0x6000C26")]
	public static TypeData GetPrimitiveTypeData(string typeName, bool nullable) { }

	[Address(RVA = "0x166170C", Offset = "0x166170C", Length = "0x5C")]
	[Token(Token = "0x6000C23")]
	public static TypeData GetTypeData(Type type) { }

	[Address(RVA = "0x1665FE4", Offset = "0x1665FE4", Length = "0x908")]
	[Token(Token = "0x6000C24")]
	public static TypeData GetTypeData(Type runtimeType, string xmlDataType, bool underlyingEnumType = false) { }

	[Address(RVA = "0x1666C04", Offset = "0x1666C04", Length = "0x16C")]
	[Token(Token = "0x6000C29")]
	public static void ParseArrayType(string arrayType, out string type, out string ns, out string dimensions) { }

}

