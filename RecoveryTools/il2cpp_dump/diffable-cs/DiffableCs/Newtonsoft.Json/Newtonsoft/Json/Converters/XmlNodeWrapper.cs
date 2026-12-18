namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200010D")]
internal class XmlNodeWrapper : IXmlNode
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40003AA")]
	private readonly XmlNode _node; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40003AB")]
	private List<IXmlNode> _childNodes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40003AC")]
	private List<IXmlNode> _attributes; //Field offset: 0x20

	[Nullable(1)]
	[Token(Token = "0x17000168")]
	public override List<IXmlNode> Attributes
	{
		[Address(RVA = "0x1391FCC", Offset = "0x1391FCC", Length = "0x39C")]
		[NullableContext(1)]
		[Token(Token = "0x600086D")]
		 get { } //Length: 924
	}

	[Nullable(1)]
	[Token(Token = "0x17000167")]
	public override List<IXmlNode> ChildNodes
	{
		[Address(RVA = "0x1391AB4", Offset = "0x1391AB4", Length = "0x3A4")]
		[NullableContext(1)]
		[Token(Token = "0x600086B")]
		 get { } //Length: 932
	}

	[Token(Token = "0x17000169")]
	private bool HasAttributes
	{
		[Address(RVA = "0x1392368", Offset = "0x1392368", Length = "0xB0")]
		[Token(Token = "0x600086E")]
		private get { } //Length: 176
	}

	[Token(Token = "0x17000166")]
	public override string LocalName
	{
		[Address(RVA = "0x1391A94", Offset = "0x1391A94", Length = "0x20")]
		[Token(Token = "0x600086A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700016C")]
	public override string NamespaceUri
	{
		[Address(RVA = "0x1392580", Offset = "0x1392580", Length = "0x20")]
		[Token(Token = "0x6000873")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000165")]
	public override XmlNodeType NodeType
	{
		[Address(RVA = "0x1391A78", Offset = "0x1391A78", Length = "0x1C")]
		[Token(Token = "0x6000869")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700016A")]
	public override IXmlNode ParentNode
	{
		[Address(RVA = "0x1392418", Offset = "0x1392418", Length = "0xA8")]
		[Token(Token = "0x600086F")]
		 get { } //Length: 168
	}

	[Token(Token = "0x1700016B")]
	public override string Value
	{
		[Address(RVA = "0x13924C0", Offset = "0x13924C0", Length = "0x1C")]
		[Token(Token = "0x6000870")]
		 get { } //Length: 28
		[Address(RVA = "0x1391704", Offset = "0x1391704", Length = "0x1C")]
		[Token(Token = "0x6000871")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000164")]
	public override object WrappedNode
	{
		[Address(RVA = "0x1391A70", Offset = "0x1391A70", Length = "0x8")]
		[Token(Token = "0x6000868")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1391010", Offset = "0x1391010", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x6000867")]
	public XmlNodeWrapper(XmlNode node) { }

	[Address(RVA = "0x13924DC", Offset = "0x13924DC", Length = "0xA4")]
	[NullableContext(1)]
	[Token(Token = "0x6000872")]
	public override IXmlNode AppendChild(IXmlNode newChild) { }

	[Address(RVA = "0x1391FCC", Offset = "0x1391FCC", Length = "0x39C")]
	[NullableContext(1)]
	[Token(Token = "0x600086D")]
	public override List<IXmlNode> get_Attributes() { }

	[Address(RVA = "0x1391AB4", Offset = "0x1391AB4", Length = "0x3A4")]
	[NullableContext(1)]
	[Token(Token = "0x600086B")]
	public override List<IXmlNode> get_ChildNodes() { }

	[Address(RVA = "0x1392368", Offset = "0x1392368", Length = "0xB0")]
	[Token(Token = "0x600086E")]
	private bool get_HasAttributes() { }

	[Address(RVA = "0x1391A94", Offset = "0x1391A94", Length = "0x20")]
	[Token(Token = "0x600086A")]
	public override string get_LocalName() { }

	[Address(RVA = "0x1392580", Offset = "0x1392580", Length = "0x20")]
	[Token(Token = "0x6000873")]
	public override string get_NamespaceUri() { }

	[Address(RVA = "0x1391A78", Offset = "0x1391A78", Length = "0x1C")]
	[Token(Token = "0x6000869")]
	public override XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1392418", Offset = "0x1392418", Length = "0xA8")]
	[Token(Token = "0x600086F")]
	public override IXmlNode get_ParentNode() { }

	[Address(RVA = "0x13924C0", Offset = "0x13924C0", Length = "0x1C")]
	[Token(Token = "0x6000870")]
	public override string get_Value() { }

	[Address(RVA = "0x1391A70", Offset = "0x1391A70", Length = "0x8")]
	[Token(Token = "0x6000868")]
	public override object get_WrappedNode() { }

	[Address(RVA = "0x1391704", Offset = "0x1391704", Length = "0x1C")]
	[Token(Token = "0x6000871")]
	public override void set_Value(string value) { }

	[Address(RVA = "0x1391E58", Offset = "0x1391E58", Length = "0x174")]
	[NullableContext(1)]
	[Token(Token = "0x600086C")]
	internal static IXmlNode WrapNode(XmlNode node) { }

}

