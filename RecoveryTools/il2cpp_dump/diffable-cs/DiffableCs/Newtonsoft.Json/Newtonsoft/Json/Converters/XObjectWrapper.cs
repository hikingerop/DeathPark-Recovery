namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200011A")]
internal class XObjectWrapper : IXmlNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003B0")]
	private readonly XObject _xmlObject; //Field offset: 0x10

	[Nullable(1)]
	[Token(Token = "0x1700019D")]
	public override List<IXmlNode> Attributes
	{
		[Address(RVA = "0x1393E34", Offset = "0x1393E34", Length = "0x58")]
		[NullableContext(1)]
		[Token(Token = "0x60008CA")]
		 get { } //Length: 88
	}

	[Nullable(1)]
	[Token(Token = "0x1700019C")]
	public override List<IXmlNode> ChildNodes
	{
		[Address(RVA = "0x1393DDC", Offset = "0x1393DDC", Length = "0x58")]
		[NullableContext(1)]
		[Token(Token = "0x60008C9")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700019B")]
	public override string LocalName
	{
		[Address(RVA = "0x1393DD4", Offset = "0x1393DD4", Length = "0x8")]
		[Token(Token = "0x60008C8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A0")]
	public override string NamespaceUri
	{
		[Address(RVA = "0x1393ED4", Offset = "0x1393ED4", Length = "0x8")]
		[Token(Token = "0x60008CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019A")]
	public override XmlNodeType NodeType
	{
		[Address(RVA = "0x1393DBC", Offset = "0x1393DBC", Length = "0x18")]
		[Token(Token = "0x60008C7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700019E")]
	public override IXmlNode ParentNode
	{
		[Address(RVA = "0x1393E8C", Offset = "0x1393E8C", Length = "0x8")]
		[Token(Token = "0x60008CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019F")]
	public override string Value
	{
		[Address(RVA = "0x1393E94", Offset = "0x1393E94", Length = "0x8")]
		[Token(Token = "0x60008CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000199")]
	public override object WrappedNode
	{
		[Address(RVA = "0x1393DB4", Offset = "0x1393DB4", Length = "0x8")]
		[Token(Token = "0x60008C6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13925D0", Offset = "0x13925D0", Length = "0x28")]
	[Token(Token = "0x60008C5")]
	public XObjectWrapper(XObject xmlObject) { }

	[Address(RVA = "0x1393E9C", Offset = "0x1393E9C", Length = "0x38")]
	[NullableContext(1)]
	[Token(Token = "0x60008CD")]
	public override IXmlNode AppendChild(IXmlNode newChild) { }

	[Address(RVA = "0x1393E34", Offset = "0x1393E34", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x60008CA")]
	public override List<IXmlNode> get_Attributes() { }

	[Address(RVA = "0x1393DDC", Offset = "0x1393DDC", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x60008C9")]
	public override List<IXmlNode> get_ChildNodes() { }

	[Address(RVA = "0x1393DD4", Offset = "0x1393DD4", Length = "0x8")]
	[Token(Token = "0x60008C8")]
	public override string get_LocalName() { }

	[Address(RVA = "0x1393ED4", Offset = "0x1393ED4", Length = "0x8")]
	[Token(Token = "0x60008CE")]
	public override string get_NamespaceUri() { }

	[Address(RVA = "0x1393DBC", Offset = "0x1393DBC", Length = "0x18")]
	[Token(Token = "0x60008C7")]
	public override XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1393E8C", Offset = "0x1393E8C", Length = "0x8")]
	[Token(Token = "0x60008CB")]
	public override IXmlNode get_ParentNode() { }

	[Address(RVA = "0x1393E94", Offset = "0x1393E94", Length = "0x8")]
	[Token(Token = "0x60008CC")]
	public override string get_Value() { }

	[Address(RVA = "0x1393DB4", Offset = "0x1393DB4", Length = "0x8")]
	[Token(Token = "0x60008C6")]
	public override object get_WrappedNode() { }

}

