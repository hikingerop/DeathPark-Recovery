namespace System.Xml;

[Token(Token = "0x20000BB")]
internal class DtdParser : IDtdParser
{
	[Token(Token = "0x20000BE")]
	private enum LiteralType
	{
		AttributeValue = 0,
		EntityReplText = 1,
		SystemOrPublicID = 2,
	}

	[Token(Token = "0x20000C0")]
	private class ParseElementOnlyContent_LocalFrame
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400053C")]
		public int startParenEntityId; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400053D")]
		public Token parsingSchema; //Field offset: 0x14

		[Address(RVA = "0x164E754", Offset = "0x164E754", Length = "0x2C")]
		[Token(Token = "0x6000A5F")]
		public ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam) { }

	}

	[Token(Token = "0x20000BD")]
	private enum ScanningFunction
	{
		SubsetContent = 0,
		Name = 1,
		QName = 2,
		Nmtoken = 3,
		Doctype1 = 4,
		Doctype2 = 5,
		Element1 = 6,
		Element2 = 7,
		Element3 = 8,
		Element4 = 9,
		Element5 = 10,
		Element6 = 11,
		Element7 = 12,
		Attlist1 = 13,
		Attlist2 = 14,
		Attlist3 = 15,
		Attlist4 = 16,
		Attlist5 = 17,
		Attlist6 = 18,
		Attlist7 = 19,
		Entity1 = 20,
		Entity2 = 21,
		Entity3 = 22,
		Notation1 = 23,
		CondSection1 = 24,
		CondSection2 = 25,
		CondSection3 = 26,
		Literal = 27,
		SystemId = 28,
		PublicId1 = 29,
		PublicId2 = 30,
		ClosingTag = 31,
		ParamEntitySpace = 32,
		None = 33,
	}

	[Token(Token = "0x20000BC")]
	private enum Token
	{
		CDATA = 0,
		ID = 1,
		IDREF = 2,
		IDREFS = 3,
		ENTITY = 4,
		ENTITIES = 5,
		NMTOKEN = 6,
		NMTOKENS = 7,
		NOTATION = 8,
		None = 9,
		PERef = 10,
		AttlistDecl = 11,
		ElementDecl = 12,
		EntityDecl = 13,
		NotationDecl = 14,
		Comment = 15,
		PI = 16,
		CondSectionStart = 17,
		CondSectionEnd = 18,
		Eof = 19,
		REQUIRED = 20,
		IMPLIED = 21,
		FIXED = 22,
		QName = 23,
		Name = 24,
		Nmtoken = 25,
		Quote = 26,
		LeftParen = 27,
		RightParen = 28,
		GreaterThan = 29,
		Or = 30,
		LeftBracket = 31,
		RightBracket = 32,
		PUBLIC = 33,
		SYSTEM = 34,
		Literal = 35,
		DOCTYPE = 36,
		NData = 37,
		Percent = 38,
		Star = 39,
		QMark = 40,
		Plus = 41,
		PCDATA = 42,
		Comma = 43,
		ANY = 44,
		EMPTY = 45,
		IGNORE = 46,
		INCLUDE = 47,
	}

	[Token(Token = "0x20000BF")]
	private class UndeclaredNotation
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000538")]
		internal string name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000539")]
		internal int lineNo; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400053A")]
		internal int linePos; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400053B")]
		internal UndeclaredNotation next; //Field offset: 0x20

		[Address(RVA = "0x164E714", Offset = "0x164E714", Length = "0x40")]
		[Token(Token = "0x6000A5E")]
		internal UndeclaredNotation(string name, int lineNo, int linePos) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004BF")]
	private IDtdParserAdapter readerAdapter; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004C0")]
	private IDtdParserAdapterWithValidation readerAdapterWithValidation; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004C1")]
	private XmlNameTable nameTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004C2")]
	private SchemaInfo schemaInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004C3")]
	private XmlCharType xmlCharType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004C4")]
	private string systemId; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40004C5")]
	private string publicId; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40004C6")]
	private bool normalize; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x40004C7")]
	private bool validate; //Field offset: 0x49
	[FieldOffset(Offset = "0x4A")]
	[Token(Token = "0x40004C8")]
	private bool supportNamespaces; //Field offset: 0x4A
	[FieldOffset(Offset = "0x4B")]
	[Token(Token = "0x40004C9")]
	private bool v1Compat; //Field offset: 0x4B
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40004CA")]
	private Char[] chars; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40004CB")]
	private int charsUsed; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40004CC")]
	private int curPos; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40004CD")]
	private ScanningFunction scanningFunction; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40004CE")]
	private ScanningFunction nextScaningFunction; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40004CF")]
	private ScanningFunction savedScanningFunction; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40004D0")]
	private bool whitespaceSeen; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40004D1")]
	private int tokenStartPos; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40004D2")]
	private int colonPos; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40004D3")]
	private StringBuilder internalSubsetValueSb; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40004D4")]
	private int externalEntitiesDepth; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40004D5")]
	private int currentEntityId; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40004D6")]
	private bool freeFloatingDtd; //Field offset: 0x88
	[FieldOffset(Offset = "0x89")]
	[Token(Token = "0x40004D7")]
	private bool hasFreeFloatingInternalSubset; //Field offset: 0x89
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40004D8")]
	private StringBuilder stringBuilder; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40004D9")]
	private int condSectionDepth; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40004DA")]
	private LineInfo literalLineInfo; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40004DB")]
	private char literalQuoteChar; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40004DC")]
	private string documentBaseUri; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40004DD")]
	private string externalDtdBaseUri; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40004DE")]
	private Dictionary<String, UndeclaredNotation> undeclaredNotations; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40004DF")]
	private Int32[] condSectionEntityIds; //Field offset: 0xC0

	[Token(Token = "0x170002C5")]
	private string BaseUriStr
	{
		[Address(RVA = "0x16454A8", Offset = "0x16454A8", Length = "0x118")]
		[Token(Token = "0x6000A52")]
		private get { } //Length: 280
	}

	[Token(Token = "0x170002BE")]
	private bool IgnoreEntityReferences
	{
		[Address(RVA = "0x16451F8", Offset = "0x16451F8", Length = "0x10")]
		[Token(Token = "0x60009FD")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170002C3")]
	private int LineNo
	{
		[Address(RVA = "0x164838C", Offset = "0x164838C", Length = "0xA4")]
		[Token(Token = "0x6000A50")]
		private get { } //Length: 164
	}

	[Token(Token = "0x170002C4")]
	private int LinePos
	{
		[Address(RVA = "0x1648430", Offset = "0x1648430", Length = "0xB0")]
		[Token(Token = "0x6000A51")]
		private get { } //Length: 176
	}

	[Token(Token = "0x170002C2")]
	private bool Normalize
	{
		[Address(RVA = "0x1645300", Offset = "0x1645300", Length = "0x8")]
		[Token(Token = "0x6000A01")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170002BD")]
	private bool ParsingInternalSubset
	{
		[Address(RVA = "0x16451E8", Offset = "0x16451E8", Length = "0x10")]
		[Token(Token = "0x60009FC")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170002C0")]
	private bool ParsingTopLevelMarkup
	{
		[Address(RVA = "0x16452C8", Offset = "0x16452C8", Length = "0x30")]
		[Token(Token = "0x60009FF")]
		private get { } //Length: 48
	}

	[Token(Token = "0x170002BF")]
	private bool SaveInternalSubsetValue
	{
		[Address(RVA = "0x1645208", Offset = "0x1645208", Length = "0xC0")]
		[Token(Token = "0x60009FE")]
		private get { } //Length: 192
	}

	[Token(Token = "0x170002C1")]
	private bool SupportNamespaces
	{
		[Address(RVA = "0x16452F8", Offset = "0x16452F8", Length = "0x8")]
		[Token(Token = "0x6000A00")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1644634", Offset = "0x1644634", Length = "0x60")]
	[Token(Token = "0x60009F6")]
	private DtdParser() { }

	[Address(RVA = "0x1648EAC", Offset = "0x1648EAC", Length = "0x15C")]
	[Token(Token = "0x6000A11")]
	private void AddUndeclaredNotation(string notationName) { }

	[Address(RVA = "0x1644694", Offset = "0x1644694", Length = "0x50")]
	[Token(Token = "0x60009F7")]
	internal static IDtdParser Create() { }

	[Address(RVA = "0x164CF44", Offset = "0x164CF44", Length = "0xE4")]
	[Token(Token = "0x6000A3D")]
	private bool EatPublicKeyword() { }

	[Address(RVA = "0x164D028", Offset = "0x164D028", Length = "0xE4")]
	[Token(Token = "0x6000A3E")]
	private bool EatSystemKeyword() { }

	[Address(RVA = "0x16454A8", Offset = "0x16454A8", Length = "0x118")]
	[Token(Token = "0x6000A52")]
	private string get_BaseUriStr() { }

	[Address(RVA = "0x16451F8", Offset = "0x16451F8", Length = "0x10")]
	[Token(Token = "0x60009FD")]
	private bool get_IgnoreEntityReferences() { }

	[Address(RVA = "0x164838C", Offset = "0x164838C", Length = "0xA4")]
	[Token(Token = "0x6000A50")]
	private int get_LineNo() { }

	[Address(RVA = "0x1648430", Offset = "0x1648430", Length = "0xB0")]
	[Token(Token = "0x6000A51")]
	private int get_LinePos() { }

	[Address(RVA = "0x1645300", Offset = "0x1645300", Length = "0x8")]
	[Token(Token = "0x6000A01")]
	private bool get_Normalize() { }

	[Address(RVA = "0x16451E8", Offset = "0x16451E8", Length = "0x10")]
	[Token(Token = "0x60009FC")]
	private bool get_ParsingInternalSubset() { }

	[Address(RVA = "0x16452C8", Offset = "0x16452C8", Length = "0x30")]
	[Token(Token = "0x60009FF")]
	private bool get_ParsingTopLevelMarkup() { }

	[Address(RVA = "0x1645208", Offset = "0x1645208", Length = "0xC0")]
	[Token(Token = "0x60009FE")]
	private bool get_SaveInternalSubsetValue() { }

	[Address(RVA = "0x16452F8", Offset = "0x16452F8", Length = "0x8")]
	[Token(Token = "0x6000A00")]
	private bool get_SupportNamespaces() { }

	[Address(RVA = "0x1646148", Offset = "0x1646148", Length = "0x170")]
	[Token(Token = "0x6000A3F")]
	private XmlQualifiedName GetNameQualified(bool canHavePrefix) { }

	[Address(RVA = "0x1648E8C", Offset = "0x1648E8C", Length = "0x20")]
	[Token(Token = "0x6000A40")]
	private string GetNameString() { }

	[Address(RVA = "0x1649008", Offset = "0x1649008", Length = "0x20")]
	[Token(Token = "0x6000A41")]
	private string GetNmtokenString() { }

	[Address(RVA = "0x1645880", Offset = "0x1645880", Length = "0x868")]
	[Token(Token = "0x6000A16")]
	private Token GetToken(bool needWhiteSpace) { }

	[Address(RVA = "0x1649088", Offset = "0x1649088", Length = "0x5C")]
	[Token(Token = "0x6000A42")]
	private string GetValue() { }

	[Address(RVA = "0x1649028", Offset = "0x1649028", Length = "0x60")]
	[Token(Token = "0x6000A43")]
	private string GetValueWithStrippedSpaces() { }

	[Address(RVA = "0x164CC2C", Offset = "0x164CC2C", Length = "0x1A4")]
	[Token(Token = "0x6000A4A")]
	private bool HandleEntityEnd(bool inLiteral) { }

	[Address(RVA = "0x1649CB0", Offset = "0x1649CB0", Length = "0x50")]
	[Token(Token = "0x6000A48")]
	private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute) { }

	[Address(RVA = "0x164E460", Offset = "0x164E460", Length = "0x2B4")]
	[Token(Token = "0x6000A49")]
	private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute) { }

	[Address(RVA = "0x16446E4", Offset = "0x16446E4", Length = "0x3CC")]
	[Token(Token = "0x60009F8")]
	private void Initialize(IDtdParserAdapter readerAdapter) { }

	[Address(RVA = "0x1644AB0", Offset = "0x1644AB0", Length = "0x3C8")]
	[Token(Token = "0x60009F9")]
	private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	[Address(RVA = "0x1648DC0", Offset = "0x1648DC0", Length = "0xC")]
	[Token(Token = "0x6000A4F")]
	private bool IsAttributeValueType(Token token) { }

	[Address(RVA = "0x1645704", Offset = "0x1645704", Length = "0x17C")]
	[Token(Token = "0x6000A45")]
	private void LoadParsingBuffer() { }

	[Address(RVA = "0x16460E8", Offset = "0x16460E8", Length = "0x60")]
	[Token(Token = "0x6000A53")]
	private void OnUnexpectedError() { }

	[Address(RVA = "0x1644F24", Offset = "0x1644F24", Length = "0x2A0")]
	[Token(Token = "0x6000A02")]
	private void Parse(bool saveInternalSubset) { }

	[Address(RVA = "0x1646D08", Offset = "0x1646D08", Length = "0x560")]
	[Token(Token = "0x6000A08")]
	private void ParseAttlistDecl() { }

	[Address(RVA = "0x1648C20", Offset = "0x1648C20", Length = "0x1A0")]
	[Token(Token = "0x6000A0A")]
	private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors) { }

	[Address(RVA = "0x16486AC", Offset = "0x16486AC", Length = "0x574")]
	[Token(Token = "0x6000A09")]
	private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors) { }

	[Address(RVA = "0x1647B6C", Offset = "0x1647B6C", Length = "0x24C")]
	[Token(Token = "0x6000A12")]
	private void ParseComment() { }

	[Address(RVA = "0x1647F34", Offset = "0x1647F34", Length = "0x230")]
	[Token(Token = "0x6000A14")]
	private void ParseCondSection() { }

	[Address(RVA = "0x1647268", Offset = "0x1647268", Length = "0x39C")]
	[Token(Token = "0x6000A0B")]
	private void ParseElementDecl() { }

	[Address(RVA = "0x16490E4", Offset = "0x16490E4", Length = "0x284")]
	[Token(Token = "0x6000A0E")]
	private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId) { }

	[Address(RVA = "0x1649368", Offset = "0x1649368", Length = "0x378")]
	[Token(Token = "0x6000A0C")]
	private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId) { }

	[Address(RVA = "0x1647604", Offset = "0x1647604", Length = "0x370")]
	[Token(Token = "0x6000A0F")]
	private void ParseEntityDecl() { }

	[Address(RVA = "0x16462B8", Offset = "0x16462B8", Length = "0x4E0")]
	[Token(Token = "0x6000A15")]
	private void ParseExternalId(Token idTokenType, Token declType, out string publicId, out string systemId) { }

	[Address(RVA = "0x16467A4", Offset = "0x16467A4", Length = "0x1A4")]
	[Token(Token = "0x6000A06")]
	private void ParseExternalSubset() { }

	[Address(RVA = "0x1645308", Offset = "0x1645308", Length = "0x54")]
	[Token(Token = "0x6000A04")]
	private void ParseFreeFloatingDtd() { }

	[Address(RVA = "0x16496E0", Offset = "0x16496E0", Length = "0x70")]
	[Token(Token = "0x6000A0D")]
	private void ParseHowMany(ParticleContentValidator pcv) { }

	[Address(RVA = "0x164535C", Offset = "0x164535C", Length = "0x14C")]
	[Token(Token = "0x6000A03")]
	private void ParseInDocumentDtd(bool saveInternalSubset) { }

	[Address(RVA = "0x16467A0", Offset = "0x16467A0", Length = "0x4")]
	[Token(Token = "0x6000A05")]
	private void ParseInternalSubset() { }

	[Address(RVA = "0x1647974", Offset = "0x1647974", Length = "0x1F8")]
	[Token(Token = "0x6000A10")]
	private void ParseNotationDecl() { }

	[Address(RVA = "0x1647DB8", Offset = "0x1647DB8", Length = "0x164")]
	[Token(Token = "0x6000A13")]
	private void ParsePI() { }

	[Address(RVA = "0x1646948", Offset = "0x1646948", Length = "0x3C0")]
	[Token(Token = "0x6000A07")]
	private void ParseSubset() { }

	[Address(RVA = "0x1649D00", Offset = "0x1649D00", Length = "0xB4")]
	[Token(Token = "0x6000A5C")]
	private string ParseUnexpectedToken(int startPos) { }

	[Address(RVA = "0x164CB68", Offset = "0x164CB68", Length = "0xC4")]
	[Token(Token = "0x6000A44")]
	private int ReadData() { }

	[Address(RVA = "0x164E204", Offset = "0x164E204", Length = "0x44")]
	[Token(Token = "0x6000A3B")]
	private bool ReadDataInName() { }

	[Address(RVA = "0x1646798", Offset = "0x1646798", Length = "0x8")]
	[Token(Token = "0x6000A46")]
	private void SaveParsingBuffer() { }

	[Address(RVA = "0x1648238", Offset = "0x1648238", Length = "0x14C")]
	[Token(Token = "0x6000A47")]
	private void SaveParsingBuffer(int internalSubsetValueEndPos) { }

	[Address(RVA = "0x164AEBC", Offset = "0x164AEBC", Length = "0xC4")]
	[Token(Token = "0x6000A25")]
	private Token ScanAttlist1() { }

	[Address(RVA = "0x164AF80", Offset = "0x164AF80", Length = "0x6E4")]
	[Token(Token = "0x6000A26")]
	private Token ScanAttlist2() { }

	[Address(RVA = "0x164B664", Offset = "0x164B664", Length = "0xA0")]
	[Token(Token = "0x6000A27")]
	private Token ScanAttlist3() { }

	[Address(RVA = "0x164B704", Offset = "0x164B704", Length = "0xD0")]
	[Token(Token = "0x6000A28")]
	private Token ScanAttlist4() { }

	[Address(RVA = "0x164B7D4", Offset = "0x164B7D4", Length = "0xD0")]
	[Token(Token = "0x6000A29")]
	private Token ScanAttlist5() { }

	[Address(RVA = "0x164B8A4", Offset = "0x164B8A4", Length = "0x3C0")]
	[Token(Token = "0x6000A2A")]
	private Token ScanAttlist6() { }

	[Address(RVA = "0x164BC64", Offset = "0x164BC64", Length = "0xBC")]
	[Token(Token = "0x6000A2B")]
	private Token ScanAttlist7() { }

	[Address(RVA = "0x164CAD4", Offset = "0x164CAD4", Length = "0x94")]
	[Token(Token = "0x6000A1D")]
	private Token ScanClosingTag() { }

	[Address(RVA = "0x164C314", Offset = "0x164C314", Length = "0x2CC")]
	[Token(Token = "0x6000A35")]
	private Token ScanCondSection1() { }

	[Address(RVA = "0x164C5E0", Offset = "0x164C5E0", Length = "0x98")]
	[Token(Token = "0x6000A36")]
	private Token ScanCondSection2() { }

	[Address(RVA = "0x164C678", Offset = "0x164C678", Length = "0x45C")]
	[Token(Token = "0x6000A37")]
	private Token ScanCondSection3() { }

	[Address(RVA = "0x164A560", Offset = "0x164A560", Length = "0x164")]
	[Token(Token = "0x6000A1B")]
	private Token ScanDoctype1() { }

	[Address(RVA = "0x164A6C4", Offset = "0x164A6C4", Length = "0xB8")]
	[Token(Token = "0x6000A1C")]
	private Token ScanDoctype2() { }

	[Address(RVA = "0x164A77C", Offset = "0x164A77C", Length = "0x1F4")]
	[Token(Token = "0x6000A1E")]
	private Token ScanElement1() { }

	[Address(RVA = "0x164A970", Offset = "0x164A970", Length = "0x1C4")]
	[Token(Token = "0x6000A1F")]
	private Token ScanElement2() { }

	[Address(RVA = "0x164AB34", Offset = "0x164AB34", Length = "0x80")]
	[Token(Token = "0x6000A20")]
	private Token ScanElement3() { }

	[Address(RVA = "0x164ABB4", Offset = "0x164ABB4", Length = "0xE0")]
	[Token(Token = "0x6000A21")]
	private Token ScanElement4() { }

	[Address(RVA = "0x164AC94", Offset = "0x164AC94", Length = "0xF8")]
	[Token(Token = "0x6000A22")]
	private Token ScanElement5() { }

	[Address(RVA = "0x164AD8C", Offset = "0x164AD8C", Length = "0xD0")]
	[Token(Token = "0x6000A23")]
	private Token ScanElement6() { }

	[Address(RVA = "0x164AE5C", Offset = "0x164AE5C", Length = "0x60")]
	[Token(Token = "0x6000A24")]
	private Token ScanElement7() { }

	[Address(RVA = "0x164C02C", Offset = "0x164C02C", Length = "0x74")]
	[Token(Token = "0x6000A30")]
	private Token ScanEntity1() { }

	[Address(RVA = "0x164C0A0", Offset = "0x164C0A0", Length = "0x170")]
	[Token(Token = "0x6000A31")]
	private Token ScanEntity2() { }

	[Address(RVA = "0x164C210", Offset = "0x164C210", Length = "0x104")]
	[Token(Token = "0x6000A32")]
	private Token ScanEntity3() { }

	[Address(RVA = "0x164DBF4", Offset = "0x164DBF4", Length = "0x160")]
	[Token(Token = "0x6000A2D")]
	private XmlQualifiedName ScanEntityName() { }

	[Address(RVA = "0x164D10C", Offset = "0x164D10C", Length = "0xAE8")]
	[Token(Token = "0x6000A2C")]
	private Token ScanLiteral(LiteralType literalType) { }

	[Address(RVA = "0x164CDD0", Offset = "0x164CDD0", Length = "0x8")]
	[Token(Token = "0x6000A38")]
	private void ScanName() { }

	[Address(RVA = "0x1649DB4", Offset = "0x1649DB4", Length = "0x24")]
	[Token(Token = "0x6000A18")]
	private Token ScanNameExpected() { }

	[Address(RVA = "0x164CDE0", Offset = "0x164CDE0", Length = "0x164")]
	[Token(Token = "0x6000A3C")]
	private void ScanNmtoken() { }

	[Address(RVA = "0x1649DFC", Offset = "0x1649DFC", Length = "0x20")]
	[Token(Token = "0x6000A1A")]
	private Token ScanNmtokenExpected() { }

	[Address(RVA = "0x164BD20", Offset = "0x164BD20", Length = "0x13C")]
	[Token(Token = "0x6000A2E")]
	private Token ScanNotation1() { }

	[Address(RVA = "0x164BF10", Offset = "0x164BF10", Length = "0xB4")]
	[Token(Token = "0x6000A33")]
	private Token ScanPublicId1() { }

	[Address(RVA = "0x164BFC4", Offset = "0x164BFC4", Length = "0x68")]
	[Token(Token = "0x6000A34")]
	private Token ScanPublicId2() { }

	[Address(RVA = "0x164DF7C", Offset = "0x164DF7C", Length = "0x288")]
	[Token(Token = "0x6000A3A")]
	private void ScanQName(bool isQName) { }

	[Address(RVA = "0x164CDD8", Offset = "0x164CDD8", Length = "0x8")]
	[Token(Token = "0x6000A39")]
	private void ScanQName() { }

	[Address(RVA = "0x1649DD8", Offset = "0x1649DD8", Length = "0x24")]
	[Token(Token = "0x6000A19")]
	private Token ScanQNameExpected() { }

	[Address(RVA = "0x1649E1C", Offset = "0x1649E1C", Length = "0x744")]
	[Token(Token = "0x6000A17")]
	private Token ScanSubsetContent() { }

	[Address(RVA = "0x164BE5C", Offset = "0x164BE5C", Length = "0xB4")]
	[Token(Token = "0x6000A2F")]
	private Token ScanSystemId() { }

	[Address(RVA = "0x1648DCC", Offset = "0x1648DCC", Length = "0xC0")]
	[Token(Token = "0x6000A4D")]
	private void SendValidationEvent(XmlSeverityType severity, string code, string arg) { }

	[Address(RVA = "0x1648164", Offset = "0x1648164", Length = "0xD4")]
	[Token(Token = "0x6000A4C")]
	private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg) { }

	[Address(RVA = "0x16455C0", Offset = "0x16455C0", Length = "0x144")]
	[Token(Token = "0x6000A4E")]
	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e) { }

	[Address(RVA = "0x164E248", Offset = "0x164E248", Length = "0x218")]
	[Token(Token = "0x6000A5D")]
	internal static string StripSpaces(string value) { }

	[Address(RVA = "0x16451C4", Offset = "0x16451C4", Length = "0x24")]
	[Token(Token = "0x60009FB")]
	private override IDtdInfo System.Xml.IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	[Address(RVA = "0x1644EF4", Offset = "0x1644EF4", Length = "0x30")]
	[Token(Token = "0x60009FA")]
	private override IDtdInfo System.Xml.IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset) { }

	[Address(RVA = "0x1647F1C", Offset = "0x1647F1C", Length = "0x18")]
	[Token(Token = "0x6000A54")]
	private void Throw(int curPos, string res) { }

	[Address(RVA = "0x1649750", Offset = "0x1649750", Length = "0x1E4")]
	[Token(Token = "0x6000A55")]
	private void Throw(int curPos, string res, string arg) { }

	[Address(RVA = "0x1649A4C", Offset = "0x1649A4C", Length = "0x1E4")]
	[Token(Token = "0x6000A56")]
	private void Throw(int curPos, string res, String[] args) { }

	[Address(RVA = "0x16484E0", Offset = "0x16484E0", Length = "0x1CC")]
	[Token(Token = "0x6000A57")]
	private void Throw(string res, string arg, int lineNo, int linePos) { }

	[Address(RVA = "0x1644E78", Offset = "0x1644E78", Length = "0x7C")]
	[Token(Token = "0x6000A58")]
	private void ThrowInvalidChar(int pos, string data, int invCharPos) { }

	[Address(RVA = "0x1649C30", Offset = "0x1649C30", Length = "0x80")]
	[Token(Token = "0x6000A59")]
	private void ThrowInvalidChar(Char[] data, int length, int invCharPos) { }

	[Address(RVA = "0x1648384", Offset = "0x1648384", Length = "0x8")]
	[Token(Token = "0x6000A5A")]
	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	[Address(RVA = "0x1649934", Offset = "0x1649934", Length = "0x118")]
	[Token(Token = "0x6000A5B")]
	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	[Address(RVA = "0x164DD54", Offset = "0x164DD54", Length = "0x228")]
	[Token(Token = "0x6000A4B")]
	private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute) { }

}

