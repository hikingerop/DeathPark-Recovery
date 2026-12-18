namespace System.Xml.Serialization;

[Token(Token = "0x200013D")]
internal class XmlTypeMapMemberFlatList : XmlTypeMapMemberExpandable
{
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40006CC")]
	private ListMap _listMap; //Field offset: 0x80

	[Token(Token = "0x1700038B")]
	public ListMap ListMap
	{
		[Address(RVA = "0x1687A20", Offset = "0x1687A20", Length = "0x8")]
		[Token(Token = "0x6000DF7")]
		 get { } //Length: 8
		[Address(RVA = "0x1687A28", Offset = "0x1687A28", Length = "0x8")]
		[Token(Token = "0x6000DF8")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1687A30", Offset = "0x1687A30", Length = "0x4")]
	[Token(Token = "0x6000DF9")]
	public XmlTypeMapMemberFlatList() { }

	[Address(RVA = "0x1687A20", Offset = "0x1687A20", Length = "0x8")]
	[Token(Token = "0x6000DF7")]
	public ListMap get_ListMap() { }

	[Address(RVA = "0x1687A28", Offset = "0x1687A28", Length = "0x8")]
	[Token(Token = "0x6000DF8")]
	public void set_ListMap(ListMap value) { }

}

