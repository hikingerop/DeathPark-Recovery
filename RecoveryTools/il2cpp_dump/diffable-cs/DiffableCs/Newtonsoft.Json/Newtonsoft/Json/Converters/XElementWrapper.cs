namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200011C")]
internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
{
	[FieldOffset(Offset = "0x20")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40003B1")]
	private List<IXmlNode> _attributes; //Field offset: 0x20

	[Token(Token = "0x170001A7")]
	public virtual List<IXmlNode> Attributes
	{
		[Address(RVA = "0x1394118", Offset = "0x1394118", Length = "0x4C0")]
		[Token(Token = "0x60008D8")]
		 get { } //Length: 1216
	}

	[Token(Token = "0x170001A6")]
	private XElement Element
	{
		[Address(RVA = "0x1393FFC", Offset = "0x1393FFC", Length = "0x78")]
		[Token(Token = "0x60008D5")]
		private get { } //Length: 120
	}

	[Token(Token = "0x170001AB")]
	public override bool IsEmpty
	{
		[Address(RVA = "0x1394B14", Offset = "0x1394B14", Length = "0x1C")]
		[Token(Token = "0x60008DF")]
		 get { } //Length: 28
	}

	[Nullable(2)]
	[Token(Token = "0x170001A9")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1394ACC", Offset = "0x1394ACC", Length = "0x24")]
		[NullableContext(2)]
		[Token(Token = "0x60008DC")]
		 get { } //Length: 36
	}

	[Nullable(2)]
	[Token(Token = "0x170001AA")]
	public virtual string NamespaceUri
	{
		[Address(RVA = "0x1394AF0", Offset = "0x1394AF0", Length = "0x24")]
		[NullableContext(2)]
		[Token(Token = "0x60008DD")]
		 get { } //Length: 36
	}

	[Nullable(2)]
	[Token(Token = "0x170001A8")]
	public virtual string Value
	{
		[Address(RVA = "0x1394AB0", Offset = "0x1394AB0", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x60008DB")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13932C0", Offset = "0x13932C0", Length = "0x28")]
	[Token(Token = "0x60008D6")]
	public XElementWrapper(XElement element) { }

	[Address(RVA = "0x1394A88", Offset = "0x1394A88", Length = "0x28")]
	[Token(Token = "0x60008DA")]
	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	[Address(RVA = "0x1394118", Offset = "0x1394118", Length = "0x4C0")]
	[Token(Token = "0x60008D8")]
	public virtual List<IXmlNode> get_Attributes() { }

	[Address(RVA = "0x1393FFC", Offset = "0x1393FFC", Length = "0x78")]
	[Token(Token = "0x60008D5")]
	private XElement get_Element() { }

	[Address(RVA = "0x1394B14", Offset = "0x1394B14", Length = "0x1C")]
	[Token(Token = "0x60008DF")]
	public override bool get_IsEmpty() { }

	[Address(RVA = "0x1394ACC", Offset = "0x1394ACC", Length = "0x24")]
	[NullableContext(2)]
	[Token(Token = "0x60008DC")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1394AF0", Offset = "0x1394AF0", Length = "0x24")]
	[NullableContext(2)]
	[Token(Token = "0x60008DD")]
	public virtual string get_NamespaceUri() { }

	[Address(RVA = "0x1394AB0", Offset = "0x1394AB0", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x60008DB")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1394A48", Offset = "0x1394A48", Length = "0x40")]
	[Token(Token = "0x60008DE")]
	public override string GetPrefixOfNamespace(string namespaceUri) { }

	[Address(RVA = "0x13945D8", Offset = "0x13945D8", Length = "0x470")]
	[Token(Token = "0x60008D9")]
	private bool HasImplicitNamespaceAttribute(string namespaceUri) { }

	[Address(RVA = "0x1394074", Offset = "0x1394074", Length = "0xA4")]
	[Token(Token = "0x60008D7")]
	public override void SetAttributeNode(IXmlNode attribute) { }

}

