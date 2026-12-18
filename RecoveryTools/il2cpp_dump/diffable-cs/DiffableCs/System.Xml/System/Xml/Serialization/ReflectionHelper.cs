namespace System.Xml.Serialization;

[Token(Token = "0x20000FC")]
internal class ReflectionHelper
{
	[Token(Token = "0x40005E3")]
	private static readonly ParameterModifier[] empty_modifiers; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005E1")]
	private Hashtable _clrTypes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005E2")]
	private Hashtable _schemaTypes; //Field offset: 0x18

	[Address(RVA = "0x16617F0", Offset = "0x16617F0", Length = "0x68")]
	[Token(Token = "0x6000BFE")]
	private static ReflectionHelper() { }

	[Address(RVA = "0x1661778", Offset = "0x1661778", Length = "0x78")]
	[Token(Token = "0x6000BFD")]
	public ReflectionHelper() { }

	[Address(RVA = "0x166143C", Offset = "0x166143C", Length = "0x2D0")]
	[Token(Token = "0x6000BFC")]
	public static void CheckSerializableType(Type type, bool allowPrivateConstructors) { }

	[Address(RVA = "0x16612FC", Offset = "0x16612FC", Length = "0x140")]
	[Token(Token = "0x6000BFB")]
	public XmlTypeMapping GetRegisteredClrType(Type type, string ns) { }

	[Address(RVA = "0x16610FC", Offset = "0x16610FC", Length = "0xD4")]
	[Token(Token = "0x6000BF9")]
	public XmlTypeMapping GetRegisteredSchemaType(string xmlType, string ns) { }

	[Address(RVA = "0x16611D0", Offset = "0x16611D0", Length = "0x12C")]
	[Token(Token = "0x6000BFA")]
	public void RegisterClrType(XmlTypeMapping map, Type type, string ns) { }

	[Address(RVA = "0x1661030", Offset = "0x1661030", Length = "0xCC")]
	[Token(Token = "0x6000BF8")]
	public void RegisterSchemaType(XmlTypeMapping map, string xmlType, string ns) { }

}

