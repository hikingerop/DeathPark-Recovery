namespace System.Xml.Schema;

[Token(Token = "0x2000206")]
public class XmlSchemaComplexContent : XmlSchemaContentModel
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B18")]
	private XmlSchemaContent content; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B19")]
	private bool isMixed; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000B1A")]
	private bool hasMixedAttribute; //Field offset: 0x59

	[Token(Token = "0x1700059E")]
	[XmlElement("extension", typeof(XmlSchemaComplexContentExtension))]
	[XmlElement("restriction", typeof(XmlSchemaComplexContentRestriction))]
	public virtual XmlSchemaContent Content
	{
		[Address(RVA = "0x15B7314", Offset = "0x15B7314", Length = "0x8")]
		[Token(Token = "0x60014BF")]
		 get { } //Length: 8
		[Address(RVA = "0x15B731C", Offset = "0x15B731C", Length = "0x8")]
		[Token(Token = "0x60014C0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700059F")]
	[XmlIgnore]
	internal bool HasMixedAttribute
	{
		[Address(RVA = "0x15B7324", Offset = "0x15B7324", Length = "0x8")]
		[Token(Token = "0x60014C1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700059D")]
	[XmlAttribute("mixed")]
	public bool IsMixed
	{
		[Address(RVA = "0x15B72FC", Offset = "0x15B72FC", Length = "0x8")]
		[Token(Token = "0x60014BD")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7304", Offset = "0x15B7304", Length = "0x10")]
		[Token(Token = "0x60014BE")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x15B732C", Offset = "0x15B732C", Length = "0x8")]
	[Token(Token = "0x60014C2")]
	public XmlSchemaComplexContent() { }

	[Address(RVA = "0x15B7314", Offset = "0x15B7314", Length = "0x8")]
	[Token(Token = "0x60014BF")]
	public virtual XmlSchemaContent get_Content() { }

	[Address(RVA = "0x15B7324", Offset = "0x15B7324", Length = "0x8")]
	[Token(Token = "0x60014C1")]
	internal bool get_HasMixedAttribute() { }

	[Address(RVA = "0x15B72FC", Offset = "0x15B72FC", Length = "0x8")]
	[Token(Token = "0x60014BD")]
	public bool get_IsMixed() { }

	[Address(RVA = "0x15B731C", Offset = "0x15B731C", Length = "0x8")]
	[Token(Token = "0x60014C0")]
	public virtual void set_Content(XmlSchemaContent value) { }

	[Address(RVA = "0x15B7304", Offset = "0x15B7304", Length = "0x10")]
	[Token(Token = "0x60014BE")]
	public void set_IsMixed(bool value) { }

}

