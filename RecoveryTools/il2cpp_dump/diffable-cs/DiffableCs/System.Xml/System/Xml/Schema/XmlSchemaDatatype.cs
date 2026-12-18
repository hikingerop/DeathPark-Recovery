namespace System.Xml.Schema;

[Token(Token = "0x200020E")]
public abstract class XmlSchemaDatatype
{

	[Token(Token = "0x170005C3")]
	internal abstract XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		[Token(Token = "0x6001510")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005C2")]
	internal abstract FacetsChecker FacetsChecker
	{
		[Token(Token = "0x600150F")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005BE")]
	internal abstract bool HasLexicalFacets
	{
		[Token(Token = "0x6001507")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005BF")]
	internal abstract bool HasValueFacets
	{
		[Token(Token = "0x6001508")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005C1")]
	internal abstract RestrictionFacets Restriction
	{
		[Token(Token = "0x600150A")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005BB")]
	public abstract XmlTokenizedType TokenizedType
	{
		[Token(Token = "0x6001502")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170005BD")]
	public override XmlTypeCode TypeCode
	{
		[Address(RVA = "0x15B8A34", Offset = "0x15B8A34", Length = "0x8")]
		[Token(Token = "0x6001505")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005C4")]
	internal string TypeCodeString
	{
		[Address(RVA = "0x15B8A44", Offset = "0x15B8A44", Length = "0x11C")]
		[Token(Token = "0x6001516")]
		internal get { } //Length: 284
	}

	[Token(Token = "0x170005C0")]
	internal abstract XmlValueConverter ValueConverter
	{
		[Token(Token = "0x6001509")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170005BA")]
	public abstract Type ValueType
	{
		[Token(Token = "0x6001501")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170005BC")]
	public override XmlSchemaDatatypeVariety Variety
	{
		[Address(RVA = "0x15B8A2C", Offset = "0x15B8A2C", Length = "0x8")]
		[Token(Token = "0x6001504")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B976C", Offset = "0x15B976C", Length = "0x8")]
	[Token(Token = "0x600151E")]
	protected XmlSchemaDatatype() { }

	[Token(Token = "0x600150B")]
	internal abstract int Compare(object value1, object value2) { }

	[Address(RVA = "0x15B900C", Offset = "0x15B900C", Length = "0x6A0")]
	[Token(Token = "0x6001518")]
	internal static string ConcatenatedToString(object value) { }

	[Token(Token = "0x6001512")]
	internal abstract XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType) { }

	[Token(Token = "0x6001511")]
	internal abstract XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType) { }

	[Address(RVA = "0x15B9704", Offset = "0x15B9704", Length = "0x68")]
	[Token(Token = "0x600151C")]
	internal static XmlSchemaDatatype DeriveByUnion(XmlSchemaSimpleType[] types, XmlSchemaType schemaType) { }

	[Address(RVA = "0x15AAC50", Offset = "0x15AAC50", Length = "0x58")]
	[Token(Token = "0x600151B")]
	internal static XmlSchemaDatatype FromXdrName(string name) { }

	[Address(RVA = "0x15AC298", Offset = "0x15AC298", Length = "0x58")]
	[Token(Token = "0x6001519")]
	internal static XmlSchemaDatatype FromXmlTokenizedType(XmlTokenizedType token) { }

	[Address(RVA = "0x15B96AC", Offset = "0x15B96AC", Length = "0x58")]
	[Token(Token = "0x600151A")]
	internal static XmlSchemaDatatype FromXmlTokenizedTypeXsd(XmlTokenizedType token) { }

	[Token(Token = "0x6001510")]
	internal abstract XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	[Token(Token = "0x600150F")]
	internal abstract FacetsChecker get_FacetsChecker() { }

	[Token(Token = "0x6001507")]
	internal abstract bool get_HasLexicalFacets() { }

	[Token(Token = "0x6001508")]
	internal abstract bool get_HasValueFacets() { }

	[Token(Token = "0x600150A")]
	internal abstract RestrictionFacets get_Restriction() { }

	[Token(Token = "0x6001502")]
	public abstract XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x15B8A34", Offset = "0x15B8A34", Length = "0x8")]
	[Token(Token = "0x6001505")]
	public override XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x15B8A44", Offset = "0x15B8A44", Length = "0x11C")]
	[Token(Token = "0x6001516")]
	internal string get_TypeCodeString() { }

	[Token(Token = "0x6001509")]
	internal abstract XmlValueConverter get_ValueConverter() { }

	[Token(Token = "0x6001501")]
	public abstract Type get_ValueType() { }

	[Address(RVA = "0x15B8A2C", Offset = "0x15B8A2C", Length = "0x8")]
	[Token(Token = "0x6001504")]
	public override XmlSchemaDatatypeVariety get_Variety() { }

	[Token(Token = "0x6001515")]
	internal abstract bool IsComparable(XmlSchemaDatatype dtype) { }

	[Address(RVA = "0x15B8A3C", Offset = "0x15B8A3C", Length = "0x8")]
	[Token(Token = "0x6001506")]
	public override bool IsDerivedFrom(XmlSchemaDatatype datatype) { }

	[Token(Token = "0x6001514")]
	internal abstract bool IsEqual(object o1, object o2) { }

	[Token(Token = "0x6001503")]
	public abstract object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	[Token(Token = "0x600150C")]
	internal abstract object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue) { }

	[Token(Token = "0x600150E")]
	internal abstract Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue) { }

	[Token(Token = "0x600150D")]
	internal abstract Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	[Address(RVA = "0x15B8B60", Offset = "0x15B8B60", Length = "0x4AC")]
	[Token(Token = "0x6001517")]
	internal string TypeCodeToString(XmlTypeCode typeCode) { }

	[Token(Token = "0x6001513")]
	internal abstract void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller) { }

	[Address(RVA = "0x15A891C", Offset = "0x15A891C", Length = "0x1BC")]
	[Token(Token = "0x600151D")]
	internal static string XdrCanonizeUri(string uri, XmlNameTable nameTable, SchemaNames schemaNames) { }

}

