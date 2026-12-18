namespace System.Xml.Serialization;

[Token(Token = "0x2000144")]
internal class ListMap : ObjectMap
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006E9")]
	private XmlTypeMapElementInfoList _itemInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006EA")]
	private string _choiceMember; //Field offset: 0x18

	[Token(Token = "0x170003A5")]
	public string ChoiceMember
	{
		[Address(RVA = "0x168A47C", Offset = "0x168A47C", Length = "0x8")]
		[Token(Token = "0x6000E29")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003A6")]
	public XmlTypeMapElementInfoList ItemInfo
	{
		[Address(RVA = "0x168A484", Offset = "0x168A484", Length = "0x8")]
		[Token(Token = "0x6000E2A")]
		 get { } //Length: 8
		[Address(RVA = "0x168A48C", Offset = "0x168A48C", Length = "0x8")]
		[Token(Token = "0x6000E2B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x168AB9C", Offset = "0x168AB9C", Length = "0x8")]
	[Token(Token = "0x6000E32")]
	public ListMap() { }

	[Address(RVA = "0x168AA3C", Offset = "0x168AA3C", Length = "0x158")]
	[Token(Token = "0x6000E30")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x16845DC", Offset = "0x16845DC", Length = "0x7E0")]
	[Token(Token = "0x6000E2C")]
	public XmlTypeMapElementInfo FindElement(object ob, int index, object memberValue) { }

	[Address(RVA = "0x168A494", Offset = "0x168A494", Length = "0x2EC")]
	[Token(Token = "0x6000E2D")]
	public XmlTypeMapElementInfo FindElement(string elementName, string ns) { }

	[Address(RVA = "0x168A780", Offset = "0x168A780", Length = "0x2BC")]
	[Token(Token = "0x6000E2E")]
	public XmlTypeMapElementInfo FindTextElement() { }

	[Address(RVA = "0x168A484", Offset = "0x168A484", Length = "0x8")]
	[Token(Token = "0x6000E2A")]
	public XmlTypeMapElementInfoList get_ItemInfo() { }

	[Address(RVA = "0x16843D0", Offset = "0x16843D0", Length = "0x20C")]
	[Token(Token = "0x6000E2F")]
	public void GetArrayType(int itemCount, out string localName, out string ns) { }

	[Address(RVA = "0x168AB94", Offset = "0x168AB94", Length = "0x8")]
	[Token(Token = "0x6000E31")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x168A47C", Offset = "0x168A47C", Length = "0x8")]
	[Token(Token = "0x6000E29")]
	public void set_ChoiceMember(string value) { }

	[Address(RVA = "0x168A48C", Offset = "0x168A48C", Length = "0x8")]
	[Token(Token = "0x6000E2B")]
	public void set_ItemInfo(XmlTypeMapElementInfoList value) { }

}

