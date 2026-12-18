namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000109")]
internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003A6")]
	private readonly XmlDocument _document; //Field offset: 0x28

	[Nullable(2)]
	[Token(Token = "0x1700015A")]
	public override IXmlElement DocumentElement
	{
		[Address(RVA = "0x13917CC", Offset = "0x13917CC", Length = "0x98")]
		[NullableContext(2)]
		[Token(Token = "0x6000858")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x1390FE4", Offset = "0x1390FE4", Length = "0x2C")]
	[Token(Token = "0x600084B")]
	public XmlDocumentWrapper(XmlDocument document) { }

	[Address(RVA = "0x1391660", Offset = "0x1391660", Length = "0xA4")]
	[Token(Token = "0x6000856")]
	public override IXmlNode CreateAttribute(string name, string value) { }

	[Address(RVA = "0x1391720", Offset = "0x1391720", Length = "0xAC")]
	[Token(Token = "0x6000857")]
	public override IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	[Address(RVA = "0x1391148", Offset = "0x1391148", Length = "0x88")]
	[Token(Token = "0x600084E")]
	public override IXmlNode CreateCDataSection(string data) { }

	[Address(RVA = "0x1391038", Offset = "0x1391038", Length = "0x88")]
	[Token(Token = "0x600084C")]
	public override IXmlNode CreateComment(string data) { }

	[Address(RVA = "0x139151C", Offset = "0x139151C", Length = "0x84")]
	[Token(Token = "0x6000854")]
	public override IXmlElement CreateElement(string elementName) { }

	[Address(RVA = "0x13915CC", Offset = "0x13915CC", Length = "0x94")]
	[Token(Token = "0x6000855")]
	public override IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	[Address(RVA = "0x1391484", Offset = "0x1391484", Length = "0x98")]
	[Token(Token = "0x6000853")]
	public override IXmlNode CreateProcessingInstruction(string target, string data) { }

	[Address(RVA = "0x1391258", Offset = "0x1391258", Length = "0x88")]
	[Token(Token = "0x6000850")]
	public override IXmlNode CreateSignificantWhitespace(string text) { }

	[Address(RVA = "0x13910C0", Offset = "0x13910C0", Length = "0x88")]
	[Token(Token = "0x600084D")]
	public override IXmlNode CreateTextNode(string text) { }

	[Address(RVA = "0x13911D0", Offset = "0x13911D0", Length = "0x88")]
	[Token(Token = "0x600084F")]
	public override IXmlNode CreateWhitespace(string text) { }

	[Address(RVA = "0x13912E0", Offset = "0x13912E0", Length = "0xA4")]
	[Token(Token = "0x6000851")]
	public override IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[Address(RVA = "0x13913B0", Offset = "0x13913B0", Length = "0xA8")]
	[NullableContext(2)]
	[Token(Token = "0x6000852")]
	public override IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	[Address(RVA = "0x13917CC", Offset = "0x13917CC", Length = "0x98")]
	[NullableContext(2)]
	[Token(Token = "0x6000858")]
	public override IXmlElement get_DocumentElement() { }

}

