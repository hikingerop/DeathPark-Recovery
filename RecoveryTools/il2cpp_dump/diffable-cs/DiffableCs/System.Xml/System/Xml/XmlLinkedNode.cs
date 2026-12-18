namespace System.Xml;

[Token(Token = "0x200009D")]
public abstract class XmlLinkedNode : XmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000473")]
	internal XmlLinkedNode next; //Field offset: 0x18

	[Token(Token = "0x1700023A")]
	public virtual XmlNode NextSibling
	{
		[Address(RVA = "0x1636BC0", Offset = "0x1636BC0", Length = "0x50")]
		[Token(Token = "0x600088F")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000239")]
	public virtual XmlNode PreviousSibling
	{
		[Address(RVA = "0x1636B58", Offset = "0x1636B58", Length = "0x68")]
		[Token(Token = "0x600088E")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x162EE20", Offset = "0x162EE20", Length = "0x1C")]
	[Token(Token = "0x600088D")]
	internal XmlLinkedNode(XmlDocument doc) { }

	[Address(RVA = "0x1636BC0", Offset = "0x1636BC0", Length = "0x50")]
	[Token(Token = "0x600088F")]
	public virtual XmlNode get_NextSibling() { }

	[Address(RVA = "0x1636B58", Offset = "0x1636B58", Length = "0x68")]
	[Token(Token = "0x600088E")]
	public virtual XmlNode get_PreviousSibling() { }

}

