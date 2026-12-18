namespace System.Xml.Serialization;

[Token(Token = "0x2000141")]
public class XmlTypeMapping : XmlMapping
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006CD")]
	private string xmlType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006CE")]
	private string xmlTypeNamespace; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006CF")]
	private TypeData type; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006D0")]
	private XmlTypeMapping baseMap; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006D1")]
	private bool multiReferenceType; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x40006D2")]
	private bool includeInSchema; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x40006D3")]
	private bool isNullable; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6B")]
	[Token(Token = "0x40006D4")]
	private bool isAny; //Field offset: 0x6B
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006D5")]
	private ArrayList _derivedTypes; //Field offset: 0x70

	[Token(Token = "0x17000394")]
	internal XmlTypeMapping BaseMap
	{
		[Address(RVA = "0x1687E04", Offset = "0x1687E04", Length = "0x8")]
		[Token(Token = "0x6000E09")]
		internal get { } //Length: 8
		[Address(RVA = "0x1687E0C", Offset = "0x1687E0C", Length = "0x8")]
		[Token(Token = "0x6000E0A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000392")]
	internal ArrayList DerivedTypes
	{
		[Address(RVA = "0x1687DF4", Offset = "0x1687DF4", Length = "0x8")]
		[Token(Token = "0x6000E07")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000391")]
	internal bool HasXmlTypeNamespace
	{
		[Address(RVA = "0x1687DE4", Offset = "0x1687DE4", Length = "0x10")]
		[Token(Token = "0x6000E06")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000395")]
	internal bool IncludeInSchema
	{
		[Address(RVA = "0x1687E14", Offset = "0x1687E14", Length = "0x8")]
		[Token(Token = "0x6000E0B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000397")]
	internal bool IsAny
	{
		[Address(RVA = "0x1687E2C", Offset = "0x1687E2C", Length = "0x8")]
		[Token(Token = "0x6000E0E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1687E34", Offset = "0x1687E34", Length = "0x8")]
		[Token(Token = "0x6000E0F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000396")]
	internal bool IsNullable
	{
		[Address(RVA = "0x1687E1C", Offset = "0x1687E1C", Length = "0x8")]
		[Token(Token = "0x6000E0C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1687E24", Offset = "0x1687E24", Length = "0x8")]
		[Token(Token = "0x6000E0D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000393")]
	internal bool MultiReferenceType
	{
		[Address(RVA = "0x1687DFC", Offset = "0x1687DFC", Length = "0x8")]
		[Token(Token = "0x6000E08")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700038E")]
	internal TypeData TypeData
	{
		[Address(RVA = "0x1687DC4", Offset = "0x1687DC4", Length = "0x8")]
		[Token(Token = "0x6000E01")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700038D")]
	public string TypeFullName
	{
		[Address(RVA = "0x16851F4", Offset = "0x16851F4", Length = "0x18")]
		[Token(Token = "0x6000E00")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700038F")]
	internal string XmlType
	{
		[Address(RVA = "0x1687DCC", Offset = "0x1687DCC", Length = "0x8")]
		[Token(Token = "0x6000E02")]
		internal get { } //Length: 8
		[Address(RVA = "0x1687DD4", Offset = "0x1687DD4", Length = "0x8")]
		[Token(Token = "0x6000E03")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000390")]
	internal string XmlTypeNamespace
	{
		[Address(RVA = "0x168021C", Offset = "0x168021C", Length = "0x24")]
		[Token(Token = "0x6000E04")]
		internal get { } //Length: 36
		[Address(RVA = "0x1687DDC", Offset = "0x1687DDC", Length = "0x8")]
		[Token(Token = "0x6000E05")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1687D1C", Offset = "0x1687D1C", Length = "0xA8")]
	[Token(Token = "0x6000DFF")]
	internal XmlTypeMapping(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace) { }

	[Address(RVA = "0x1687E04", Offset = "0x1687E04", Length = "0x8")]
	[Token(Token = "0x6000E09")]
	internal XmlTypeMapping get_BaseMap() { }

	[Address(RVA = "0x1687DF4", Offset = "0x1687DF4", Length = "0x8")]
	[Token(Token = "0x6000E07")]
	internal ArrayList get_DerivedTypes() { }

	[Address(RVA = "0x1687DE4", Offset = "0x1687DE4", Length = "0x10")]
	[Token(Token = "0x6000E06")]
	internal bool get_HasXmlTypeNamespace() { }

	[Address(RVA = "0x1687E2C", Offset = "0x1687E2C", Length = "0x8")]
	[Token(Token = "0x6000E0E")]
	internal bool get_IsAny() { }

	[Address(RVA = "0x1687E1C", Offset = "0x1687E1C", Length = "0x8")]
	[Token(Token = "0x6000E0C")]
	internal bool get_IsNullable() { }

	[Address(RVA = "0x1687DFC", Offset = "0x1687DFC", Length = "0x8")]
	[Token(Token = "0x6000E08")]
	internal bool get_MultiReferenceType() { }

	[Address(RVA = "0x1687DC4", Offset = "0x1687DC4", Length = "0x8")]
	[Token(Token = "0x6000E01")]
	internal TypeData get_TypeData() { }

	[Address(RVA = "0x16851F4", Offset = "0x16851F4", Length = "0x18")]
	[Token(Token = "0x6000E00")]
	public string get_TypeFullName() { }

	[Address(RVA = "0x1687DCC", Offset = "0x1687DCC", Length = "0x8")]
	[Token(Token = "0x6000E02")]
	internal string get_XmlType() { }

	[Address(RVA = "0x168021C", Offset = "0x168021C", Length = "0x24")]
	[Token(Token = "0x6000E04")]
	internal string get_XmlTypeNamespace() { }

	[Address(RVA = "0x1687E3C", Offset = "0x1687E3C", Length = "0x350")]
	[Token(Token = "0x6000E11")]
	internal XmlTypeMapping GetRealElementMap(string name, string ens) { }

	[Address(RVA = "0x16800B8", Offset = "0x16800B8", Length = "0x164")]
	[Token(Token = "0x6000E10")]
	internal XmlTypeMapping GetRealTypeMap(Type objectType) { }

	[Address(RVA = "0x1687E0C", Offset = "0x1687E0C", Length = "0x8")]
	[Token(Token = "0x6000E0A")]
	internal void set_BaseMap(XmlTypeMapping value) { }

	[Address(RVA = "0x1687E14", Offset = "0x1687E14", Length = "0x8")]
	[Token(Token = "0x6000E0B")]
	internal void set_IncludeInSchema(bool value) { }

	[Address(RVA = "0x1687E34", Offset = "0x1687E34", Length = "0x8")]
	[Token(Token = "0x6000E0F")]
	internal void set_IsAny(bool value) { }

	[Address(RVA = "0x1687E24", Offset = "0x1687E24", Length = "0x8")]
	[Token(Token = "0x6000E0D")]
	internal void set_IsNullable(bool value) { }

	[Address(RVA = "0x1687DD4", Offset = "0x1687DD4", Length = "0x8")]
	[Token(Token = "0x6000E03")]
	internal void set_XmlType(string value) { }

	[Address(RVA = "0x1687DDC", Offset = "0x1687DDC", Length = "0x8")]
	[Token(Token = "0x6000E05")]
	internal void set_XmlTypeNamespace(string value) { }

	[Address(RVA = "0x168818C", Offset = "0x168818C", Length = "0x80")]
	[Token(Token = "0x6000E12")]
	internal void UpdateRoot(XmlQualifiedName qname) { }

}

