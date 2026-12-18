namespace System.Xml.Schema;

[Token(Token = "0x2000178")]
internal abstract class DatatypeImplementation : XmlSchemaDatatype
{
	[Token(Token = "0x2000179")]
	private class SchemaDatatypeMap : IComparable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400080A")]
		private string name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400080B")]
		private DatatypeImplementation type; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400080C")]
		private int parentIndex; //Field offset: 0x20

		[Token(Token = "0x1700040E")]
		public string Name
		{
			[Address(RVA = "0x169F51C", Offset = "0x169F51C", Length = "0x8")]
			[Token(Token = "0x6000F9F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700040F")]
		public int ParentIndex
		{
			[Address(RVA = "0x169F524", Offset = "0x169F524", Length = "0x8")]
			[Token(Token = "0x6000FA0")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x169D1A8", Offset = "0x169D1A8", Length = "0x2C")]
		[Token(Token = "0x6000F9C")]
		internal SchemaDatatypeMap(string name, DatatypeImplementation type) { }

		[Address(RVA = "0x169D1D4", Offset = "0x169D1D4", Length = "0x3C")]
		[Token(Token = "0x6000F9D")]
		internal SchemaDatatypeMap(string name, DatatypeImplementation type, int parentIndex) { }

		[Address(RVA = "0x169F52C", Offset = "0x169F52C", Length = "0x3C")]
		[Token(Token = "0x6000FA1")]
		public override int CompareTo(object obj) { }

		[Address(RVA = "0x169F51C", Offset = "0x169F51C", Length = "0x8")]
		[Token(Token = "0x6000F9F")]
		public string get_Name() { }

		[Address(RVA = "0x169F524", Offset = "0x169F524", Length = "0x8")]
		[Token(Token = "0x6000FA0")]
		public int get_ParentIndex() { }

		[Address(RVA = "0x169F508", Offset = "0x169F508", Length = "0x14")]
		[Token(Token = "0x6000F9E")]
		public static DatatypeImplementation op_Explicit(SchemaDatatypeMap sdm) { }

	}

	[Token(Token = "0x40007B4")]
	private static Hashtable builtinTypes; //Field offset: 0x0
	[Token(Token = "0x40007B5")]
	private static XmlSchemaSimpleType[] enumToTypeCode; //Field offset: 0x8
	[Token(Token = "0x40007B6")]
	private static XmlSchemaSimpleType anySimpleType; //Field offset: 0x10
	[Token(Token = "0x40007B7")]
	private static XmlSchemaSimpleType anyAtomicType; //Field offset: 0x18
	[Token(Token = "0x40007B8")]
	private static XmlSchemaSimpleType untypedAtomicType; //Field offset: 0x20
	[Token(Token = "0x40007B9")]
	private static XmlSchemaSimpleType yearMonthDurationType; //Field offset: 0x28
	[Token(Token = "0x40007BA")]
	private static XmlSchemaSimpleType dayTimeDurationType; //Field offset: 0x30
	[Token(Token = "0x40007BB")]
	private static XmlSchemaSimpleType normalizedStringTypeV1Compat; //Field offset: 0x38
	[Token(Token = "0x40007BC")]
	private static XmlSchemaSimpleType tokenTypeV1Compat; //Field offset: 0x40
	[Token(Token = "0x40007BD")]
	internal static XmlQualifiedName QnAnySimpleType; //Field offset: 0x48
	[Token(Token = "0x40007BE")]
	internal static XmlQualifiedName QnAnyType; //Field offset: 0x50
	[Token(Token = "0x40007BF")]
	internal static FacetsChecker stringFacetsChecker; //Field offset: 0x58
	[Token(Token = "0x40007C0")]
	internal static FacetsChecker miscFacetsChecker; //Field offset: 0x60
	[Token(Token = "0x40007C1")]
	internal static FacetsChecker numeric2FacetsChecker; //Field offset: 0x68
	[Token(Token = "0x40007C2")]
	internal static FacetsChecker binaryFacetsChecker; //Field offset: 0x70
	[Token(Token = "0x40007C3")]
	internal static FacetsChecker dateTimeFacetsChecker; //Field offset: 0x78
	[Token(Token = "0x40007C4")]
	internal static FacetsChecker durationFacetsChecker; //Field offset: 0x80
	[Token(Token = "0x40007C5")]
	internal static FacetsChecker listFacetsChecker; //Field offset: 0x88
	[Token(Token = "0x40007C6")]
	internal static FacetsChecker qnameFacetsChecker; //Field offset: 0x90
	[Token(Token = "0x40007C7")]
	internal static FacetsChecker unionFacetsChecker; //Field offset: 0x98
	[Token(Token = "0x40007C8")]
	private static readonly DatatypeImplementation c_anySimpleType; //Field offset: 0xA0
	[Token(Token = "0x40007C9")]
	private static readonly DatatypeImplementation c_anyURI; //Field offset: 0xA8
	[Token(Token = "0x40007CA")]
	private static readonly DatatypeImplementation c_base64Binary; //Field offset: 0xB0
	[Token(Token = "0x40007CB")]
	private static readonly DatatypeImplementation c_boolean; //Field offset: 0xB8
	[Token(Token = "0x40007CC")]
	private static readonly DatatypeImplementation c_byte; //Field offset: 0xC0
	[Token(Token = "0x40007CD")]
	private static readonly DatatypeImplementation c_char; //Field offset: 0xC8
	[Token(Token = "0x40007CE")]
	private static readonly DatatypeImplementation c_date; //Field offset: 0xD0
	[Token(Token = "0x40007CF")]
	private static readonly DatatypeImplementation c_dateTime; //Field offset: 0xD8
	[Token(Token = "0x40007D0")]
	private static readonly DatatypeImplementation c_dateTimeNoTz; //Field offset: 0xE0
	[Token(Token = "0x40007D1")]
	private static readonly DatatypeImplementation c_dateTimeTz; //Field offset: 0xE8
	[Token(Token = "0x40007D2")]
	private static readonly DatatypeImplementation c_day; //Field offset: 0xF0
	[Token(Token = "0x40007D3")]
	private static readonly DatatypeImplementation c_decimal; //Field offset: 0xF8
	[Token(Token = "0x40007D4")]
	private static readonly DatatypeImplementation c_double; //Field offset: 0x100
	[Token(Token = "0x40007D5")]
	private static readonly DatatypeImplementation c_doubleXdr; //Field offset: 0x108
	[Token(Token = "0x40007D6")]
	private static readonly DatatypeImplementation c_duration; //Field offset: 0x110
	[Token(Token = "0x40007D7")]
	private static readonly DatatypeImplementation c_ENTITY; //Field offset: 0x118
	[Token(Token = "0x40007D8")]
	private static readonly DatatypeImplementation c_ENTITIES; //Field offset: 0x120
	[Token(Token = "0x40007D9")]
	private static readonly DatatypeImplementation c_ENUMERATION; //Field offset: 0x128
	[Token(Token = "0x40007DA")]
	private static readonly DatatypeImplementation c_fixed; //Field offset: 0x130
	[Token(Token = "0x40007DB")]
	private static readonly DatatypeImplementation c_float; //Field offset: 0x138
	[Token(Token = "0x40007DC")]
	private static readonly DatatypeImplementation c_floatXdr; //Field offset: 0x140
	[Token(Token = "0x40007DD")]
	private static readonly DatatypeImplementation c_hexBinary; //Field offset: 0x148
	[Token(Token = "0x40007DE")]
	private static readonly DatatypeImplementation c_ID; //Field offset: 0x150
	[Token(Token = "0x40007DF")]
	private static readonly DatatypeImplementation c_IDREF; //Field offset: 0x158
	[Token(Token = "0x40007E0")]
	private static readonly DatatypeImplementation c_IDREFS; //Field offset: 0x160
	[Token(Token = "0x40007E1")]
	private static readonly DatatypeImplementation c_int; //Field offset: 0x168
	[Token(Token = "0x40007E2")]
	private static readonly DatatypeImplementation c_integer; //Field offset: 0x170
	[Token(Token = "0x40007E3")]
	private static readonly DatatypeImplementation c_language; //Field offset: 0x178
	[Token(Token = "0x40007E4")]
	private static readonly DatatypeImplementation c_long; //Field offset: 0x180
	[Token(Token = "0x40007E5")]
	private static readonly DatatypeImplementation c_month; //Field offset: 0x188
	[Token(Token = "0x40007E6")]
	private static readonly DatatypeImplementation c_monthDay; //Field offset: 0x190
	[Token(Token = "0x40007E7")]
	private static readonly DatatypeImplementation c_Name; //Field offset: 0x198
	[Token(Token = "0x40007E8")]
	private static readonly DatatypeImplementation c_NCName; //Field offset: 0x1A0
	[Token(Token = "0x40007E9")]
	private static readonly DatatypeImplementation c_negativeInteger; //Field offset: 0x1A8
	[Token(Token = "0x40007EA")]
	private static readonly DatatypeImplementation c_NMTOKEN; //Field offset: 0x1B0
	[Token(Token = "0x40007EB")]
	private static readonly DatatypeImplementation c_NMTOKENS; //Field offset: 0x1B8
	[Token(Token = "0x40007EC")]
	private static readonly DatatypeImplementation c_nonNegativeInteger; //Field offset: 0x1C0
	[Token(Token = "0x40007ED")]
	private static readonly DatatypeImplementation c_nonPositiveInteger; //Field offset: 0x1C8
	[Token(Token = "0x40007EE")]
	private static readonly DatatypeImplementation c_normalizedString; //Field offset: 0x1D0
	[Token(Token = "0x40007EF")]
	private static readonly DatatypeImplementation c_NOTATION; //Field offset: 0x1D8
	[Token(Token = "0x40007F0")]
	private static readonly DatatypeImplementation c_positiveInteger; //Field offset: 0x1E0
	[Token(Token = "0x40007F1")]
	private static readonly DatatypeImplementation c_QName; //Field offset: 0x1E8
	[Token(Token = "0x40007F2")]
	private static readonly DatatypeImplementation c_QNameXdr; //Field offset: 0x1F0
	[Token(Token = "0x40007F3")]
	private static readonly DatatypeImplementation c_short; //Field offset: 0x1F8
	[Token(Token = "0x40007F4")]
	private static readonly DatatypeImplementation c_string; //Field offset: 0x200
	[Token(Token = "0x40007F5")]
	private static readonly DatatypeImplementation c_time; //Field offset: 0x208
	[Token(Token = "0x40007F6")]
	private static readonly DatatypeImplementation c_timeNoTz; //Field offset: 0x210
	[Token(Token = "0x40007F7")]
	private static readonly DatatypeImplementation c_timeTz; //Field offset: 0x218
	[Token(Token = "0x40007F8")]
	private static readonly DatatypeImplementation c_token; //Field offset: 0x220
	[Token(Token = "0x40007F9")]
	private static readonly DatatypeImplementation c_unsignedByte; //Field offset: 0x228
	[Token(Token = "0x40007FA")]
	private static readonly DatatypeImplementation c_unsignedInt; //Field offset: 0x230
	[Token(Token = "0x40007FB")]
	private static readonly DatatypeImplementation c_unsignedLong; //Field offset: 0x238
	[Token(Token = "0x40007FC")]
	private static readonly DatatypeImplementation c_unsignedShort; //Field offset: 0x240
	[Token(Token = "0x40007FD")]
	private static readonly DatatypeImplementation c_uuid; //Field offset: 0x248
	[Token(Token = "0x40007FE")]
	private static readonly DatatypeImplementation c_year; //Field offset: 0x250
	[Token(Token = "0x40007FF")]
	private static readonly DatatypeImplementation c_yearMonth; //Field offset: 0x258
	[Token(Token = "0x4000800")]
	internal static readonly DatatypeImplementation c_normalizedStringV1Compat; //Field offset: 0x260
	[Token(Token = "0x4000801")]
	internal static readonly DatatypeImplementation c_tokenV1Compat; //Field offset: 0x268
	[Token(Token = "0x4000802")]
	private static readonly DatatypeImplementation c_anyAtomicType; //Field offset: 0x270
	[Token(Token = "0x4000803")]
	private static readonly DatatypeImplementation c_dayTimeDuration; //Field offset: 0x278
	[Token(Token = "0x4000804")]
	private static readonly DatatypeImplementation c_untypedAtomicType; //Field offset: 0x280
	[Token(Token = "0x4000805")]
	private static readonly DatatypeImplementation c_yearMonthDuration; //Field offset: 0x288
	[Token(Token = "0x4000806")]
	private static readonly DatatypeImplementation[] c_tokenizedTypes; //Field offset: 0x290
	[Token(Token = "0x4000807")]
	private static readonly DatatypeImplementation[] c_tokenizedTypesXsd; //Field offset: 0x298
	[Token(Token = "0x4000808")]
	private static readonly SchemaDatatypeMap[] c_XdrTypes; //Field offset: 0x2A0
	[Token(Token = "0x4000809")]
	private static readonly SchemaDatatypeMap[] c_XsdTypes; //Field offset: 0x2A8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007AF")]
	private XmlSchemaDatatypeVariety variety; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007B0")]
	private RestrictionFacets restriction; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007B1")]
	private DatatypeImplementation baseType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007B2")]
	private XmlValueConverter valueConverter; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007B3")]
	private XmlSchemaType parentSchemaType; //Field offset: 0x30

	[Token(Token = "0x170003FF")]
	internal static XmlSchemaSimpleType AnySimpleType
	{
		[Address(RVA = "0x169D9F0", Offset = "0x169D9F0", Length = "0x58")]
		[Token(Token = "0x6000F71")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700040A")]
	protected DatatypeImplementation Base
	{
		[Address(RVA = "0x169ED3C", Offset = "0x169ED3C", Length = "0x8")]
		[Token(Token = "0x6000F92")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700040D")]
	internal virtual XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Address(RVA = "0x169ED44", Offset = "0x169ED44", Length = "0x8")]
		[Token(Token = "0x6000F95")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000401")]
	internal virtual FacetsChecker FacetsChecker
	{
		[Address(RVA = "0x169EC10", Offset = "0x169EC10", Length = "0x58")]
		[Token(Token = "0x6000F89")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000408")]
	internal virtual bool HasLexicalFacets
	{
		[Address(RVA = "0x169ECEC", Offset = "0x169ECEC", Length = "0x28")]
		[Token(Token = "0x6000F90")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000409")]
	internal virtual bool HasValueFacets
	{
		[Address(RVA = "0x169ED14", Offset = "0x169ED14", Length = "0x28")]
		[Token(Token = "0x6000F91")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700040B")]
	internal abstract Type ListValueType
	{
		[Token(Token = "0x6000F93")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000407")]
	internal virtual RestrictionFacets Restriction
	{
		[Address(RVA = "0x169ECE4", Offset = "0x169ECE4", Length = "0x8")]
		[Token(Token = "0x6000F8F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000403")]
	public virtual XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x169EC9C", Offset = "0x169EC9C", Length = "0x8")]
		[Token(Token = "0x6000F8B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000406")]
	public virtual XmlTypeCode TypeCode
	{
		[Address(RVA = "0x169ECDC", Offset = "0x169ECDC", Length = "0x8")]
		[Token(Token = "0x6000F8E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000400")]
	internal static XmlSchemaSimpleType UntypedAtomicType
	{
		[Address(RVA = "0x169DA48", Offset = "0x169DA48", Length = "0x58")]
		[Token(Token = "0x6000F72")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700040C")]
	internal abstract RestrictionFlags ValidRestrictionFlags
	{
		[Token(Token = "0x6000F94")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000402")]
	internal virtual XmlValueConverter ValueConverter
	{
		[Address(RVA = "0x169EC68", Offset = "0x169EC68", Length = "0x34")]
		[Token(Token = "0x6000F8A")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x17000404")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x169ECA4", Offset = "0x169ECA4", Length = "0x30")]
		[Token(Token = "0x6000F8C")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000405")]
	public virtual XmlSchemaDatatypeVariety Variety
	{
		[Address(RVA = "0x169ECD4", Offset = "0x169ECD4", Length = "0x8")]
		[Token(Token = "0x6000F8D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1698C14", Offset = "0x1698C14", Length = "0x3564")]
	[Token(Token = "0x6000F70")]
	private static DatatypeImplementation() { }

	[Address(RVA = "0x169F500", Offset = "0x169F500", Length = "0x8")]
	[Token(Token = "0x6000F9B")]
	protected DatatypeImplementation() { }

	[Address(RVA = "0x169F4A4", Offset = "0x169F4A4", Length = "0x5C")]
	[Token(Token = "0x6000F9A")]
	protected int Compare(Byte[] value1, Byte[] value2) { }

	[Address(RVA = "0x169D210", Offset = "0x169D210", Length = "0x7E0")]
	[Token(Token = "0x6000F79")]
	internal static void CreateBuiltinTypes() { }

	[Address(RVA = "0x169EC08", Offset = "0x169EC08", Length = "0x8")]
	[Token(Token = "0x6000F88")]
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x169C6A0", Offset = "0x169C6A0", Length = "0x180")]
	[Token(Token = "0x6000F82")]
	internal XmlSchemaDatatype DeriveByList(int minSize, XmlSchemaType schemaType) { }

	[Address(RVA = "0x169E670", Offset = "0x169E670", Length = "0xC")]
	[Token(Token = "0x6000F81")]
	internal virtual XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType) { }

	[Address(RVA = "0x169E58C", Offset = "0x169E58C", Length = "0xE4")]
	[Token(Token = "0x6000F80")]
	internal virtual XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType) { }

	[Address(RVA = "0x169E768", Offset = "0x169E768", Length = "0xAC")]
	[Token(Token = "0x6000F83")]
	internal static DatatypeImplementation DeriveByUnion(XmlSchemaSimpleType[] types, XmlSchemaType schemaType) { }

	[Address(RVA = "0x169DDEC", Offset = "0x169DDEC", Length = "0x1FC")]
	[Token(Token = "0x6000F78")]
	internal static void FinishBuiltinType(XmlSchemaSimpleType derivedType, XmlSchemaSimpleType baseType) { }

	[Address(RVA = "0x169DC58", Offset = "0x169DC58", Length = "0xC0")]
	[Token(Token = "0x6000F76")]
	private static DatatypeImplementation FromTypeName(string name) { }

	[Address(RVA = "0x169DB98", Offset = "0x169DB98", Length = "0xC0")]
	[Token(Token = "0x6000F75")]
	internal static DatatypeImplementation FromXdrName(string name) { }

	[Address(RVA = "0x169DAA0", Offset = "0x169DAA0", Length = "0x7C")]
	[Token(Token = "0x6000F73")]
	internal static DatatypeImplementation FromXmlTokenizedType(XmlTokenizedType token) { }

	[Address(RVA = "0x169DB1C", Offset = "0x169DB1C", Length = "0x7C")]
	[Token(Token = "0x6000F74")]
	internal static DatatypeImplementation FromXmlTokenizedTypeXsd(XmlTokenizedType token) { }

	[Address(RVA = "0x169D9F0", Offset = "0x169D9F0", Length = "0x58")]
	[Token(Token = "0x6000F71")]
	internal static XmlSchemaSimpleType get_AnySimpleType() { }

	[Address(RVA = "0x169ED3C", Offset = "0x169ED3C", Length = "0x8")]
	[Token(Token = "0x6000F92")]
	protected DatatypeImplementation get_Base() { }

	[Address(RVA = "0x169ED44", Offset = "0x169ED44", Length = "0x8")]
	[Token(Token = "0x6000F95")]
	internal virtual XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Address(RVA = "0x169EC10", Offset = "0x169EC10", Length = "0x58")]
	[Token(Token = "0x6000F89")]
	internal virtual FacetsChecker get_FacetsChecker() { }

	[Address(RVA = "0x169ECEC", Offset = "0x169ECEC", Length = "0x28")]
	[Token(Token = "0x6000F90")]
	internal virtual bool get_HasLexicalFacets() { }

	[Address(RVA = "0x169ED14", Offset = "0x169ED14", Length = "0x28")]
	[Token(Token = "0x6000F91")]
	internal virtual bool get_HasValueFacets() { }

	[Token(Token = "0x6000F93")]
	internal abstract Type get_ListValueType() { }

	[Address(RVA = "0x169ECE4", Offset = "0x169ECE4", Length = "0x8")]
	[Token(Token = "0x6000F8F")]
	internal virtual RestrictionFacets get_Restriction() { }

	[Address(RVA = "0x169EC9C", Offset = "0x169EC9C", Length = "0x8")]
	[Token(Token = "0x6000F8B")]
	public virtual XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x169ECDC", Offset = "0x169ECDC", Length = "0x8")]
	[Token(Token = "0x6000F8E")]
	public virtual XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x169DA48", Offset = "0x169DA48", Length = "0x58")]
	[Token(Token = "0x6000F72")]
	internal static XmlSchemaSimpleType get_UntypedAtomicType() { }

	[Token(Token = "0x6000F94")]
	internal abstract RestrictionFlags get_ValidRestrictionFlags() { }

	[Address(RVA = "0x169EC68", Offset = "0x169EC68", Length = "0x34")]
	[Token(Token = "0x6000F8A")]
	internal virtual XmlValueConverter get_ValueConverter() { }

	[Address(RVA = "0x169ECA4", Offset = "0x169ECA4", Length = "0x30")]
	[Token(Token = "0x6000F8C")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x169ECD4", Offset = "0x169ECD4", Length = "0x8")]
	[Token(Token = "0x6000F8D")]
	public virtual XmlSchemaDatatypeVariety get_Variety() { }

	[Address(RVA = "0x169E404", Offset = "0x169E404", Length = "0x58")]
	[Token(Token = "0x6000F7E")]
	internal static XmlSchemaSimpleType[] GetBuiltInTypes() { }

	[Address(RVA = "0x169E124", Offset = "0x169E124", Length = "0x170")]
	[Token(Token = "0x6000F7C")]
	internal static XmlSchemaSimpleType GetNormalizedStringTypeV1Compat() { }

	[Address(RVA = "0x169E45C", Offset = "0x169E45C", Length = "0x130")]
	[Token(Token = "0x6000F7F")]
	internal static XmlTypeCode GetPrimitiveTypeCode(XmlTypeCode typeCode) { }

	[Address(RVA = "0x169DFE8", Offset = "0x169DFE8", Length = "0x7C")]
	[Token(Token = "0x6000F7A")]
	internal static XmlSchemaSimpleType GetSimpleTypeFromTypeCode(XmlTypeCode typeCode) { }

	[Address(RVA = "0x169E064", Offset = "0x169E064", Length = "0xC0")]
	[Token(Token = "0x6000F7B")]
	internal static XmlSchemaSimpleType GetSimpleTypeFromXsdType(XmlQualifiedName qname) { }

	[Address(RVA = "0x169E294", Offset = "0x169E294", Length = "0x170")]
	[Token(Token = "0x6000F7D")]
	internal static XmlSchemaSimpleType GetTokenTypeV1Compat() { }

	[Address(RVA = "0x169EF10", Offset = "0x169EF10", Length = "0x6C")]
	[Token(Token = "0x6000F99")]
	internal string GetTypeName() { }

	[Address(RVA = "0x169EB1C", Offset = "0x169EB1C", Length = "0xEC")]
	[Token(Token = "0x6000F87")]
	internal virtual bool IsComparable(XmlSchemaDatatype dtype) { }

	[Address(RVA = "0x169E880", Offset = "0x169E880", Length = "0x1F0")]
	[Token(Token = "0x6000F85")]
	public virtual bool IsDerivedFrom(XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x169EAF8", Offset = "0x169EAF8", Length = "0x24")]
	[Token(Token = "0x6000F86")]
	internal virtual bool IsEqual(object o1, object o2) { }

	[Address(RVA = "0x169ED4C", Offset = "0x169ED4C", Length = "0x1C4")]
	[Token(Token = "0x6000F96")]
	public virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	[Address(RVA = "0x169EF7C", Offset = "0x169EF7C", Length = "0x144")]
	[Token(Token = "0x6000F97")]
	internal virtual object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue) { }

	[Address(RVA = "0x169DD18", Offset = "0x169DD18", Length = "0xD4")]
	[Token(Token = "0x6000F77")]
	internal static XmlSchemaSimpleType StartBuiltinType(XmlQualifiedName qname, XmlSchemaDatatype dataType) { }

	[Address(RVA = "0x169F0C0", Offset = "0x169F0C0", Length = "0x3E4")]
	[Token(Token = "0x6000F98")]
	internal virtual Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue) { }

	[Address(RVA = "0x169E87C", Offset = "0x169E87C", Length = "0x4")]
	[Token(Token = "0x6000F84")]
	internal virtual void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller) { }

}

