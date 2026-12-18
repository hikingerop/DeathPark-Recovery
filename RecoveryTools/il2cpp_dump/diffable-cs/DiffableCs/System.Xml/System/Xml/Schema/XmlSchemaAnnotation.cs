namespace System.Xml.Schema;

[Token(Token = "0x20001FA")]
public class XmlSchemaAnnotation : XmlSchemaObject
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AEB")]
	private string id; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AEC")]
	private XmlSchemaObjectCollection items; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AED")]
	private XmlAttribute[] moreAttributes; //Field offset: 0x48

	[Token(Token = "0x17000565")]
	[XmlAttribute("id", DataType = "ID")]
	public string Id
	{
		[Address(RVA = "0x15B524C", Offset = "0x15B524C", Length = "0x8")]
		[Token(Token = "0x6001445")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5254", Offset = "0x15B5254", Length = "0x8")]
		[Token(Token = "0x6001446")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000567")]
	[XmlIgnore]
	internal virtual string IdAttribute
	{
		[Address(RVA = "0x15B5264", Offset = "0x15B5264", Length = "0x8")]
		[Token(Token = "0x6001448")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B526C", Offset = "0x15B526C", Length = "0x8")]
		[Token(Token = "0x6001449")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000566")]
	[XmlElement("appinfo", typeof(XmlSchemaAppInfo))]
	[XmlElement("documentation", typeof(XmlSchemaDocumentation))]
	public XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15B525C", Offset = "0x15B525C", Length = "0x8")]
		[Token(Token = "0x6001447")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B527C", Offset = "0x15B527C", Length = "0x60")]
	[Token(Token = "0x600144B")]
	public XmlSchemaAnnotation() { }

	[Address(RVA = "0x15B524C", Offset = "0x15B524C", Length = "0x8")]
	[Token(Token = "0x6001445")]
	public string get_Id() { }

	[Address(RVA = "0x15B5264", Offset = "0x15B5264", Length = "0x8")]
	[Token(Token = "0x6001448")]
	internal virtual string get_IdAttribute() { }

	[Address(RVA = "0x15B525C", Offset = "0x15B525C", Length = "0x8")]
	[Token(Token = "0x6001447")]
	public XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15B5254", Offset = "0x15B5254", Length = "0x8")]
	[Token(Token = "0x6001446")]
	public void set_Id(string value) { }

	[Address(RVA = "0x15B526C", Offset = "0x15B526C", Length = "0x8")]
	[Token(Token = "0x6001449")]
	internal virtual void set_IdAttribute(string value) { }

	[Address(RVA = "0x15B5274", Offset = "0x15B5274", Length = "0x8")]
	[Token(Token = "0x600144A")]
	internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

