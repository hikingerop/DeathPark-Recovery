namespace System.Xml;

[Token(Token = "0x20000AB")]
public class XmlNotation : XmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004AA")]
	private string publicId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004AB")]
	private string systemId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AC")]
	private string name; //Field offset: 0x28

	[Token(Token = "0x17000299")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x1642A84", Offset = "0x1642A84", Length = "0x58")]
		[Token(Token = "0x6000992")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000298")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1642A7C", Offset = "0x1642A7C", Length = "0x8")]
		[Token(Token = "0x6000991")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000296")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1642A14", Offset = "0x1642A14", Length = "0x8")]
		[Token(Token = "0x600098E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000295")]
	public virtual string Name
	{
		[Address(RVA = "0x1642A0C", Offset = "0x1642A0C", Length = "0x8")]
		[Token(Token = "0x600098D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000297")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1642A1C", Offset = "0x1642A1C", Length = "0x8")]
		[Token(Token = "0x600098F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16429A4", Offset = "0x16429A4", Length = "0x68")]
	[Token(Token = "0x600098C")]
	internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc) { }

	[Address(RVA = "0x1642A24", Offset = "0x1642A24", Length = "0x58")]
	[Token(Token = "0x6000990")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1642A7C", Offset = "0x1642A7C", Length = "0x8")]
	[Token(Token = "0x6000991")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x1642A14", Offset = "0x1642A14", Length = "0x8")]
	[Token(Token = "0x600098E")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1642A0C", Offset = "0x1642A0C", Length = "0x8")]
	[Token(Token = "0x600098D")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1642A1C", Offset = "0x1642A1C", Length = "0x8")]
	[Token(Token = "0x600098F")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1642A84", Offset = "0x1642A84", Length = "0x58")]
	[Token(Token = "0x6000992")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x1642AE0", Offset = "0x1642AE0", Length = "0x4")]
	[Token(Token = "0x6000994")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1642ADC", Offset = "0x1642ADC", Length = "0x4")]
	[Token(Token = "0x6000993")]
	public virtual void WriteTo(XmlWriter w) { }

}

