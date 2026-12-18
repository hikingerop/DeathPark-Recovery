namespace System.Xml;

[Token(Token = "0x20000A5")]
public class XmlNodeChangedEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000488")]
	private XmlNodeChangedAction action; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000489")]
	private XmlNode node; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400048A")]
	private XmlNode oldParent; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400048B")]
	private XmlNode newParent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400048C")]
	private string oldValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400048D")]
	private string newValue; //Field offset: 0x38

	[Token(Token = "0x1700026D")]
	public XmlNodeChangedAction Action
	{
		[Address(RVA = "0x163EA6C", Offset = "0x163EA6C", Length = "0x8")]
		[Token(Token = "0x600091E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x163E9D0", Offset = "0x163E9D0", Length = "0x9C")]
	[Token(Token = "0x600091D")]
	public XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	[Address(RVA = "0x163EA6C", Offset = "0x163EA6C", Length = "0x8")]
	[Token(Token = "0x600091E")]
	public XmlNodeChangedAction get_Action() { }

}

