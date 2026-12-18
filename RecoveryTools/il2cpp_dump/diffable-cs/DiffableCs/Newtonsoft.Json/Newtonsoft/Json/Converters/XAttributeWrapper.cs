namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200011B")]
internal class XAttributeWrapper : XObjectWrapper
{

	[Nullable(1)]
	[Token(Token = "0x170001A1")]
	private XAttribute Attribute
	{
		[Address(RVA = "0x1393EDC", Offset = "0x1393EDC", Length = "0x78")]
		[NullableContext(1)]
		[Token(Token = "0x60008CF")]
		private get { } //Length: 120
	}

	[Token(Token = "0x170001A3")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1393F70", Offset = "0x1393F70", Length = "0x24")]
		[Token(Token = "0x60008D2")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170001A4")]
	public virtual string NamespaceUri
	{
		[Address(RVA = "0x1393F94", Offset = "0x1393F94", Length = "0x24")]
		[Token(Token = "0x60008D3")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170001A5")]
	public virtual IXmlNode ParentNode
	{
		[Address(RVA = "0x1393FB8", Offset = "0x1393FB8", Length = "0x44")]
		[Token(Token = "0x60008D4")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170001A2")]
	public virtual string Value
	{
		[Address(RVA = "0x1393F54", Offset = "0x1393F54", Length = "0x1C")]
		[Token(Token = "0x60008D1")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1393448", Offset = "0x1393448", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x60008D0")]
	public XAttributeWrapper(XAttribute attribute) { }

	[Address(RVA = "0x1393EDC", Offset = "0x1393EDC", Length = "0x78")]
	[NullableContext(1)]
	[Token(Token = "0x60008CF")]
	private XAttribute get_Attribute() { }

	[Address(RVA = "0x1393F70", Offset = "0x1393F70", Length = "0x24")]
	[Token(Token = "0x60008D2")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1393F94", Offset = "0x1393F94", Length = "0x24")]
	[Token(Token = "0x60008D3")]
	public virtual string get_NamespaceUri() { }

	[Address(RVA = "0x1393FB8", Offset = "0x1393FB8", Length = "0x44")]
	[Token(Token = "0x60008D4")]
	public virtual IXmlNode get_ParentNode() { }

	[Address(RVA = "0x1393F54", Offset = "0x1393F54", Length = "0x1C")]
	[Token(Token = "0x60008D1")]
	public virtual string get_Value() { }

}

