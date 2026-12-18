namespace System.Xml.Serialization;

[DefaultMember("Item")]
[Token(Token = "0x2000109")]
public class XmlArrayItemAttributes : CollectionBase
{

	[Token(Token = "0x17000322")]
	public XmlArrayItemAttribute Item
	{
		[Address(RVA = "0x16676B4", Offset = "0x16676B4", Length = "0x100")]
		[Token(Token = "0x6000C44")]
		 get { } //Length: 256
	}

	[Address(RVA = "0x1667938", Offset = "0x1667938", Length = "0x8")]
	[Token(Token = "0x6000C47")]
	public XmlArrayItemAttributes() { }

	[Address(RVA = "0x16677B4", Offset = "0x16677B4", Length = "0xB8")]
	[Token(Token = "0x6000C45")]
	public int Add(XmlArrayItemAttribute attribute) { }

	[Address(RVA = "0x166786C", Offset = "0x166786C", Length = "0xCC")]
	[Token(Token = "0x6000C46")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x16676B4", Offset = "0x16676B4", Length = "0x100")]
	[Token(Token = "0x6000C44")]
	public XmlArrayItemAttribute get_Item(int index) { }

}

