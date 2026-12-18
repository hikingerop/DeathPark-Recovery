namespace System.Xml.Serialization;

[Token(Token = "0x200013C")]
internal class XmlTypeMapMemberExpandable : XmlTypeMapMemberElement
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006CB")]
	private int _flatArrayIndex; //Field offset: 0x78

	[Token(Token = "0x1700038A")]
	public int FlatArrayIndex
	{
		[Address(RVA = "0x1687A0C", Offset = "0x1687A0C", Length = "0x8")]
		[Token(Token = "0x6000DF4")]
		 get { } //Length: 8
		[Address(RVA = "0x1687A14", Offset = "0x1687A14", Length = "0x8")]
		[Token(Token = "0x6000DF5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1687A1C", Offset = "0x1687A1C", Length = "0x4")]
	[Token(Token = "0x6000DF6")]
	public XmlTypeMapMemberExpandable() { }

	[Address(RVA = "0x1687A0C", Offset = "0x1687A0C", Length = "0x8")]
	[Token(Token = "0x6000DF4")]
	public int get_FlatArrayIndex() { }

	[Address(RVA = "0x1687A14", Offset = "0x1687A14", Length = "0x8")]
	[Token(Token = "0x6000DF5")]
	public void set_FlatArrayIndex(int value) { }

}

