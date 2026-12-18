namespace System.Xml;

[Token(Token = "0x20000AC")]
public class XmlProcessingInstruction : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004AD")]
	private string target; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AE")]
	private string data; //Field offset: 0x28

	[Token(Token = "0x1700029D")]
	public string Data
	{
		[Address(RVA = "0x1642B50", Offset = "0x1642B50", Length = "0xA0")]
		[Token(Token = "0x600099A")]
		 set { } //Length: 160
	}

	[Token(Token = "0x1700029E")]
	public virtual string InnerText
	{
		[Address(RVA = "0x1642BF0", Offset = "0x1642BF0", Length = "0x8")]
		[Token(Token = "0x600099B")]
		 get { } //Length: 8
		[Address(RVA = "0x1642BF8", Offset = "0x1642BF8", Length = "0x4")]
		[Token(Token = "0x600099C")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700029B")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1642B38", Offset = "0x1642B38", Length = "0xC")]
		[Token(Token = "0x6000997")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700029A")]
	public virtual string Name
	{
		[Address(RVA = "0x1642B14", Offset = "0x1642B14", Length = "0x24")]
		[Token(Token = "0x6000996")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700029F")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1642BFC", Offset = "0x1642BFC", Length = "0x8")]
		[Token(Token = "0x600099D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700029C")]
	public virtual string Value
	{
		[Address(RVA = "0x1642B44", Offset = "0x1642B44", Length = "0x8")]
		[Token(Token = "0x6000998")]
		 get { } //Length: 8
		[Address(RVA = "0x1642B4C", Offset = "0x1642B4C", Length = "0x4")]
		[Token(Token = "0x6000999")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x1642AE4", Offset = "0x1642AE4", Length = "0x30")]
	[Token(Token = "0x6000995")]
	protected private XmlProcessingInstruction(string target, string data, XmlDocument doc) { }

	[Address(RVA = "0x1642C04", Offset = "0x1642C04", Length = "0x38")]
	[Token(Token = "0x600099E")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1642BF0", Offset = "0x1642BF0", Length = "0x8")]
	[Token(Token = "0x600099B")]
	public virtual string get_InnerText() { }

	[Address(RVA = "0x1642B38", Offset = "0x1642B38", Length = "0xC")]
	[Token(Token = "0x6000997")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1642B14", Offset = "0x1642B14", Length = "0x24")]
	[Token(Token = "0x6000996")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1642BFC", Offset = "0x1642BFC", Length = "0x8")]
	[Token(Token = "0x600099D")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1642B44", Offset = "0x1642B44", Length = "0x8")]
	[Token(Token = "0x6000998")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1642B50", Offset = "0x1642B50", Length = "0xA0")]
	[Token(Token = "0x600099A")]
	public void set_Data(string value) { }

	[Address(RVA = "0x1642BF8", Offset = "0x1642BF8", Length = "0x4")]
	[Token(Token = "0x600099C")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x1642B4C", Offset = "0x1642B4C", Length = "0x4")]
	[Token(Token = "0x6000999")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x1642C64", Offset = "0x1642C64", Length = "0x4")]
	[Token(Token = "0x60009A0")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1642C3C", Offset = "0x1642C3C", Length = "0x28")]
	[Token(Token = "0x600099F")]
	public virtual void WriteTo(XmlWriter w) { }

}

