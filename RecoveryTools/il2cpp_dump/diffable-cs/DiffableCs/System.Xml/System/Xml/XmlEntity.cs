namespace System.Xml;

[Token(Token = "0x2000099")]
public class XmlEntity : XmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000464")]
	private string publicId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000465")]
	private string systemId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000466")]
	private string notationName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000467")]
	private string name; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000468")]
	private string unparsedReplacementStr; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000469")]
	private string baseURI; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400046A")]
	private XmlLinkedNode lastChild; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400046B")]
	private bool childrenFoliating; //Field offset: 0x50

	[Token(Token = "0x1700022E")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1635F14", Offset = "0x1635F14", Length = "0x8")]
		[Token(Token = "0x6000874")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000228")]
	public virtual string InnerText
	{
		[Address(RVA = "0x1635D44", Offset = "0x1635D44", Length = "0x8")]
		[Token(Token = "0x6000869")]
		 get { } //Length: 8
		[Address(RVA = "0x1635D4C", Offset = "0x1635D4C", Length = "0x58")]
		[Token(Token = "0x600086A")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700022D")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x1635EB4", Offset = "0x1635EB4", Length = "0x58")]
		[Token(Token = "0x6000871")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000229")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x1635DA4", Offset = "0x1635DA4", Length = "0x8")]
		[Token(Token = "0x600086B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000225")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1635D2C", Offset = "0x1635D2C", Length = "0x8")]
		[Token(Token = "0x6000866")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022A")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x1635DAC", Offset = "0x1635DAC", Length = "0x8C")]
		[Token(Token = "0x600086C")]
		internal get { } //Length: 140
		[Address(RVA = "0x1635E84", Offset = "0x1635E84", Length = "0x8")]
		[Token(Token = "0x600086D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000227")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1635D3C", Offset = "0x1635D3C", Length = "0x8")]
		[Token(Token = "0x6000868")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000226")]
	public virtual string Name
	{
		[Address(RVA = "0x1635D34", Offset = "0x1635D34", Length = "0x8")]
		[Token(Token = "0x6000867")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022B")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1635EA4", Offset = "0x1635EA4", Length = "0x8")]
		[Token(Token = "0x600086F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022C")]
	public string SystemId
	{
		[Address(RVA = "0x1635EAC", Offset = "0x1635EAC", Length = "0x8")]
		[Token(Token = "0x6000870")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1635C50", Offset = "0x1635C50", Length = "0x84")]
	[Token(Token = "0x6000864")]
	internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc) { }

	[Address(RVA = "0x1635CD4", Offset = "0x1635CD4", Length = "0x58")]
	[Token(Token = "0x6000865")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1635F14", Offset = "0x1635F14", Length = "0x8")]
	[Token(Token = "0x6000874")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1635D44", Offset = "0x1635D44", Length = "0x8")]
	[Token(Token = "0x6000869")]
	public virtual string get_InnerText() { }

	[Address(RVA = "0x1635DA4", Offset = "0x1635DA4", Length = "0x8")]
	[Token(Token = "0x600086B")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x1635D2C", Offset = "0x1635D2C", Length = "0x8")]
	[Token(Token = "0x6000866")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x1635DAC", Offset = "0x1635DAC", Length = "0x8C")]
	[Token(Token = "0x600086C")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x1635D3C", Offset = "0x1635D3C", Length = "0x8")]
	[Token(Token = "0x6000868")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1635D34", Offset = "0x1635D34", Length = "0x8")]
	[Token(Token = "0x6000867")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1635EA4", Offset = "0x1635EA4", Length = "0x8")]
	[Token(Token = "0x600086F")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1635EAC", Offset = "0x1635EAC", Length = "0x8")]
	[Token(Token = "0x6000870")]
	public string get_SystemId() { }

	[Address(RVA = "0x1635E8C", Offset = "0x1635E8C", Length = "0x18")]
	[Token(Token = "0x600086E")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x1635D4C", Offset = "0x1635D4C", Length = "0x58")]
	[Token(Token = "0x600086A")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x1635EB4", Offset = "0x1635EB4", Length = "0x58")]
	[Token(Token = "0x6000871")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x1635E84", Offset = "0x1635E84", Length = "0x8")]
	[Token(Token = "0x600086D")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x1635F1C", Offset = "0x1635F1C", Length = "0x8")]
	[Token(Token = "0x6000875")]
	internal void SetBaseURI(string inBaseURI) { }

	[Address(RVA = "0x1635F10", Offset = "0x1635F10", Length = "0x4")]
	[Token(Token = "0x6000873")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1635F0C", Offset = "0x1635F0C", Length = "0x4")]
	[Token(Token = "0x6000872")]
	public virtual void WriteTo(XmlWriter w) { }

}

