namespace System.Xml.Schema;

[Token(Token = "0x20001BA")]
internal abstract class FacetsChecker
{
	[Token(Token = "0x20001BB")]
	private struct FacetsCompiler
	{
		[Token(Token = "0x20001BC")]
		private struct Map
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000861")]
			internal char match; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000862")]
			internal string replacement; //Field offset: 0x8

			[Address(RVA = "0x16AEDFC", Offset = "0x16AEDFC", Length = "0xC")]
			[Token(Token = "0x6001145")]
			internal Map(char m, string r) { }

		}

		[Token(Token = "0x4000860")]
		private static readonly Map[] c_map; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000855")]
		private DatatypeImplementation datatype; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000856")]
		private RestrictionFacets derivedRestriction; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000857")]
		private RestrictionFlags baseFlags; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000858")]
		private RestrictionFlags baseFixedFlags; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000859")]
		private RestrictionFlags validRestrictionFlags; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400085A")]
		private XmlSchemaDatatype nonNegativeInt; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400085B")]
		private XmlSchemaDatatype builtInType; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400085C")]
		private XmlTypeCode builtInEnum; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400085D")]
		private bool firstPattern; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400085E")]
		private StringBuilder regStr; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400085F")]
		private XmlSchemaPatternFacet pattern_facet; //Field offset: 0x40

		[Address(RVA = "0x16AEC48", Offset = "0x16AEC48", Length = "0x1B4")]
		[Token(Token = "0x6001144")]
		private static FacetsCompiler() { }

		[Address(RVA = "0x16AB7A8", Offset = "0x16AB7A8", Length = "0x208")]
		[Token(Token = "0x600112D")]
		public FacetsCompiler(DatatypeImplementation baseDatatype, RestrictionFacets restriction) { }

