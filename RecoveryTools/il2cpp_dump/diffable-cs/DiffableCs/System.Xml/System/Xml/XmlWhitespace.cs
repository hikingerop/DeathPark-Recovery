namespace System.Xml;

[Token(Token = "0x20000B0")]
public class XmlWhitespace : XmlCharacterData
{

	[Token(Token = "0x170002B3")]
	internal virtual bool IsText
	{
		[Address(RVA = "0x164364C", Offset = "0x164364C", Length = "0x8")]
		[Token(Token = "0x60009CC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002AF")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1643458", Offset = "0x1643458", Length = "0x28")]
		[Token(Token = "0x60009C4")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002AE")]
	public virtual string Name
	{
		[Address(RVA = "0x1643430", Offset = "0x1643430", Length = "0x28")]
		[Token(Token = "0x60009C3")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002B0")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1643480", Offset = "0x1643480", Length = "0x8")]
		[Token(Token = "0x60009C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B1")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1643488", Offset = "0x1643488", Length = "0x88")]
		[Token(Token = "0x60009C6")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170002B2")]
	public virtual string Value
	{
		[Address(RVA = "0x1643510", Offset = "0x1643510", Length = "0x10")]
		[Token(Token = "0x60009C7")]
		 get { } //Length: 16
		[Address(RVA = "0x1643520", Offset = "0x1643520", Length = "0x8C")]
		[Token(Token = "0x60009C8")]
		 set { } //Length: 140
	}

	[Address(RVA = "0x1643394", Offset = "0x1643394", Length = "0x9C")]
	[Token(Token = "0x60009C2")]
	protected private XmlWhitespace(string strData, XmlDocument doc) { }

	[Address(RVA = "0x16435AC", Offset = "0x16435AC", Length = "0x5C")]
	[Token(Token = "0x60009C9")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x164364C", Offset = "0x164364C", Length = "0x8")]
	[Token(Token = "0x60009CC")]
	internal virtual bool get_IsText() { }

	[Address(RVA = "0x1643458", Offset = "0x1643458", Length = "0x28")]
	[Token(Token = "0x60009C4")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1643430", Offset = "0x1643430", Length = "0x28")]
	[Token(Token = "0x60009C3")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1643480", Offset = "0x1643480", Length = "0x8")]
	[Token(Token = "0x60009C5")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1643488", Offset = "0x1643488", Length = "0x88")]
	[Token(Token = "0x60009C6")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x1643510", Offset = "0x1643510", Length = "0x10")]
	[Token(Token = "0x60009C7")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1643520", Offset = "0x1643520", Length = "0x8C")]
	[Token(Token = "0x60009C8")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x1643648", Offset = "0x1643648", Length = "0x4")]
	[Token(Token = "0x60009CB")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1643608", Offset = "0x1643608", Length = "0x40")]
	[Token(Token = "0x60009CA")]
	public virtual void WriteTo(XmlWriter w) { }

}

