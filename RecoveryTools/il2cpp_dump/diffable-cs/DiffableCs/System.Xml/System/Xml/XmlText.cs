namespace System.Xml;

[Token(Token = "0x20000AE")]
public class XmlText : XmlCharacterData
{

	[Token(Token = "0x170002AB")]
	internal virtual bool IsText
	{
		[Address(RVA = "0x1643190", Offset = "0x1643190", Length = "0x8")]
		[Token(Token = "0x60009B7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002A7")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1642F64", Offset = "0x1642F64", Length = "0x28")]
		[Token(Token = "0x60009AF")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002A6")]
	public virtual string Name
	{
		[Address(RVA = "0x1642F3C", Offset = "0x1642F3C", Length = "0x28")]
		[Token(Token = "0x60009AE")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002A8")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1642F8C", Offset = "0x1642F8C", Length = "0x8")]
		[Token(Token = "0x60009B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A9")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1642F94", Offset = "0x1642F94", Length = "0x84")]
		[Token(Token = "0x60009B1")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170002AA")]
	public virtual string Value
	{
		[Address(RVA = "0x1643074", Offset = "0x1643074", Length = "0x10")]
		[Token(Token = "0x60009B3")]
		 get { } //Length: 16
		[Address(RVA = "0x1643084", Offset = "0x1643084", Length = "0xC8")]
		[Token(Token = "0x60009B4")]
		 set { } //Length: 200
	}

	[Address(RVA = "0x1642F28", Offset = "0x1642F28", Length = "0xC")]
	[Token(Token = "0x60009AC")]
	internal XmlText(string strData) { }

	[Address(RVA = "0x1642F34", Offset = "0x1642F34", Length = "0x8")]
	[Token(Token = "0x60009AD")]
	protected private XmlText(string strData, XmlDocument doc) { }

	[Address(RVA = "0x1643018", Offset = "0x1643018", Length = "0x5C")]
	[Token(Token = "0x60009B2")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1643190", Offset = "0x1643190", Length = "0x8")]
	[Token(Token = "0x60009B7")]
	internal virtual bool get_IsText() { }

	[Address(RVA = "0x1642F64", Offset = "0x1642F64", Length = "0x28")]
	[Token(Token = "0x60009AF")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1642F3C", Offset = "0x1642F3C", Length = "0x28")]
	[Token(Token = "0x60009AE")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1642F8C", Offset = "0x1642F8C", Length = "0x8")]
	[Token(Token = "0x60009B0")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1642F94", Offset = "0x1642F94", Length = "0x84")]
	[Token(Token = "0x60009B1")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x1643074", Offset = "0x1643074", Length = "0x10")]
	[Token(Token = "0x60009B3")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1643084", Offset = "0x1643084", Length = "0xC8")]
	[Token(Token = "0x60009B4")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x164318C", Offset = "0x164318C", Length = "0x4")]
	[Token(Token = "0x60009B6")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x164314C", Offset = "0x164314C", Length = "0x40")]
	[Token(Token = "0x60009B5")]
	public virtual void WriteTo(XmlWriter w) { }

}

