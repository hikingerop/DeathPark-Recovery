namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000115")]
internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
{

	[Token(Token = "0x17000189")]
	public virtual List<IXmlNode> ChildNodes
	{
		[Address(RVA = "0x13927D8", Offset = "0x13927D8", Length = "0x17C")]
		[Token(Token = "0x60008A2")]
		 get { } //Length: 380
	}

	[Token(Token = "0x17000188")]
	private XDocument Document
	{
		[Address(RVA = "0x1392710", Offset = "0x1392710", Length = "0x78")]
		[Token(Token = "0x60008A0")]
		private get { } //Length: 120
	}

	[Nullable(2)]
	[Token(Token = "0x1700018B")]
	public override IXmlElement DocumentElement
	{
		[Address(RVA = "0x1393534", Offset = "0x1393534", Length = "0x9C")]
		[NullableContext(2)]
		[Token(Token = "0x60008B0")]
		 get { } //Length: 156
	}

	[Token(Token = "0x1700018A")]
	protected virtual bool HasChildNodes
	{
		[Address(RVA = "0x1392CD0", Offset = "0x1392CD0", Length = "0x3C")]
		[Token(Token = "0x60008A3")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1392788", Offset = "0x1392788", Length = "0x28")]
	[Token(Token = "0x60008A1")]
	public XDocumentWrapper(XDocument document) { }

	[Address(RVA = "0x13935D0", Offset = "0x13935D0", Length = "0xA0")]
	[Token(Token = "0x60008B1")]
	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	[Address(RVA = "0x1393470", Offset = "0x1393470", Length = "0xC4")]
	[Token(Token = "0x60008AF")]
	public override IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	[Address(RVA = "0x139339C", Offset = "0x139339C", Length = "0xAC")]
	[Token(Token = "0x60008AE")]
	public override IXmlNode CreateAttribute(string name, string value) { }

	[Address(RVA = "0x1392E54", Offset = "0x1392E54", Length = "0x90")]
	[Token(Token = "0x60008A6")]
	public override IXmlNode CreateCDataSection(string data) { }

	[Address(RVA = "0x1392D34", Offset = "0x1392D34", Length = "0x90")]
	[Token(Token = "0x60008A4")]
	public override IXmlNode CreateComment(string text) { }

	[Address(RVA = "0x13932E8", Offset = "0x13932E8", Length = "0xB4")]
	[Token(Token = "0x60008AD")]
	public override IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	[Address(RVA = "0x139321C", Offset = "0x139321C", Length = "0xA4")]
	[Token(Token = "0x60008AC")]
	public override IXmlElement CreateElement(string elementName) { }

	[Address(RVA = "0x139315C", Offset = "0x139315C", Length = "0x98")]
	[Token(Token = "0x60008AB")]
	public override IXmlNode CreateProcessingInstruction(string target, string data) { }

	[Address(RVA = "0x1392F74", Offset = "0x1392F74", Length = "0x90")]
	[Token(Token = "0x60008A8")]
	public override IXmlNode CreateSignificantWhitespace(string text) { }

	[Address(RVA = "0x1392DC4", Offset = "0x1392DC4", Length = "0x90")]
	[Token(Token = "0x60008A5")]
	public override IXmlNode CreateTextNode(string text) { }

	[Address(RVA = "0x1392EE4", Offset = "0x1392EE4", Length = "0x90")]
	[Token(Token = "0x60008A7")]
	public override IXmlNode CreateWhitespace(string text) { }

	[Address(RVA = "0x1393004", Offset = "0x1393004", Length = "0xA8")]
	[Token(Token = "0x60008A9")]
	public override IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[Address(RVA = "0x13930AC", Offset = "0x13930AC", Length = "0xB0")]
	[NullableContext(2)]
	[Token(Token = "0x60008AA")]
	public override IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	[Address(RVA = "0x13927D8", Offset = "0x13927D8", Length = "0x17C")]
	[Token(Token = "0x60008A2")]
	public virtual List<IXmlNode> get_ChildNodes() { }

	[Address(RVA = "0x1392710", Offset = "0x1392710", Length = "0x78")]
	[Token(Token = "0x60008A0")]
	private XDocument get_Document() { }

	[Address(RVA = "0x1393534", Offset = "0x1393534", Length = "0x9C")]
	[NullableContext(2)]
	[Token(Token = "0x60008B0")]
	public override IXmlElement get_DocumentElement() { }

	[Address(RVA = "0x1392CD0", Offset = "0x1392CD0", Length = "0x3C")]
	[Token(Token = "0x60008A3")]
	protected virtual bool get_HasChildNodes() { }

}

