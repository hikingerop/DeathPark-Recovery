namespace System.Xml;

[Token(Token = "0x20000AD")]
public class XmlSignificantWhitespace : XmlCharacterData
{

	[Token(Token = "0x170002A5")]
	internal virtual bool IsText
	{
		[Address(RVA = "0x1642F20", Offset = "0x1642F20", Length = "0x8")]
		[Token(Token = "0x60009AB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002A1")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1642D2C", Offset = "0x1642D2C", Length = "0x28")]
		[Token(Token = "0x60009A3")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002A0")]
	public virtual string Name
	{
		[Address(RVA = "0x1642D04", Offset = "0x1642D04", Length = "0x28")]
		[Token(Token = "0x60009A2")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170002A2")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1642D54", Offset = "0x1642D54", Length = "0x8")]
		[Token(Token = "0x60009A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A3")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1642D5C", Offset = "0x1642D5C", Length = "0x88")]
		[Token(Token = "0x60009A5")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170002A4")]
	public virtual string Value
	{
		[Address(RVA = "0x1642E40", Offset = "0x1642E40", Length = "0x10")]
		[Token(Token = "0x60009A7")]
		 get { } //Length: 16
		[Address(RVA = "0x1642E50", Offset = "0x1642E50", Length = "0x8C")]
		[Token(Token = "0x60009A8")]
		 set { } //Length: 140
	}

	[Address(RVA = "0x1642C68", Offset = "0x1642C68", Length = "0x9C")]
	[Token(Token = "0x60009A1")]
	protected private XmlSignificantWhitespace(string strData, XmlDocument doc) { }

	[Address(RVA = "0x1642DE4", Offset = "0x1642DE4", Length = "0x5C")]
	[Token(Token = "0x60009A6")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1642F20", Offset = "0x1642F20", Length = "0x8")]
	[Token(Token = "0x60009AB")]
	internal virtual bool get_IsText() { }

	[Address(RVA = "0x1642D2C", Offset = "0x1642D2C", Length = "0x28")]
	[Token(Token = "0x60009A3")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1642D04", Offset = "0x1642D04", Length = "0x28")]
	[Token(Token = "0x60009A2")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1642D54", Offset = "0x1642D54", Length = "0x8")]
	[Token(Token = "0x60009A4")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1642D5C", Offset = "0x1642D5C", Length = "0x88")]
	[Token(Token = "0x60009A5")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x1642E40", Offset = "0x1642E40", Length = "0x10")]
	[Token(Token = "0x60009A7")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1642E50", Offset = "0x1642E50", Length = "0x8C")]
	[Token(Token = "0x60009A8")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x1642F1C", Offset = "0x1642F1C", Length = "0x4")]
	[Token(Token = "0x60009AA")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1642EDC", Offset = "0x1642EDC", Length = "0x40")]
	[Token(Token = "0x60009A9")]
	public virtual void WriteTo(XmlWriter w) { }

}

