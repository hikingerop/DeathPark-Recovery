namespace Newtonsoft.Json.Converters;

[NullableContext(1)]
[Token(Token = "0x2000111")]
internal interface IXmlElement : IXmlNode
{

	[Token(Token = "0x17000175")]
	public bool IsEmpty
	{
		[Token(Token = "0x600088A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600088A")]
	public bool get_IsEmpty() { }

	[Token(Token = "0x6000889")]
	public string GetPrefixOfNamespace(string namespaceUri) { }

	[Token(Token = "0x6000888")]
	public void SetAttributeNode(IXmlNode attribute) { }

}

