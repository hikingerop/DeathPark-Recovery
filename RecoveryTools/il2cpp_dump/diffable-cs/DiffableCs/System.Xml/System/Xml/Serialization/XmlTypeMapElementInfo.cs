namespace System.Xml.Serialization;

[Token(Token = "0x2000136")]
internal class XmlTypeMapElementInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006AE")]
	private string _elementName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AF")]
	private string _namespace; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006B0")]
	private XmlSchemaForm _form; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006B1")]
	private XmlTypeMapMember _member; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006B2")]
	private object _choiceValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006B3")]
	private bool _isNullable; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40006B4")]
	private int _nestingLevel; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006B5")]
	private XmlTypeMapping _mappedType; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006B6")]
	private TypeData _type; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006B7")]
	private bool _wrappedElement; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40006B8")]
	private int _explicitOrder; //Field offset: 0x54

	[Token(Token = "0x1700036C")]
	public object ChoiceValue
	{
		[Address(RVA = "0x1686B84", Offset = "0x1686B84", Length = "0x8")]
		[Token(Token = "0x6000DAC")]
		 get { } //Length: 8
		[Address(RVA = "0x1686B8C", Offset = "0x1686B8C", Length = "0x8")]
		[Token(Token = "0x6000DAD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000370")]
	public string DataTypeName
	{
		[Address(RVA = "0x1683D98", Offset = "0x1683D98", Length = "0x2C")]
		[Token(Token = "0x6000DB3")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700036F")]
	public string DataTypeNamespace
	{
		[Address(RVA = "0x1683DC4", Offset = "0x1683DC4", Length = "0x68")]
		[Token(Token = "0x6000DB2")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700036D")]
	public string ElementName
	{
		[Address(RVA = "0x1686B94", Offset = "0x1686B94", Length = "0x8")]
		[Token(Token = "0x6000DAE")]
		 get { } //Length: 8
		[Address(RVA = "0x1686B9C", Offset = "0x1686B9C", Length = "0x8")]
		[Token(Token = "0x6000DAF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700037A")]
	public int ExplicitOrder
	{
		[Address(RVA = "0x1686DA8", Offset = "0x1686DA8", Length = "0x8")]
		[Token(Token = "0x6000DC3")]
		 get { } //Length: 8
		[Address(RVA = "0x1686DB0", Offset = "0x1686DB0", Length = "0x8")]
		[Token(Token = "0x6000DC4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000371")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x1686BB4", Offset = "0x1686BB4", Length = "0x8")]
		[Token(Token = "0x6000DB4")]
		 get { } //Length: 8
		[Address(RVA = "0x1686BBC", Offset = "0x1686BBC", Length = "0x8")]
		[Token(Token = "0x6000DB5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000373")]
	public bool IsNullable
	{
		[Address(RVA = "0x1686BD4", Offset = "0x1686BD4", Length = "0x8")]
		[Token(Token = "0x6000DB8")]
		 get { } //Length: 8
		[Address(RVA = "0x1686BDC", Offset = "0x1686BDC", Length = "0x8")]
		[Token(Token = "0x6000DB9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000378")]
	public bool IsTextElement
	{
		[Address(RVA = "0x1686C24", Offset = "0x1686C24", Length = "0x4C")]
		[Token(Token = "0x6000DBF")]
		 get { } //Length: 76
		[Address(RVA = "0x1686C70", Offset = "0x1686C70", Length = "0xAC")]
		[Token(Token = "0x6000DC0")]
		 set { } //Length: 172
	}

	[Token(Token = "0x17000379")]
	public bool IsUnnamedAnyElement
	{
		[Address(RVA = "0x1686D1C", Offset = "0x1686D1C", Length = "0x20")]
		[Token(Token = "0x6000DC1")]
		 get { } //Length: 32
		[Address(RVA = "0x1686D3C", Offset = "0x1686D3C", Length = "0x6C")]
		[Token(Token = "0x6000DC2")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000372")]
	public XmlTypeMapping MappedType
	{
		[Address(RVA = "0x1686BC4", Offset = "0x1686BC4", Length = "0x8")]
		[Token(Token = "0x6000DB6")]
		 get { } //Length: 8
		[Address(RVA = "0x1686BCC", Offset = "0x1686BCC", Length = "0x8")]
		[Token(Token = "0x6000DB7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000374")]
	public XmlTypeMapMember Member
	{
		[Address(RVA = "0x1686BE4", Offset = "0x1686BE4", Length = "0x8")]
		[Token(Token = "0x6000DBA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000376")]
	public bool MultiReferenceType
	{
		[Address(RVA = "0x1686BF4", Offset = "0x1686BF4", Length = "0x20")]
		[Token(Token = "0x6000DBC")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700036E")]
	public string Namespace
	{
		[Address(RVA = "0x1686BA4", Offset = "0x1686BA4", Length = "0x8")]
		[Token(Token = "0x6000DB0")]
		 get { } //Length: 8
		[Address(RVA = "0x1686BAC", Offset = "0x1686BAC", Length = "0x8")]
		[Token(Token = "0x6000DB1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000375")]
	public int NestingLevel
	{
		[Address(RVA = "0x1686BEC", Offset = "0x1686BEC", Length = "0x8")]
		[Token(Token = "0x6000DBB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700036B")]
	public TypeData TypeData
	{
		[Address(RVA = "0x1686B7C", Offset = "0x1686B7C", Length = "0x8")]
		[Token(Token = "0x6000DAB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000377")]
	public bool WrappedElement
	{
		[Address(RVA = "0x1686C14", Offset = "0x1686C14", Length = "0x8")]
		[Token(Token = "0x6000DBD")]
		 get { } //Length: 8
		[Address(RVA = "0x1686C1C", Offset = "0x1686C1C", Length = "0x8")]
		[Token(Token = "0x6000DBE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1686AD0", Offset = "0x1686AD0", Length = "0xAC")]
	[Token(Token = "0x6000DAA")]
	public XmlTypeMapElementInfo(XmlTypeMapMember member, TypeData type) { }

	[Address(RVA = "0x1686DB8", Offset = "0x1686DB8", Length = "0x138")]
	[Token(Token = "0x6000DC5")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1686B84", Offset = "0x1686B84", Length = "0x8")]
	[Token(Token = "0x6000DAC")]
	public object get_ChoiceValue() { }

	[Address(RVA = "0x1683D98", Offset = "0x1683D98", Length = "0x2C")]
	[Token(Token = "0x6000DB3")]
	public string get_DataTypeName() { }

	[Address(RVA = "0x1683DC4", Offset = "0x1683DC4", Length = "0x68")]
	[Token(Token = "0x6000DB2")]
	public string get_DataTypeNamespace() { }

	[Address(RVA = "0x1686B94", Offset = "0x1686B94", Length = "0x8")]
	[Token(Token = "0x6000DAE")]
	public string get_ElementName() { }

	[Address(RVA = "0x1686DA8", Offset = "0x1686DA8", Length = "0x8")]
	[Token(Token = "0x6000DC3")]
	public int get_ExplicitOrder() { }

	[Address(RVA = "0x1686BB4", Offset = "0x1686BB4", Length = "0x8")]
	[Token(Token = "0x6000DB4")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x1686BD4", Offset = "0x1686BD4", Length = "0x8")]
	[Token(Token = "0x6000DB8")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x1686C24", Offset = "0x1686C24", Length = "0x4C")]
	[Token(Token = "0x6000DBF")]
	public bool get_IsTextElement() { }

	[Address(RVA = "0x1686D1C", Offset = "0x1686D1C", Length = "0x20")]
	[Token(Token = "0x6000DC1")]
	public bool get_IsUnnamedAnyElement() { }

	[Address(RVA = "0x1686BC4", Offset = "0x1686BC4", Length = "0x8")]
	[Token(Token = "0x6000DB6")]
	public XmlTypeMapping get_MappedType() { }

	[Address(RVA = "0x1686BE4", Offset = "0x1686BE4", Length = "0x8")]
	[Token(Token = "0x6000DBA")]
	public XmlTypeMapMember get_Member() { }

	[Address(RVA = "0x1686BF4", Offset = "0x1686BF4", Length = "0x20")]
	[Token(Token = "0x6000DBC")]
	public bool get_MultiReferenceType() { }

	[Address(RVA = "0x1686BA4", Offset = "0x1686BA4", Length = "0x8")]
	[Token(Token = "0x6000DB0")]
	public string get_Namespace() { }

	[Address(RVA = "0x1686B7C", Offset = "0x1686B7C", Length = "0x8")]
	[Token(Token = "0x6000DAB")]
	public TypeData get_TypeData() { }

	[Address(RVA = "0x1686C14", Offset = "0x1686C14", Length = "0x8")]
	[Token(Token = "0x6000DBD")]
	public bool get_WrappedElement() { }

	[Address(RVA = "0x1686EF0", Offset = "0x1686EF0", Length = "0x8")]
	[Token(Token = "0x6000DC6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1686B8C", Offset = "0x1686B8C", Length = "0x8")]
	[Token(Token = "0x6000DAD")]
	public void set_ChoiceValue(object value) { }

	[Address(RVA = "0x1686B9C", Offset = "0x1686B9C", Length = "0x8")]
	[Token(Token = "0x6000DAF")]
	public void set_ElementName(string value) { }

	[Address(RVA = "0x1686DB0", Offset = "0x1686DB0", Length = "0x8")]
	[Token(Token = "0x6000DC4")]
	public void set_ExplicitOrder(int value) { }

	[Address(RVA = "0x1686BBC", Offset = "0x1686BBC", Length = "0x8")]
	[Token(Token = "0x6000DB5")]
	public void set_Form(XmlSchemaForm value) { }

	[Address(RVA = "0x1686BDC", Offset = "0x1686BDC", Length = "0x8")]
	[Token(Token = "0x6000DB9")]
	public void set_IsNullable(bool value) { }

	[Address(RVA = "0x1686C70", Offset = "0x1686C70", Length = "0xAC")]
	[Token(Token = "0x6000DC0")]
	public void set_IsTextElement(bool value) { }

	[Address(RVA = "0x1686D3C", Offset = "0x1686D3C", Length = "0x6C")]
	[Token(Token = "0x6000DC2")]
	public void set_IsUnnamedAnyElement(bool value) { }

	[Address(RVA = "0x1686BCC", Offset = "0x1686BCC", Length = "0x8")]
	[Token(Token = "0x6000DB7")]
	public void set_MappedType(XmlTypeMapping value) { }

	[Address(RVA = "0x1686BAC", Offset = "0x1686BAC", Length = "0x8")]
	[Token(Token = "0x6000DB1")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x1686BEC", Offset = "0x1686BEC", Length = "0x8")]
	[Token(Token = "0x6000DBB")]
	public void set_NestingLevel(int value) { }

	[Address(RVA = "0x1686C1C", Offset = "0x1686C1C", Length = "0x8")]
	[Token(Token = "0x6000DBE")]
	public void set_WrappedElement(bool value) { }

}

