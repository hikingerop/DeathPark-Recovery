namespace System.Xml;

[Token(Token = "0x20000AF")]
internal class XmlUnspecifiedAttribute : XmlAttribute
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AF")]
	private bool fSpecified; //Field offset: 0x28

	[Token(Token = "0x170002AD")]
	public virtual string InnerText
	{
		[Address(RVA = "0x16432D8", Offset = "0x16432D8", Length = "0x20")]
		[Token(Token = "0x60009BB")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002AC")]
	public virtual bool Specified
	{
		[Address(RVA = "0x16431A0", Offset = "0x16431A0", Length = "0x8")]
		[Token(Token = "0x60009B9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1643198", Offset = "0x1643198", Length = "0x8")]
	[Token(Token = "0x60009B8")]
	protected private XmlUnspecifiedAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	[Address(RVA = "0x1643358", Offset = "0x1643358", Length = "0x20")]
	[Token(Token = "0x60009BF")]
	public virtual XmlNode AppendChild(XmlNode newChild) { }

	[Address(RVA = "0x16431A8", Offset = "0x16431A8", Length = "0x130")]
	[Token(Token = "0x60009BA")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x16431A0", Offset = "0x16431A0", Length = "0x8")]
	[Token(Token = "0x60009B9")]
	public virtual bool get_Specified() { }

	[Address(RVA = "0x1643318", Offset = "0x1643318", Length = "0x20")]
	[Token(Token = "0x60009BD")]
	public virtual XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x16432F8", Offset = "0x16432F8", Length = "0x20")]
	[Token(Token = "0x60009BC")]
	public virtual XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x1643338", Offset = "0x1643338", Length = "0x20")]
	[Token(Token = "0x60009BE")]
	public virtual XmlNode RemoveChild(XmlNode oldChild) { }

	[Address(RVA = "0x16432D8", Offset = "0x16432D8", Length = "0x20")]
	[Token(Token = "0x60009BB")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x164338C", Offset = "0x164338C", Length = "0x8")]
	[Token(Token = "0x60009C1")]
	internal void SetSpecified(bool f) { }

	[Address(RVA = "0x1643378", Offset = "0x1643378", Length = "0x14")]
	[Token(Token = "0x60009C0")]
	public virtual void WriteTo(XmlWriter w) { }

}

