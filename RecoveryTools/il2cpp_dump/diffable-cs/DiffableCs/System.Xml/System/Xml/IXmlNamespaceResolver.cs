namespace System.Xml;

[Token(Token = "0x20000B6")]
public interface IXmlNamespaceResolver
{

	[Token(Token = "0x60009E8")]
	public IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Token(Token = "0x60009E9")]
	public string LookupNamespace(string prefix) { }

	[Token(Token = "0x60009EA")]
	public string LookupPrefix(string namespaceName) { }

}

