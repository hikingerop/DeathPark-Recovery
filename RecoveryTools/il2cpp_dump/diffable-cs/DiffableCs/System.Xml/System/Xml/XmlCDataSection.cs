namespace System.Xml;

[Token(Token = "0x200008F")]
public class XmlCDataSection : XmlCharacterData
{

	[Token(Token = "0x170001D3")]
	internal virtual bool IsText
	{
		[Address(RVA = "0x162EE18", Offset = "0x162EE18", Length = "0x8")]
		[Token(Token = "0x6000790")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001D0")]
	public virtual string LocalName
	{
		[Address(RVA = "0x162ECC4", Offset = "0x162ECC4", Length = "0x28")]
		[Token(Token = "0x600078A")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001CF")]
	public virtual string Name
	{
		[Address(RVA = "0x162EC9C", Offset = "0x162EC9C", Length = "0x28")]
		[Token(Token = "0x6000789")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D1")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x162ECEC", Offset = "0x162ECEC", Length = "0x8")]
		[Token(Token = "0x600078B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001D2")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x162ECF4", Offset = "0x162ECF4", Length = "0x84")]
		[Token(Token = "0x600078C")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x162EC44", Offset = "0x162EC44", Length = "0x2C")]
	[Token(Token = "0x6000788")]
	protected private XmlCDataSection(string data, XmlDocument doc) { }

	[Address(RVA = "0x162ED78", Offset = "0x162ED78", Length = "0x5C")]
	[Token(Token = "0x600078D")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x162EE18", Offset = "0x162EE18", Length = "0x8")]
	[Token(Token = "0x6000790")]
	internal virtual bool get_IsText() { }

	[Address(RVA = "0x162ECC4", Offset = "0x162ECC4", Length = "0x28")]
	[Token(Token = "0x600078A")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x162EC9C", Offset = "0x162EC9C", Length = "0x28")]
	[Token(Token = "0x6000789")]
	public virtual string get_Name() { }

	[Address(RVA = "0x162ECEC", Offset = "0x162ECEC", Length = "0x8")]
	[Token(Token = "0x600078B")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x162ECF4", Offset = "0x162ECF4", Length = "0x84")]
	[Token(Token = "0x600078C")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x162EE14", Offset = "0x162EE14", Length = "0x4")]
	[Token(Token = "0x600078F")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x162EDD4", Offset = "0x162EDD4", Length = "0x40")]
	[Token(Token = "0x600078E")]
	public virtual void WriteTo(XmlWriter w) { }

}

