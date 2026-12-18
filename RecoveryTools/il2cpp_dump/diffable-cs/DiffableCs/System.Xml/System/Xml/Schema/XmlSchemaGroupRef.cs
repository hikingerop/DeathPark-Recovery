namespace System.Xml.Schema;

[Token(Token = "0x2000226")]
public class XmlSchemaGroupRef : XmlSchemaParticle
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B85")]
	private XmlQualifiedName refName; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B86")]
	private XmlSchemaGroupBase particle; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000B87")]
	private XmlSchemaGroup refined; //Field offset: 0x88

	[Token(Token = "0x170005F9")]
	[XmlIgnore]
	public XmlSchemaGroupBase Particle
	{
		[Address(RVA = "0x15BAAE0", Offset = "0x15BAAE0", Length = "0x8")]
		[Token(Token = "0x60015A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005FA")]
	[XmlIgnore]
	internal XmlSchemaGroup Redefined
	{
		[Address(RVA = "0x15BAAF0", Offset = "0x15BAAF0", Length = "0x8")]
		[Token(Token = "0x60015A6")]
		internal get { } //Length: 8
		[Address(RVA = "0x15BAAF8", Offset = "0x15BAAF8", Length = "0x8")]
		[Token(Token = "0x60015A7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005F8")]
	[XmlAttribute("ref")]
	public XmlQualifiedName RefName
	{
		[Address(RVA = "0x15BAAD8", Offset = "0x15BAAD8", Length = "0x8")]
		[Token(Token = "0x60015A2")]
		 get { } //Length: 8
		[Address(RVA = "0x15B8970", Offset = "0x15B8970", Length = "0x98")]
		[Token(Token = "0x60015A3")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15BAB00", Offset = "0x15BAB00", Length = "0x8C")]
	[Token(Token = "0x60015A8")]
	public XmlSchemaGroupRef() { }

	[Address(RVA = "0x15BAAE0", Offset = "0x15BAAE0", Length = "0x8")]
	[Token(Token = "0x60015A4")]
	public XmlSchemaGroupBase get_Particle() { }

	[Address(RVA = "0x15BAAF0", Offset = "0x15BAAF0", Length = "0x8")]
	[Token(Token = "0x60015A6")]
	internal XmlSchemaGroup get_Redefined() { }

	[Address(RVA = "0x15BAAD8", Offset = "0x15BAAD8", Length = "0x8")]
	[Token(Token = "0x60015A2")]
	public XmlQualifiedName get_RefName() { }

	[Address(RVA = "0x15BAAF8", Offset = "0x15BAAF8", Length = "0x8")]
	[Token(Token = "0x60015A7")]
	internal void set_Redefined(XmlSchemaGroup value) { }

	[Address(RVA = "0x15B8970", Offset = "0x15B8970", Length = "0x98")]
	[Token(Token = "0x60015A3")]
	public void set_RefName(XmlQualifiedName value) { }

	[Address(RVA = "0x15BAAE8", Offset = "0x15BAAE8", Length = "0x8")]
	[Token(Token = "0x60015A5")]
	internal void SetParticle(XmlSchemaGroupBase value) { }

}

