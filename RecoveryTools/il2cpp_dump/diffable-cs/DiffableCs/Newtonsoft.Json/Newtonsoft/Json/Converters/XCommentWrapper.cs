namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000117")]
internal class XCommentWrapper : XObjectWrapper
{

	[Token(Token = "0x17000191")]
	public virtual IXmlNode ParentNode
	{
		[Address(RVA = "0x1393C04", Offset = "0x1393C04", Length = "0x44")]
		[Token(Token = "0x60008B9")]
		 get { } //Length: 68
	}

	[Nullable(1)]
	[Token(Token = "0x1700018F")]
	private XComment Text
	{
		[Address(RVA = "0x1393B48", Offset = "0x1393B48", Length = "0x78")]
		[NullableContext(1)]
		[Token(Token = "0x60008B6")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000190")]
	public virtual string Value
	{
		[Address(RVA = "0x1393BE8", Offset = "0x1393BE8", Length = "0x1C")]
		[Token(Token = "0x60008B8")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1393BC0", Offset = "0x1393BC0", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x60008B7")]
	public XCommentWrapper(XComment text) { }

	[Address(RVA = "0x1393C04", Offset = "0x1393C04", Length = "0x44")]
	[Token(Token = "0x60008B9")]
	public virtual IXmlNode get_ParentNode() { }

	[Address(RVA = "0x1393B48", Offset = "0x1393B48", Length = "0x78")]
	[NullableContext(1)]
	[Token(Token = "0x60008B6")]
	private XComment get_Text() { }

	[Address(RVA = "0x1393BE8", Offset = "0x1393BE8", Length = "0x1C")]
	[Token(Token = "0x60008B8")]
	public virtual string get_Value() { }

}

