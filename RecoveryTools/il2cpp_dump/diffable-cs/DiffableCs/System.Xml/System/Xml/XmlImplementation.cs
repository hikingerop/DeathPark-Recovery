namespace System.Xml;

[Token(Token = "0x200009C")]
public class XmlImplementation
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000472")]
	private XmlNameTable nameTable; //Field offset: 0x10

	[Token(Token = "0x17000238")]
	internal XmlNameTable NameTable
	{
		[Address(RVA = "0x1636B50", Offset = "0x1636B50", Length = "0x8")]
		[Token(Token = "0x600088C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x162FDC4", Offset = "0x162FDC4", Length = "0x64")]
	[Token(Token = "0x6000889")]
	public XmlImplementation() { }

	[Address(RVA = "0x1630248", Offset = "0x1630248", Length = "0x28")]
	[Token(Token = "0x600088A")]
	public XmlImplementation(XmlNameTable nt) { }

	[Address(RVA = "0x1636AF8", Offset = "0x1636AF8", Length = "0x58")]
	[Token(Token = "0x600088B")]
	public override XmlDocument CreateDocument() { }

	[Address(RVA = "0x1636B50", Offset = "0x1636B50", Length = "0x8")]
	[Token(Token = "0x600088C")]
	internal XmlNameTable get_NameTable() { }

}

