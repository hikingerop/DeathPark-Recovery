namespace System.Data.SqlTypes;

[Token(Token = "0x20000BC")]
[XmlSchemaProvider("GetXsdType")]
public sealed class SqlXml : INullable, IXmlSerializable
{
	[Token(Token = "0x4000411")]
	private static readonly Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> s_sqlReaderDelegate; //Field offset: 0x0
	[Token(Token = "0x4000412")]
	private static readonly XmlReaderSettings s_defaultXmlReaderSettings; //Field offset: 0x8
	[Token(Token = "0x4000413")]
	private static readonly XmlReaderSettings s_defaultXmlReaderSettingsCloseInput; //Field offset: 0x10
	[Token(Token = "0x4000414")]
	private static MethodInfo s_createSqlReaderMethodInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000415")]
	private MethodInfo _createSqlReaderMethodInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000416")]
	private bool _fNotNull; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000417")]
	private Stream _stream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000418")]
	private bool _firstCreateReader; //Field offset: 0x28

	[Token(Token = "0x17000171")]
	private static MethodInfo CreateSqlReaderMethodInfo
	{
		[Address(RVA = "0x14EB8DC", Offset = "0x14EB8DC", Length = "0x118")]
		[Token(Token = "0x6000A52")]
		private get { } //Length: 280
	}

	[Token(Token = "0x17000172")]
	public override bool IsNull
	{
		[Address(RVA = "0x14EB85C", Offset = "0x14EB85C", Length = "0x10")]
		[Token(Token = "0x6000A53")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x14EC26C", Offset = "0x14EC26C", Length = "0xDC")]
	[Token(Token = "0x6000A59")]
	private static SqlXml() { }

	[Address(RVA = "0x14EB6D0", Offset = "0x14EB6D0", Length = "0x28")]
	[Token(Token = "0x6000A4E")]
	public SqlXml() { }

	[Address(RVA = "0x14EB70C", Offset = "0x14EB70C", Length = "0x150")]
	[Token(Token = "0x6000A4F")]
	public XmlReader CreateReader() { }

	[Address(RVA = "0x14EBDCC", Offset = "0x14EBDCC", Length = "0xEC")]
	[Token(Token = "0x6000A51")]
	private static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> CreateSqlReaderDelegate() { }

	[Address(RVA = "0x14EB9F4", Offset = "0x14EB9F4", Length = "0x1D8")]
	[Token(Token = "0x6000A50")]
	internal static XmlReader CreateSqlXmlReader(Stream stream, bool closeInput = false, bool throwTargetInvocationExceptions = false) { }

	[Address(RVA = "0x14EB8DC", Offset = "0x14EB8DC", Length = "0x118")]
	[Token(Token = "0x6000A52")]
	private static MethodInfo get_CreateSqlReaderMethodInfo() { }

	[Address(RVA = "0x14EB85C", Offset = "0x14EB85C", Length = "0x10")]
	[Token(Token = "0x6000A53")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14EC1E0", Offset = "0x14EC1E0", Length = "0x8C")]
	[Token(Token = "0x6000A58")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14EB6F8", Offset = "0x14EB6F8", Length = "0x14")]
	[Token(Token = "0x6000A54")]
	private void SetNull() { }

	[Address(RVA = "0x14EBEB8", Offset = "0x14EBEB8", Length = "0x8")]
	[Token(Token = "0x6000A55")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14EBEC0", Offset = "0x14EBEC0", Length = "0x1D0")]
	[Token(Token = "0x6000A56")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	[Address(RVA = "0x14EC090", Offset = "0x14EC090", Length = "0x150")]
	[Token(Token = "0x6000A57")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

}

