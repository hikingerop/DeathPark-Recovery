namespace System.Xml;

[Token(Token = "0x200009F")]
internal class XmlName : IXmlSchemaInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000477")]
	private string prefix; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000478")]
	private string localName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000479")]
	private string ns; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400047A")]
	private string name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400047B")]
	private int hashCode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400047C")]
	internal XmlDocument ownerDoc; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400047D")]
	internal XmlName next; //Field offset: 0x40

	[Token(Token = "0x1700023E")]
	public int HashCode
	{
		[Address(RVA = "0x163A84C", Offset = "0x163A84C", Length = "0x8")]
		[Token(Token = "0x60008B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000242")]
	public override bool IsDefault
	{
		[Address(RVA = "0x163AA1C", Offset = "0x163AA1C", Length = "0x8")]
		[Token(Token = "0x60008B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000243")]
	public override bool IsNil
	{
		[Address(RVA = "0x163AA24", Offset = "0x163AA24", Length = "0x8")]
		[Token(Token = "0x60008B5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023B")]
	public string LocalName
	{
		[Address(RVA = "0x163A834", Offset = "0x163A834", Length = "0x8")]
		[Token(Token = "0x60008AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000244")]
	public override XmlSchemaSimpleType MemberType
	{
		[Address(RVA = "0x163AA2C", Offset = "0x163AA2C", Length = "0x8")]
		[Token(Token = "0x60008B6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000240")]
	public string Name
	{
		[Address(RVA = "0x163A85C", Offset = "0x163A85C", Length = "0x1B8")]
		[Token(Token = "0x60008B2")]
		 get { } //Length: 440
	}

	[Token(Token = "0x1700023C")]
	public string NamespaceURI
	{
		[Address(RVA = "0x163A83C", Offset = "0x163A83C", Length = "0x8")]
		[Token(Token = "0x60008AE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023F")]
	public XmlDocument OwnerDocument
	{
		[Address(RVA = "0x163A854", Offset = "0x163A854", Length = "0x8")]
		[Token(Token = "0x60008B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023D")]
	public string Prefix
	{
		[Address(RVA = "0x163A844", Offset = "0x163A844", Length = "0x8")]
		[Token(Token = "0x60008AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000247")]
	public override XmlSchemaAttribute SchemaAttribute
	{
		[Address(RVA = "0x163AA44", Offset = "0x163AA44", Length = "0x8")]
		[Token(Token = "0x60008B9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000246")]
	public override XmlSchemaElement SchemaElement
	{
		[Address(RVA = "0x163AA3C", Offset = "0x163AA3C", Length = "0x8")]
		[Token(Token = "0x60008B8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000245")]
	public override XmlSchemaType SchemaType
	{
		[Address(RVA = "0x163AA34", Offset = "0x163AA34", Length = "0x8")]
		[Token(Token = "0x60008B7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000241")]
	public override XmlSchemaValidity Validity
	{
		[Address(RVA = "0x163AA14", Offset = "0x163AA14", Length = "0x8")]
		[Token(Token = "0x60008B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x163A410", Offset = "0x163A410", Length = "0x58")]
	[Token(Token = "0x60008AC")]
	internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next) { }

	[Address(RVA = "0x163A328", Offset = "0x163A328", Length = "0xE8")]
	[Token(Token = "0x60008AB")]
	public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x163AA4C", Offset = "0x163AA4C", Length = "0xC")]
	[Token(Token = "0x60008BA")]
	public override bool Equals(IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x163A84C", Offset = "0x163A84C", Length = "0x8")]
	[Token(Token = "0x60008B0")]
	public int get_HashCode() { }

	[Address(RVA = "0x163AA1C", Offset = "0x163AA1C", Length = "0x8")]
	[Token(Token = "0x60008B4")]
	public override bool get_IsDefault() { }

	[Address(RVA = "0x163AA24", Offset = "0x163AA24", Length = "0x8")]
	[Token(Token = "0x60008B5")]
	public override bool get_IsNil() { }

	[Address(RVA = "0x163A834", Offset = "0x163A834", Length = "0x8")]
	[Token(Token = "0x60008AD")]
	public string get_LocalName() { }

	[Address(RVA = "0x163AA2C", Offset = "0x163AA2C", Length = "0x8")]
	[Token(Token = "0x60008B6")]
	public override XmlSchemaSimpleType get_MemberType() { }

	[Address(RVA = "0x163A85C", Offset = "0x163A85C", Length = "0x1B8")]
	[Token(Token = "0x60008B2")]
	public string get_Name() { }

	[Address(RVA = "0x163A83C", Offset = "0x163A83C", Length = "0x8")]
	[Token(Token = "0x60008AE")]
	public string get_NamespaceURI() { }

	[Address(RVA = "0x163A854", Offset = "0x163A854", Length = "0x8")]
	[Token(Token = "0x60008B1")]
	public XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x163A844", Offset = "0x163A844", Length = "0x8")]
	[Token(Token = "0x60008AF")]
	public string get_Prefix() { }

	[Address(RVA = "0x163AA44", Offset = "0x163AA44", Length = "0x8")]
	[Token(Token = "0x60008B9")]
	public override XmlSchemaAttribute get_SchemaAttribute() { }

	[Address(RVA = "0x163AA3C", Offset = "0x163AA3C", Length = "0x8")]
	[Token(Token = "0x60008B8")]
	public override XmlSchemaElement get_SchemaElement() { }

	[Address(RVA = "0x163AA34", Offset = "0x163AA34", Length = "0x8")]
	[Token(Token = "0x60008B7")]
	public override XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x163AA14", Offset = "0x163AA14", Length = "0x8")]
	[Token(Token = "0x60008B3")]
	public override XmlSchemaValidity get_Validity() { }

	[Address(RVA = "0x163AA58", Offset = "0x163AA58", Length = "0x70")]
	[Token(Token = "0x60008BB")]
	public static int GetHashCode(string name) { }

}