		[Address(RVA = "0x16ADF24", Offset = "0x16ADF24", Length = "0x70")]
		[Token(Token = "0x6001141")]
		private void CheckDupFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode) { }

		[Address(RVA = "0x16ADEA4", Offset = "0x16ADEA4", Length = "0x80")]
		[Token(Token = "0x6001140")]
		private void CheckProhibitedFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode) { }

		[Address(RVA = "0x16AE140", Offset = "0x16AE140", Length = "0x498")]
		[Token(Token = "0x600113B")]
		private void CheckValue(object value, XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AC498", Offset = "0x16AC498", Length = "0x150")]
		[Token(Token = "0x6001132")]
		internal void CompileEnumerationFacet(XmlSchemaFacet facet, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable) { }

		[Address(RVA = "0x16AD994", Offset = "0x16AD994", Length = "0x3DC")]
		[Token(Token = "0x600113C")]
		internal void CompileFacetCombinations() { }

		[Address(RVA = "0x16AD378", Offset = "0x16AD378", Length = "0x2B4")]
		[Token(Token = "0x6001139")]
		internal void CompileFractionDigitsFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AB9B0", Offset = "0x16AB9B0", Length = "0x354")]
		[Token(Token = "0x600112E")]
		internal void CompileLengthFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16ACEA4", Offset = "0x16ACEA4", Length = "0x1C4")]
		[Token(Token = "0x6001135")]
		internal void CompileMaxExclusiveFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16ACCE0", Offset = "0x16ACCE0", Length = "0x1C4")]
		[Token(Token = "0x6001134")]
		internal void CompileMaxInclusiveFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AC01C", Offset = "0x16AC01C", Length = "0x318")]
		[Token(Token = "0x6001130")]
		internal void CompileMaxLengthFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16ACB1C", Offset = "0x16ACB1C", Length = "0x1C4")]
		[Token(Token = "0x6001137")]
		internal void CompileMinExclusiveFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AC958", Offset = "0x16AC958", Length = "0x1C4")]
		[Token(Token = "0x6001136")]
		internal void CompileMinInclusiveFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16ABD04", Offset = "0x16ABD04", Length = "0x318")]
		[Token(Token = "0x600112F")]
		internal void CompileMinLengthFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AC334", Offset = "0x16AC334", Length = "0x164")]
		[Token(Token = "0x6001131")]
		internal void CompilePatternFacet(XmlSchemaPatternFacet facet) { }

		[Address(RVA = "0x16AD068", Offset = "0x16AD068", Length = "0x310")]
		[Token(Token = "0x6001138")]
		internal void CompileTotalDigitsFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AC5E8", Offset = "0x16AC5E8", Length = "0x370")]
		[Token(Token = "0x6001133")]
		internal void CompileWhitespaceFacet(XmlSchemaFacet facet) { }

		[Address(RVA = "0x16AE834", Offset = "0x16AE834", Length = "0x3DC")]
		[Token(Token = "0x600113D")]
		private void CopyFacetsFromBaseType() { }

		[Address(RVA = "0x16AD62C", Offset = "0x16AD62C", Length = "0x368")]
		[Token(Token = "0x600113A")]
		internal void FinishFacetCompile() { }

		[Address(RVA = "0x16ADF94", Offset = "0x16ADF94", Length = "0x144")]
		[Token(Token = "0x600113E")]
		private object ParseFacetValue(XmlSchemaDatatype datatype, XmlSchemaFacet facet, string code, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable) { }

		[Address(RVA = "0x16AE5D8", Offset = "0x16AE5D8", Length = "0x25C")]
		[Token(Token = "0x600113F")]
		private static string Preprocess(string pattern) { }

		[Address(RVA = "0x16AEC10", Offset = "0x16AEC10", Length = "0x38")]
		[Token(Token = "0x6001143")]
		private void SetFlag(RestrictionFlags flag) { }

		[Address(RVA = "0x16AE0D8", Offset = "0x16AE0D8", Length = "0x68")]
		[Token(Token = "0x6001142")]
		private void SetFlag(XmlSchemaFacet facet, RestrictionFlags flag) { }

	}


	[Address(RVA = "0x16ADE9C", Offset = "0x16ADE9C", Length = "0x8")]
	[Token(Token = "0x600112C")]
	protected FacetsChecker() { }

	[Address(RVA = "0x16AB054", Offset = "0x16AB054", Length = "0x44")]
	[Token(Token = "0x600111A")]
	internal override Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB180", Offset = "0x16AB180", Length = "0x150")]
	[Token(Token = "0x6001128")]
	internal Exception CheckPatternFacets(RestrictionFacets restriction, string value) { }

	[Address(RVA = "0x16AB2D8", Offset = "0x16AB2D8", Length = "0x8")]
	[Token(Token = "0x600111C")]
	internal override Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB328", Offset = "0x16AB328", Length = "0x8")]
	[Token(Token = "0x6001126")]
	internal override Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB320", Offset = "0x16AB320", Length = "0x8")]
	[Token(Token = "0x6001125")]
	internal override Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB2D0", Offset = "0x16AB2D0", Length = "0x8")]
	[Token(Token = "0x600111B")]
	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB308", Offset = "0x16AB308", Length = "0x8")]
	[Token(Token = "0x6001122")]
	internal override Exception CheckValueFacets(float value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB318", Offset = "0x16AB318", Length = "0x8")]
	[Token(Token = "0x6001124")]
	internal override Exception CheckValueFacets(Byte[] value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB2F8", Offset = "0x16AB2F8", Length = "0x8")]
	[Token(Token = "0x6001120")]
	internal override Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB2F0", Offset = "0x16AB2F0", Length = "0x8")]
	[Token(Token = "0x600111F")]
	internal override Exception CheckValueFacets(short value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB2E8", Offset = "0x16AB2E8", Length = "0x8")]
	[Token(Token = "0x600111E")]
	internal override Exception CheckValueFacets(int value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB2E0", Offset = "0x16AB2E0", Length = "0x8")]
	[Token(Token = "0x600111D")]
	internal override Exception CheckValueFacets(long value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB300", Offset = "0x16AB300", Length = "0x8")]
	[Token(Token = "0x6001121")]
	internal override Exception CheckValueFacets(double value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB310", Offset = "0x16AB310", Length = "0x8")]
	[Token(Token = "0x6001123")]
	internal override Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB098", Offset = "0x16AB098", Length = "0xE8")]
	[Token(Token = "0x6001127")]
	internal void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16AB338", Offset = "0x16AB338", Length = "0x470")]
	[Token(Token = "0x600112A")]
	internal override RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable) { }

	[Address(RVA = "0x16AB330", Offset = "0x16AB330", Length = "0x8")]
	[Token(Token = "0x6001129")]
	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x16ADD70", Offset = "0x16ADD70", Length = "0x12C")]
	[Token(Token = "0x600112B")]
	internal static decimal Power(int x, int y) { }

}

