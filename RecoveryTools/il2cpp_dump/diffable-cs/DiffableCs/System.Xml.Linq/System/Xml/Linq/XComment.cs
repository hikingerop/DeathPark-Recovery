namespace System.Xml.Linq;

[Token(Token = "0x2000008")]
public class XComment : XNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000007")]
	internal string value; //Field offset: 0x28

	[Token(Token = "0x17000006")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1544388", Offset = "0x1544388", Length = "0x8")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public string Value
	{
		[Address(RVA = "0x1544390", Offset = "0x1544390", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1544294", Offset = "0x1544294", Length = "0x74")]
	[Token(Token = "0x6000014")]
	public XComment(string value) { }

	[Address(RVA = "0x1544310", Offset = "0x1544310", Length = "0x78")]
	[Token(Token = "0x6000015")]
	public XComment(XComment other) { }

	[Address(RVA = "0x1544404", Offset = "0x1544404", Length = "0x58")]
	[Token(Token = "0x6000019")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x1544388", Offset = "0x1544388", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1544390", Offset = "0x1544390", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public string get_Value() { }

	[Address(RVA = "0x1544398", Offset = "0x1544398", Length = "0x6C")]
	[Token(Token = "0x6000018")]
	public virtual void WriteTo(XmlWriter writer) { }

}

