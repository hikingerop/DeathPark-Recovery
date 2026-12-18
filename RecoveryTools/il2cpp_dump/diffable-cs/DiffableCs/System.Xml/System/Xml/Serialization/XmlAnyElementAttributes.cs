namespace System.Xml.Serialization;

[DefaultMember("Item")]
[Token(Token = "0x2000106")]
public class XmlAnyElementAttributes : CollectionBase
{

	[Token(Token = "0x17000313")]
	public XmlAnyElementAttribute Item
	{
		[Address(RVA = "0x1666E4C", Offset = "0x1666E4C", Length = "0x100")]
		[Token(Token = "0x6000C30")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000314")]
	internal int Order
	{
		[Address(RVA = "0x16670D0", Offset = "0x16670D0", Length = "0x29C")]
		[Token(Token = "0x6000C33")]
		internal get { } //Length: 668
	}

	[Address(RVA = "0x166736C", Offset = "0x166736C", Length = "0x8")]
	[Token(Token = "0x6000C34")]
	public XmlAnyElementAttributes() { }

	[Address(RVA = "0x1666F4C", Offset = "0x1666F4C", Length = "0xB8")]
	[Token(Token = "0x6000C31")]
	public int Add(XmlAnyElementAttribute attribute) { }

	[Address(RVA = "0x1667004", Offset = "0x1667004", Length = "0xCC")]
	[Token(Token = "0x6000C32")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1666E4C", Offset = "0x1666E4C", Length = "0x100")]
	[Token(Token = "0x6000C30")]
	public XmlAnyElementAttribute get_Item(int index) { }

	[Address(RVA = "0x16670D0", Offset = "0x16670D0", Length = "0x29C")]
	[Token(Token = "0x6000C33")]
	internal int get_Order() { }

}

