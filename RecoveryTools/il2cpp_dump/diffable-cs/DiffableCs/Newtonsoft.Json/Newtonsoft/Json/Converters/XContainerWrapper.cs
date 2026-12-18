namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000119")]
internal class XContainerWrapper : XObjectWrapper
{
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40003AF")]
	private List<IXmlNode> _childNodes; //Field offset: 0x18

	[Token(Token = "0x17000196")]
	public virtual List<IXmlNode> ChildNodes
	{
		[Address(RVA = "0x1392954", Offset = "0x1392954", Length = "0x37C")]
		[Token(Token = "0x60008C0")]
		 get { } //Length: 892
	}

	[Token(Token = "0x17000195")]
	private XContainer Container
	{
		[Address(RVA = "0x1393CF8", Offset = "0x1393CF8", Length = "0x78")]
		[Token(Token = "0x60008BE")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000197")]
	protected override bool HasChildNodes
	{
		[Address(RVA = "0x1392D0C", Offset = "0x1392D0C", Length = "0x28")]
		[Token(Token = "0x60008C1")]
		 get { } //Length: 40
	}

	[Nullable(2)]
	[Token(Token = "0x17000198")]
	public virtual IXmlNode ParentNode
	{
		[Address(RVA = "0x1393D70", Offset = "0x1393D70", Length = "0x44")]
		[NullableContext(2)]
		[Token(Token = "0x60008C2")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x13927B0", Offset = "0x13927B0", Length = "0x28")]
	[Token(Token = "0x60008BF")]
	public XContainerWrapper(XContainer container) { }

	[Address(RVA = "0x1393670", Offset = "0x1393670", Length = "0xD0")]
	[Token(Token = "0x60008C4")]
	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	[Address(RVA = "0x1392954", Offset = "0x1392954", Length = "0x37C")]
	[Token(Token = "0x60008C0")]
	public virtual List<IXmlNode> get_ChildNodes() { }

	[Address(RVA = "0x1393CF8", Offset = "0x1393CF8", Length = "0x78")]
	[Token(Token = "0x60008BE")]
	private XContainer get_Container() { }

	[Address(RVA = "0x1392D0C", Offset = "0x1392D0C", Length = "0x28")]
	[Token(Token = "0x60008C1")]
	protected override bool get_HasChildNodes() { }

	[Address(RVA = "0x1393D70", Offset = "0x1393D70", Length = "0x44")]
	[NullableContext(2)]
	[Token(Token = "0x60008C2")]
	public virtual IXmlNode get_ParentNode() { }

	[Address(RVA = "0x1393840", Offset = "0x1393840", Length = "0x308")]
	[Token(Token = "0x60008C3")]
	internal static IXmlNode WrapNode(XObject node) { }

}

