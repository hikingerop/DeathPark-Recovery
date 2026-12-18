namespace System.Xml.Serialization;

[Token(Token = "0x2000139")]
internal class XmlTypeMapMemberAttribute : XmlTypeMapMember
{
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006C3")]
	private string _attributeName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006C4")]
	private string _namespace; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006C5")]
	private XmlSchemaForm _form; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006C6")]
	private XmlTypeMapping _mappedType; //Field offset: 0x70

	[Token(Token = "0x17000382")]
	public string AttributeName
	{
		[Address(RVA = "0x1687984", Offset = "0x1687984", Length = "0x8")]
		[Token(Token = "0x6000DE1")]
		 get { } //Length: 8
		[Address(RVA = "0x168798C", Offset = "0x168798C", Length = "0x8")]
		[Token(Token = "0x6000DE2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000384")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x16879A4", Offset = "0x16879A4", Length = "0x8")]
		[Token(Token = "0x6000DE5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000385")]
	public XmlTypeMapping MappedType
	{
		[Address(RVA = "0x16879AC", Offset = "0x16879AC", Length = "0x8")]
		[Token(Token = "0x6000DE6")]
		 get { } //Length: 8
		[Address(RVA = "0x16879B4", Offset = "0x16879B4", Length = "0x8")]
		[Token(Token = "0x6000DE7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000383")]
	public string Namespace
	{
		[Address(RVA = "0x1687994", Offset = "0x1687994", Length = "0x8")]
		[Token(Token = "0x6000DE3")]
		 get { } //Length: 8
		[Address(RVA = "0x168799C", Offset = "0x168799C", Length = "0x8")]
		[Token(Token = "0x6000DE4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1687938", Offset = "0x1687938", Length = "0x4C")]
	[Token(Token = "0x6000DE0")]
	public XmlTypeMapMemberAttribute() { }

	[Address(RVA = "0x1687984", Offset = "0x1687984", Length = "0x8")]
	[Token(Token = "0x6000DE1")]
	public string get_AttributeName() { }

	[Address(RVA = "0x16879AC", Offset = "0x16879AC", Length = "0x8")]
	[Token(Token = "0x6000DE6")]
	public XmlTypeMapping get_MappedType() { }

	[Address(RVA = "0x1687994", Offset = "0x1687994", Length = "0x8")]
	[Token(Token = "0x6000DE3")]
	public string get_Namespace() { }

	[Address(RVA = "0x168798C", Offset = "0x168798C", Length = "0x8")]
	[Token(Token = "0x6000DE2")]
	public void set_AttributeName(string value) { }

	[Address(RVA = "0x16879A4", Offset = "0x16879A4", Length = "0x8")]
	[Token(Token = "0x6000DE5")]
	public void set_Form(XmlSchemaForm value) { }

	[Address(RVA = "0x16879B4", Offset = "0x16879B4", Length = "0x8")]
	[Token(Token = "0x6000DE7")]
	public void set_MappedType(XmlTypeMapping value) { }

	[Address(RVA = "0x168799C", Offset = "0x168799C", Length = "0x8")]
	[Token(Token = "0x6000DE4")]
	public void set_Namespace(string value) { }

}

