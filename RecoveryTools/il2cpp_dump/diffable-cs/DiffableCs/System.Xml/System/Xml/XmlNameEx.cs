namespace System.Xml;

[Token(Token = "0x20000A0")]
internal sealed class XmlNameEx : XmlName
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400047E")]
	private byte flags; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400047F")]
	private XmlSchemaSimpleType memberType; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000480")]
	private XmlSchemaType schemaType; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000481")]
	private object decl; //Field offset: 0x60

	[Token(Token = "0x17000249")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x163AB48", Offset = "0x163AB48", Length = "0xC")]
		[Token(Token = "0x60008BE")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700024A")]
	public virtual bool IsNil
	{
		[Address(RVA = "0x163AB54", Offset = "0x163AB54", Length = "0xC")]
		[Token(Token = "0x60008BF")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700024B")]
	public virtual XmlSchemaSimpleType MemberType
	{
		[Address(RVA = "0x163AB60", Offset = "0x163AB60", Length = "0x8")]
		[Token(Token = "0x60008C0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700024E")]
	public virtual XmlSchemaAttribute SchemaAttribute
	{
		[Address(RVA = "0x163ABEC", Offset = "0x163ABEC", Length = "0x7C")]
		[Token(Token = "0x60008C3")]
		 get { } //Length: 124
	}

	[Token(Token = "0x1700024D")]
	public virtual XmlSchemaElement SchemaElement
	{
		[Address(RVA = "0x163AB70", Offset = "0x163AB70", Length = "0x7C")]
		[Token(Token = "0x60008C2")]
		 get { } //Length: 124
	}

	[Token(Token = "0x1700024C")]
	public virtual XmlSchemaType SchemaType
	{
		[Address(RVA = "0x163AB68", Offset = "0x163AB68", Length = "0x8")]
		[Token(Token = "0x60008C1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000248")]
	public virtual XmlSchemaValidity Validity
	{
		[Address(RVA = "0x163AB1C", Offset = "0x163AB1C", Length = "0x2C")]
		[Token(Token = "0x60008BD")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x163A468", Offset = "0x163A468", Length = "0x3CC")]
	[Token(Token = "0x60008BC")]
	internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x163AC68", Offset = "0x163AC68", Length = "0x344")]
	[Token(Token = "0x60008C7")]
	public virtual bool Equals(IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x163AB48", Offset = "0x163AB48", Length = "0xC")]
	[Token(Token = "0x60008BE")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x163AB54", Offset = "0x163AB54", Length = "0xC")]
	[Token(Token = "0x60008BF")]
	public virtual bool get_IsNil() { }

	[Address(RVA = "0x163AB60", Offset = "0x163AB60", Length = "0x8")]
	[Token(Token = "0x60008C0")]
	public virtual XmlSchemaSimpleType get_MemberType() { }

	[Address(RVA = "0x163ABEC", Offset = "0x163ABEC", Length = "0x7C")]
	[Token(Token = "0x60008C3")]
	public virtual XmlSchemaAttribute get_SchemaAttribute() { }

	[Address(RVA = "0x163AB70", Offset = "0x163AB70", Length = "0x7C")]
	[Token(Token = "0x60008C2")]
	public virtual XmlSchemaElement get_SchemaElement() { }

	[Address(RVA = "0x163AB68", Offset = "0x163AB68", Length = "0x8")]
	[Token(Token = "0x60008C1")]
	public virtual XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x163AB1C", Offset = "0x163AB1C", Length = "0x2C")]
	[Token(Token = "0x60008BD")]
	public virtual XmlSchemaValidity get_Validity() { }

	[Address(RVA = "0x163AADC", Offset = "0x163AADC", Length = "0x20")]
	[Token(Token = "0x60008C5")]
	public void SetIsDefault(bool value) { }

	[Address(RVA = "0x163AAFC", Offset = "0x163AAFC", Length = "0x20")]
	[Token(Token = "0x60008C6")]
	public void SetIsNil(bool value) { }

	[Address(RVA = "0x163AAC8", Offset = "0x163AAC8", Length = "0x14")]
	[Token(Token = "0x60008C4")]
	public void SetValidity(XmlSchemaValidity value) { }

}

