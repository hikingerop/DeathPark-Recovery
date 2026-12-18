namespace Newtonsoft.Json.Converters;

[NullableContext(1)]
[Token(Token = "0x200010E")]
internal interface IXmlDocument : IXmlNode
{

	[Nullable(2)]
	[Token(Token = "0x1700016D")]
	public IXmlElement DocumentElement
	{
		[NullableContext(2)]
		[Token(Token = "0x6000880")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600087E")]
	public IXmlNode CreateAttribute(string name, string value) { }

	[Token(Token = "0x600087F")]
	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	[Token(Token = "0x6000876")]
	public IXmlNode CreateCDataSection(string data) { }

	[Token(Token = "0x6000874")]
	public IXmlNode CreateComment(string text) { }

	[Token(Token = "0x600087C")]
	public IXmlElement CreateElement(string elementName) { }

	[Token(Token = "0x600087D")]
	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	[Token(Token = "0x600087B")]
	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	[Token(Token = "0x6000878")]
	public IXmlNode CreateSignificantWhitespace(string text) { }

	[Token(Token = "0x6000875")]
	public IXmlNode CreateTextNode(string text) { }

	[Token(Token = "0x6000877")]
	public IXmlNode CreateWhitespace(string text) { }

	[Token(Token = "0x6000879")]
	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[NullableContext(2)]
	[Token(Token = "0x600087A")]
	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	[NullableContext(2)]
	[Token(Token = "0x6000880")]
	public IXmlElement get_DocumentElement() { }

}

