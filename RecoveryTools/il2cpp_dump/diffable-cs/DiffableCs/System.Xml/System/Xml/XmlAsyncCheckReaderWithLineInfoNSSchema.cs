namespace System.Xml;

[Token(Token = "0x2000047")]
internal class XmlAsyncCheckReaderWithLineInfoNSSchema : XmlAsyncCheckReaderWithLineInfoNS, IXmlSchemaInfo
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000152")]
	private readonly IXmlSchemaInfo readerAsIXmlSchemaInfo; //Field offset: 0x30

	[Token(Token = "0x17000070")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.IsDefault
	{
		[Address(RVA = "0x160898C", Offset = "0x160898C", Length = "0xA4")]
		[Token(Token = "0x6000234")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000071")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.IsNil
	{
		[Address(RVA = "0x1608A30", Offset = "0x1608A30", Length = "0xA4")]
		[Token(Token = "0x6000235")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000072")]
	private override XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.MemberType
	{
		[Address(RVA = "0x1608AD4", Offset = "0x1608AD4", Length = "0xA4")]
		[Token(Token = "0x6000236")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000075")]
	private override XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.SchemaAttribute
	{
		[Address(RVA = "0x1608CC0", Offset = "0x1608CC0", Length = "0xA4")]
		[Token(Token = "0x6000239")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000074")]
	private override XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.SchemaElement
	{
		[Address(RVA = "0x1608C1C", Offset = "0x1608C1C", Length = "0xA4")]
		[Token(Token = "0x6000238")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000073")]
	private override XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.SchemaType
	{
		[Address(RVA = "0x1608B78", Offset = "0x1608B78", Length = "0xA4")]
		[Token(Token = "0x6000237")]
		private get { } //Length: 164
	}

	[Token(Token = "0x1700006F")]
	private override XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.Validity
	{
		[Address(RVA = "0x16088EC", Offset = "0x16088EC", Length = "0xA0")]
		[Token(Token = "0x6000233")]
		private get { } //Length: 160
	}

	[Address(RVA = "0x160753C", Offset = "0x160753C", Length = "0x98")]
	[Token(Token = "0x6000232")]
	public XmlAsyncCheckReaderWithLineInfoNSSchema(XmlReader reader) { }

	[Address(RVA = "0x160898C", Offset = "0x160898C", Length = "0xA4")]
	[Token(Token = "0x6000234")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.get_IsDefault() { }

	[Address(RVA = "0x1608A30", Offset = "0x1608A30", Length = "0xA4")]
	[Token(Token = "0x6000235")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.get_IsNil() { }

	[Address(RVA = "0x1608AD4", Offset = "0x1608AD4", Length = "0xA4")]
	[Token(Token = "0x6000236")]
	private override XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.get_MemberType() { }

	[Address(RVA = "0x1608CC0", Offset = "0x1608CC0", Length = "0xA4")]
	[Token(Token = "0x6000239")]
	private override XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.get_SchemaAttribute() { }

	[Address(RVA = "0x1608C1C", Offset = "0x1608C1C", Length = "0xA4")]
	[Token(Token = "0x6000238")]
	private override XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.get_SchemaElement() { }

	[Address(RVA = "0x1608B78", Offset = "0x1608B78", Length = "0xA4")]
	[Token(Token = "0x6000237")]
	private override XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.get_SchemaType() { }

	[Address(RVA = "0x16088EC", Offset = "0x16088EC", Length = "0xA0")]
	[Token(Token = "0x6000233")]
	private override XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.get_Validity() { }

}

