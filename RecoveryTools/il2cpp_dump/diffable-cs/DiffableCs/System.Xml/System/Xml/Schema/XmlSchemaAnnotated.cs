namespace System.Xml.Schema;

[Token(Token = "0x20001F9")]
public class XmlSchemaAnnotated : XmlSchemaObject
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AE8")]
	private string id; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AE9")]
	private XmlSchemaAnnotation annotation; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AEA")]
	private XmlAttribute[] moreAttributes; //Field offset: 0x48

	[Token(Token = "0x17000562")]
	[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
	public XmlSchemaAnnotation Annotation
	{
		[Address(RVA = "0x15B5204", Offset = "0x15B5204", Length = "0x8")]
		[Token(Token = "0x600143C")]
		 get { } //Length: 8
		[Address(RVA = "0x15B520C", Offset = "0x15B520C", Length = "0x8")]
		[Token(Token = "0x600143D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000561")]
	[XmlAttribute("id", DataType = "ID")]
	public string Id
	{
		[Address(RVA = "0x15B51F4", Offset = "0x15B51F4", Length = "0x8")]
		[Token(Token = "0x600143A")]
		 get { } //Length: 8
		[Address(RVA = "0x15B51FC", Offset = "0x15B51FC", Length = "0x8")]
		[Token(Token = "0x600143B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000564")]
	[XmlIgnore]
	internal virtual string IdAttribute
	{
		[Address(RVA = "0x15B5224", Offset = "0x15B5224", Length = "0x8")]
		[Token(Token = "0x6001440")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B522C", Offset = "0x15B522C", Length = "0x8")]
		[Token(Token = "0x6001441")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000563")]
	[XmlAnyAttribute]
	public XmlAttribute[] UnhandledAttributes
	{
		[Address(RVA = "0x15B5214", Offset = "0x15B5214", Length = "0x8")]
		[Token(Token = "0x600143E")]
		 get { } //Length: 8
		[Address(RVA = "0x15B521C", Offset = "0x15B521C", Length = "0x8")]
		[Token(Token = "0x600143F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B5244", Offset = "0x15B5244", Length = "0x8")]
	[Token(Token = "0x6001444")]
	public XmlSchemaAnnotated() { }

	[Address(RVA = "0x15B523C", Offset = "0x15B523C", Length = "0x8")]
	[Token(Token = "0x6001443")]
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x15B5204", Offset = "0x15B5204", Length = "0x8")]
	[Token(Token = "0x600143C")]
	public XmlSchemaAnnotation get_Annotation() { }

	[Address(RVA = "0x15B51F4", Offset = "0x15B51F4", Length = "0x8")]
	[Token(Token = "0x600143A")]
	public string get_Id() { }

	[Address(RVA = "0x15B5224", Offset = "0x15B5224", Length = "0x8")]
	[Token(Token = "0x6001440")]
	internal virtual string get_IdAttribute() { }

	[Address(RVA = "0x15B5214", Offset = "0x15B5214", Length = "0x8")]
	[Token(Token = "0x600143E")]
	public XmlAttribute[] get_UnhandledAttributes() { }

	[Address(RVA = "0x15B520C", Offset = "0x15B520C", Length = "0x8")]
	[Token(Token = "0x600143D")]
	public void set_Annotation(XmlSchemaAnnotation value) { }

	[Address(RVA = "0x15B51FC", Offset = "0x15B51FC", Length = "0x8")]
	[Token(Token = "0x600143B")]
	public void set_Id(string value) { }

	[Address(RVA = "0x15B522C", Offset = "0x15B522C", Length = "0x8")]
	[Token(Token = "0x6001441")]
	internal virtual void set_IdAttribute(string value) { }

	[Address(RVA = "0x15B521C", Offset = "0x15B521C", Length = "0x8")]
	[Token(Token = "0x600143F")]
	public void set_UnhandledAttributes(XmlAttribute[] value) { }

	[Address(RVA = "0x15B5234", Offset = "0x15B5234", Length = "0x8")]
	[Token(Token = "0x6001442")]
	internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

