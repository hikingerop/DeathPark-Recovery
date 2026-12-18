namespace System.Xml.Schema;

[Token(Token = "0x200022E")]
public class XmlSchemaInfo : IXmlSchemaInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B92")]
	private bool isDefault; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000B93")]
	private bool isNil; //Field offset: 0x11
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B94")]
	private XmlSchemaElement schemaElement; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B95")]
	private XmlSchemaAttribute schemaAttribute; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B96")]
	private XmlSchemaType schemaType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B97")]
	private XmlSchemaSimpleType memberType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B98")]
	private XmlSchemaValidity validity; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000B99")]
	private XmlSchemaContentType contentType; //Field offset: 0x3C

	[Token(Token = "0x1700060B")]
	public XmlSchemaContentType ContentType
	{
		[Address(RVA = "0x15BAF24", Offset = "0x15BAF24", Length = "0x8")]
		[Token(Token = "0x60015D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700060D")]
	internal bool HasDefaultValue
	{
		[Address(RVA = "0x15BAF48", Offset = "0x15BAF48", Length = "0x30")]
		[Token(Token = "0x60015D5")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x17000605")]
	public override bool IsDefault
	{
		[Address(RVA = "0x15BAEA0", Offset = "0x15BAEA0", Length = "0x8")]
		[Token(Token = "0x60015C7")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAEA8", Offset = "0x15BAEA8", Length = "0x8")]
		[Token(Token = "0x60015C8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000606")]
	public override bool IsNil
	{
		[Address(RVA = "0x15BAEB0", Offset = "0x15BAEB0", Length = "0x8")]
		[Token(Token = "0x60015C9")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAEB8", Offset = "0x15BAEB8", Length = "0x8")]
		[Token(Token = "0x60015CA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700060E")]
	internal bool IsUnionType
	{
		[Address(RVA = "0x15BAF78", Offset = "0x15BAF78", Length = "0x38")]
		[Token(Token = "0x60015D6")]
		internal get { } //Length: 56
	}

	[Token(Token = "0x17000607")]
	public override XmlSchemaSimpleType MemberType
	{
		[Address(RVA = "0x15BAEC0", Offset = "0x15BAEC0", Length = "0x8")]
		[Token(Token = "0x60015CB")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAEC8", Offset = "0x15BAEC8", Length = "0x8")]
		[Token(Token = "0x60015CC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700060A")]
	public override XmlSchemaAttribute SchemaAttribute
	{
		[Address(RVA = "0x15BAF0C", Offset = "0x15BAF0C", Length = "0x8")]
		[Token(Token = "0x60015D1")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAF14", Offset = "0x15BAF14", Length = "0x10")]
		[Token(Token = "0x60015D2")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000609")]
	public override XmlSchemaElement SchemaElement
	{
		[Address(RVA = "0x15BAEF4", Offset = "0x15BAEF4", Length = "0x8")]
		[Token(Token = "0x60015CF")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAEFC", Offset = "0x15BAEFC", Length = "0x10")]
		[Token(Token = "0x60015D0")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000608")]
	public override XmlSchemaType SchemaType
	{
		[Address(RVA = "0x15BAED0", Offset = "0x15BAED0", Length = "0x8")]
		[Token(Token = "0x60015CD")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAED8", Offset = "0x15BAED8", Length = "0x1C")]
		[Token(Token = "0x60015CE")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000604")]
	public override XmlSchemaValidity Validity
	{
		[Address(RVA = "0x15BAE90", Offset = "0x15BAE90", Length = "0x8")]
		[Token(Token = "0x60015C5")]
		 get { } //Length: 8
		[Address(RVA = "0x15BAE98", Offset = "0x15BAE98", Length = "0x8")]
		[Token(Token = "0x60015C6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700060C")]
	internal XmlSchemaType XmlType
	{
		[Address(RVA = "0x15BAF2C", Offset = "0x15BAF2C", Length = "0x1C")]
		[Token(Token = "0x60015D4")]
		internal get { } //Length: 28
	}

	[Address(RVA = "0x15BAE04", Offset = "0x15BAE04", Length = "0x30")]
	[Token(Token = "0x60015C3")]
	public XmlSchemaInfo() { }

	[Address(RVA = "0x15BAE50", Offset = "0x15BAE50", Length = "0x40")]
	[Token(Token = "0x60015C4")]
	internal XmlSchemaInfo(XmlSchemaValidity validity) { }

	[Address(RVA = "0x15BAE34", Offset = "0x15BAE34", Length = "0x1C")]
	[Token(Token = "0x60015D7")]
	internal void Clear() { }

	[Address(RVA = "0x15BAF24", Offset = "0x15BAF24", Length = "0x8")]
	[Token(Token = "0x60015D3")]
	public XmlSchemaContentType get_ContentType() { }

	[Address(RVA = "0x15BAF48", Offset = "0x15BAF48", Length = "0x30")]
	[Token(Token = "0x60015D5")]
	internal bool get_HasDefaultValue() { }

	[Address(RVA = "0x15BAEA0", Offset = "0x15BAEA0", Length = "0x8")]
	[Token(Token = "0x60015C7")]
	public override bool get_IsDefault() { }

	[Address(RVA = "0x15BAEB0", Offset = "0x15BAEB0", Length = "0x8")]
	[Token(Token = "0x60015C9")]
	public override bool get_IsNil() { }

	[Address(RVA = "0x15BAF78", Offset = "0x15BAF78", Length = "0x38")]
	[Token(Token = "0x60015D6")]
	internal bool get_IsUnionType() { }

	[Address(RVA = "0x15BAEC0", Offset = "0x15BAEC0", Length = "0x8")]
	[Token(Token = "0x60015CB")]
	public override XmlSchemaSimpleType get_MemberType() { }

	[Address(RVA = "0x15BAF0C", Offset = "0x15BAF0C", Length = "0x8")]
	[Token(Token = "0x60015D1")]
	public override XmlSchemaAttribute get_SchemaAttribute() { }

	[Address(RVA = "0x15BAEF4", Offset = "0x15BAEF4", Length = "0x8")]
	[Token(Token = "0x60015CF")]
	public override XmlSchemaElement get_SchemaElement() { }

	[Address(RVA = "0x15BAED0", Offset = "0x15BAED0", Length = "0x8")]
	[Token(Token = "0x60015CD")]
	public override XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x15BAE90", Offset = "0x15BAE90", Length = "0x8")]
	[Token(Token = "0x60015C5")]
	public override XmlSchemaValidity get_Validity() { }

	[Address(RVA = "0x15BAF2C", Offset = "0x15BAF2C", Length = "0x1C")]
	[Token(Token = "0x60015D4")]
	internal XmlSchemaType get_XmlType() { }

	[Address(RVA = "0x15BAEA8", Offset = "0x15BAEA8", Length = "0x8")]
	[Token(Token = "0x60015C8")]
	public void set_IsDefault(bool value) { }

	[Address(RVA = "0x15BAEB8", Offset = "0x15BAEB8", Length = "0x8")]
	[Token(Token = "0x60015CA")]
	public void set_IsNil(bool value) { }

	[Address(RVA = "0x15BAEC8", Offset = "0x15BAEC8", Length = "0x8")]
	[Token(Token = "0x60015CC")]
	public void set_MemberType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15BAF14", Offset = "0x15BAF14", Length = "0x10")]
	[Token(Token = "0x60015D2")]
	public void set_SchemaAttribute(XmlSchemaAttribute value) { }

	[Address(RVA = "0x15BAEFC", Offset = "0x15BAEFC", Length = "0x10")]
	[Token(Token = "0x60015D0")]
	public void set_SchemaElement(XmlSchemaElement value) { }

	[Address(RVA = "0x15BAED8", Offset = "0x15BAED8", Length = "0x1C")]
	[Token(Token = "0x60015CE")]
	public void set_SchemaType(XmlSchemaType value) { }

	[Address(RVA = "0x15BAE98", Offset = "0x15BAE98", Length = "0x8")]
	[Token(Token = "0x60015C6")]
	public void set_Validity(XmlSchemaValidity value) { }

}

