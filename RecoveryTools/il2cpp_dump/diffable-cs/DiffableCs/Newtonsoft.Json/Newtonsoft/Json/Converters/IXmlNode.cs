namespace Newtonsoft.Json.Converters;

[NullableContext(2)]
[Token(Token = "0x2000112")]
internal interface IXmlNode
{

	[Nullable(1)]
	[Token(Token = "0x17000179")]
	public List<IXmlNode> Attributes
	{
		[NullableContext(1)]
		[Token(Token = "0x600088E")]
		 get { } //Length: 0
	}

	[Nullable(1)]
	[Token(Token = "0x17000178")]
	public List<IXmlNode> ChildNodes
	{
		[NullableContext(1)]
		[Token(Token = "0x600088D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000177")]
	public string LocalName
	{
		[Token(Token = "0x600088C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700017C")]
	public string NamespaceUri
	{
		[Token(Token = "0x6000892")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000176")]
	public XmlNodeType NodeType
	{
		[Token(Token = "0x600088B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700017A")]
	public IXmlNode ParentNode
	{
		[Token(Token = "0x600088F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700017B")]
	public string Value
	{
		[Token(Token = "0x6000890")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700017D")]
	public object WrappedNode
	{
		[Token(Token = "0x6000893")]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	[Token(Token = "0x6000891")]
	public IXmlNode AppendChild(IXmlNode newChild) { }

	[NullableContext(1)]
	[Token(Token = "0x600088E")]
	public List<IXmlNode> get_Attributes() { }

	[NullableContext(1)]
	[Token(Token = "0x600088D")]
	public List<IXmlNode> get_ChildNodes() { }

	[Token(Token = "0x600088C")]
	public string get_LocalName() { }

	[Token(Token = "0x6000892")]
	public string get_NamespaceUri() { }

	[Token(Token = "0x600088B")]
	public XmlNodeType get_NodeType() { }

	[Token(Token = "0x600088F")]
	public IXmlNode get_ParentNode() { }

	[Token(Token = "0x6000890")]
	public string get_Value() { }

	[Token(Token = "0x6000893")]
	public object get_WrappedNode() { }

}

