namespace System.Xml.Serialization;

[DefaultMember("Item")]
[Token(Token = "0x2000110")]
public class XmlElementAttributes : CollectionBase
{

	[Token(Token = "0x17000340")]
	public XmlElementAttribute Item
	{
		[Address(RVA = "0x166B36C", Offset = "0x166B36C", Length = "0x100")]
		[Token(Token = "0x6000C78")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000341")]
	internal int Order
	{
		[Address(RVA = "0x1669BC4", Offset = "0x1669BC4", Length = "0x29C")]
		[Token(Token = "0x6000C7B")]
		internal get { } //Length: 668
	}

	[Address(RVA = "0x16684B4", Offset = "0x16684B4", Length = "0x8")]
	[Token(Token = "0x6000C7C")]
	public XmlElementAttributes() { }

	[Address(RVA = "0x1668B20", Offset = "0x1668B20", Length = "0xB8")]
	[Token(Token = "0x6000C79")]
	public int Add(XmlElementAttribute attribute) { }

	[Address(RVA = "0x1668C40", Offset = "0x1668C40", Length = "0xCC")]
	[Token(Token = "0x6000C7A")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x166B36C", Offset = "0x166B36C", Length = "0x100")]
	[Token(Token = "0x6000C78")]
	public XmlElementAttribute get_Item(int index) { }

	[Address(RVA = "0x1669BC4", Offset = "0x1669BC4", Length = "0x29C")]
	[Token(Token = "0x6000C7B")]
	internal int get_Order() { }

}

