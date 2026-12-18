namespace System.Xml;

[Token(Token = "0x2000046")]
internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000151")]
	private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver; //Field offset: 0x28

	[Address(RVA = "0x16075D4", Offset = "0x16075D4", Length = "0x98")]
	[Token(Token = "0x600022E")]
	public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader) { }

	[Address(RVA = "0x16086EC", Offset = "0x16086EC", Length = "0xA8")]
	[Token(Token = "0x600022F")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x1608794", Offset = "0x1608794", Length = "0xAC")]
	[Token(Token = "0x6000230")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x1608840", Offset = "0x1608840", Length = "0xAC")]
	[Token(Token = "0x6000231")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

