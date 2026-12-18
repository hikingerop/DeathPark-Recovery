namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000116")]
internal class XTextWrapper : XObjectWrapper
{

	[Token(Token = "0x1700018E")]
	public virtual IXmlNode ParentNode
	{
		[Address(RVA = "0x13937FC", Offset = "0x13937FC", Length = "0x44")]
		[Token(Token = "0x60008B5")]
		 get { } //Length: 68
	}

	[Nullable(1)]
	[Token(Token = "0x1700018C")]
	private XText Text
	{
		[Address(RVA = "0x1393740", Offset = "0x1393740", Length = "0x78")]
		[NullableContext(1)]
		[Token(Token = "0x60008B2")]
		private get { } //Length: 120
	}

	[Token(Token = "0x1700018D")]
	public virtual string Value
	{
		[Address(RVA = "0x13937E0", Offset = "0x13937E0", Length = "0x1C")]
		[Token(Token = "0x60008B4")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13937B8", Offset = "0x13937B8", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x60008B3")]
	public XTextWrapper(XText text) { }

	[Address(RVA = "0x13937FC", Offset = "0x13937FC", Length = "0x44")]
	[Token(Token = "0x60008B5")]
	public virtual IXmlNode get_ParentNode() { }

	[Address(RVA = "0x1393740", Offset = "0x1393740", Length = "0x78")]
	[NullableContext(1)]
	[Token(Token = "0x60008B2")]
	private XText get_Text() { }

	[Address(RVA = "0x13937E0", Offset = "0x13937E0", Length = "0x1C")]
	[Token(Token = "0x60008B4")]
	public virtual string get_Value() { }

}

