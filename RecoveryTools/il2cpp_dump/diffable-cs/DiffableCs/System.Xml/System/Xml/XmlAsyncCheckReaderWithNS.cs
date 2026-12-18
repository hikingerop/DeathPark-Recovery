namespace System.Xml;

[Token(Token = "0x2000044")]
internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400014F")]
	private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver; //Field offset: 0x20

	[Address(RVA = "0x1607704", Offset = "0x1607704", Length = "0x98")]
	[Token(Token = "0x6000226")]
	public XmlAsyncCheckReaderWithNS(XmlReader reader) { }

	[Address(RVA = "0x1608304", Offset = "0x1608304", Length = "0xA8")]
	[Token(Token = "0x6000227")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x16083AC", Offset = "0x16083AC", Length = "0xAC")]
	[Token(Token = "0x6000228")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x1608458", Offset = "0x1608458", Length = "0xAC")]
	[Token(Token = "0x6000229")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

