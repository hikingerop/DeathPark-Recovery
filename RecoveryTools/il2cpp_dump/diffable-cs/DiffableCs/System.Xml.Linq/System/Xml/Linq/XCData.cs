namespace System.Xml.Linq;

[Token(Token = "0x2000007")]
public class XCData : XText
{

	[Token(Token = "0x17000005")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x15441C8", Offset = "0x15441C8", Length = "0x8")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15440D4", Offset = "0x15440D4", Length = "0x4")]
	[Token(Token = "0x600000F")]
	public XCData(string value) { }

	[Address(RVA = "0x154414C", Offset = "0x154414C", Length = "0x4")]
	[Token(Token = "0x6000010")]
	public XCData(XCData other) { }

	[Address(RVA = "0x154423C", Offset = "0x154423C", Length = "0x58")]
	[Token(Token = "0x6000013")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x15441C8", Offset = "0x15441C8", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x15441D0", Offset = "0x15441D0", Length = "0x6C")]
	[Token(Token = "0x6000012")]
	public virtual void WriteTo(XmlWriter writer) { }

}

