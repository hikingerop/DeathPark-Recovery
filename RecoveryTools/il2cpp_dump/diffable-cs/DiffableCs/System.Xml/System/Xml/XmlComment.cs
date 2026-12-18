namespace System.Xml;

[Token(Token = "0x2000093")]
public class XmlComment : XmlCharacterData
{

	[Token(Token = "0x170001DB")]
	public virtual string LocalName
	{
		[Address(RVA = "0x162F2A4", Offset = "0x162F2A4", Length = "0x28")]
		[Token(Token = "0x60007A5")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DA")]
	public virtual string Name
	{
		[Address(RVA = "0x162F27C", Offset = "0x162F27C", Length = "0x28")]
		[Token(Token = "0x60007A4")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DC")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x162F2CC", Offset = "0x162F2CC", Length = "0x8")]
		[Token(Token = "0x60007A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x162F250", Offset = "0x162F250", Length = "0x2C")]
	[Token(Token = "0x60007A3")]
	protected private XmlComment(string comment, XmlDocument doc) { }

	[Address(RVA = "0x162F2D4", Offset = "0x162F2D4", Length = "0x5C")]
	[Token(Token = "0x60007A7")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x162F2A4", Offset = "0x162F2A4", Length = "0x28")]
	[Token(Token = "0x60007A5")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x162F27C", Offset = "0x162F27C", Length = "0x28")]
	[Token(Token = "0x60007A4")]
	public virtual string get_Name() { }

	[Address(RVA = "0x162F2CC", Offset = "0x162F2CC", Length = "0x8")]
	[Token(Token = "0x60007A6")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x162F370", Offset = "0x162F370", Length = "0x4")]
	[Token(Token = "0x60007A9")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x162F330", Offset = "0x162F330", Length = "0x40")]
	[Token(Token = "0x60007A8")]
	public virtual void WriteTo(XmlWriter w) { }

}

