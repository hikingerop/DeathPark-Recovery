namespace System.Xml;

[Token(Token = "0x2000092")]
internal class XmlChildNodes : XmlNodeList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000428")]
	private XmlNode container; //Field offset: 0x10

	[Token(Token = "0x170001D9")]
	public virtual int Count
	{
		[Address(RVA = "0x162F154", Offset = "0x162F154", Length = "0x4C")]
		[Token(Token = "0x60007A1")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x162F0D0", Offset = "0x162F0D0", Length = "0x28")]
	[Token(Token = "0x600079F")]
	public XmlChildNodes(XmlNode container) { }

	[Address(RVA = "0x162F154", Offset = "0x162F154", Length = "0x4C")]
	[Token(Token = "0x60007A1")]
	public virtual int get_Count() { }

	[Address(RVA = "0x162F1A0", Offset = "0x162F1A0", Length = "0xB0")]
	[Token(Token = "0x60007A2")]
	public virtual IEnumerator GetEnumerator() { }

	[Address(RVA = "0x162F0F8", Offset = "0x162F0F8", Length = "0x5C")]
	[Token(Token = "0x60007A0")]
	public virtual XmlNode Item(int i) { }

}

