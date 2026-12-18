namespace System.Xml.Schema;

[Token(Token = "0x20001E2")]
internal sealed class Compiler : BaseProcessor
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A30")]
	private string restrictionErrorMsg; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A31")]
	private XmlSchemaObjectTable attributes; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A32")]
	private XmlSchemaObjectTable attributeGroups; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A33")]
	private XmlSchemaObjectTable elements; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A34")]
	private XmlSchemaObjectTable schemaTypes; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A35")]
	private XmlSchemaObjectTable groups; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A36")]
	private XmlSchemaObjectTable notations; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A37")]
	private XmlSchemaObjectTable examplars; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A38")]
	private XmlSchemaObjectTable identityConstraints; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A39")]
	private Stack complexTypeStack; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A3A")]
	private Hashtable schemasToCompile; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A3B")]
	private Hashtable importedSchemas; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000A3C")]
	private XmlSchema schemaForSchema; //Field offset: 0xA0

	[Address(RVA = "0x15950F0", Offset = "0x15950F0", Length = "0x1B8")]
	[Token(Token = "0x6001312")]
	public Compiler(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchema schemaForSchema, XmlSchemaCompilationSettings compilationSettings) { }

	[Address(RVA = "0x15A7C04", Offset = "0x15A7C04", Length = "0x520")]
	[Token(Token = "0x6001354")]
	private bool BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle) { }

	[Address(RVA = "0x15A6E88", Offset = "0x15A6E88", Length = "0x7F0")]
	[Token(Token = "0x6001346")]
	private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out decimal minOccurs, out decimal maxOccurs) { }

	[Address(RVA = "0x15A4278", Offset = "0x15A4278", Length = "0x284")]
	[Token(Token = "0x6001334")]
	private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root) { }

	[Address(RVA = "0x15A44FC", Offset = "0x15A44FC", Length = "0x4DC")]
	[Token(Token = "0x6001335")]
	private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root) { }

	[Address(RVA = "0x15A4E74", Offset = "0x15A4E74", Length = "0x208")]
	[Token(Token = "0x6001332")]
	private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element) { }

	[Address(RVA = "0x15A3D4C", Offset = "0x15A3D4C", Length = "0x52C")]
	[Token(Token = "0x6001333")]
	private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root) { }

	[Address(RVA = "0x159F09C", Offset = "0x159F09C", Length = "0x22C")]
	[Token(Token = "0x6001331")]
	private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root) { }

	[Address(RVA = "0x15A3114", Offset = "0x15A3114", Length = "0x244")]
	[Token(Token = "0x6001337")]
	private XmlSchemaParticle CannonicalizePointlessRoot(XmlSchemaParticle particle) { }

	[Address(RVA = "0x15A49D8", Offset = "0x15A49D8", Length = "0x49C")]
	[Token(Token = "0x6001336")]
	private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root) { }

	[Address(RVA = "0x159F528", Offset = "0x159F528", Length = "0x900")]
	[Token(Token = "0x600134B")]
	private void CheckAtrributeGroupRestriction(XmlSchemaAttributeGroup baseAttributeGroup, XmlSchemaAttributeGroup derivedAttributeGroup) { }

	[Address(RVA = "0x159F450", Offset = "0x159F450", Length = "0xD8")]
	[Token(Token = "0x600132F")]
	private void CheckParticleDerivation(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	[Address(RVA = "0x159E1D4", Offset = "0x159E1D4", Length = "0x5B8")]
	[Token(Token = "0x600132E")]
	private void CheckParticleDerivation(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x15A0294", Offset = "0x15A0294", Length = "0x118")]
	[Token(Token = "0x6001328")]
	private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType) { }

	[Address(RVA = "0x1599624", Offset = "0x1599624", Length = "0x28")]
	[Token(Token = "0x6001319")]
	private void CleanupAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1599688", Offset = "0x1599688", Length = "0x54")]
	[Token(Token = "0x600131A")]
	private void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x159E8B4", Offset = "0x159E8B4", Length = "0xD8")]
	[Token(Token = "0x600131E")]
	private void CleanupAttributes(XmlSchemaObjectCollection attributes) { }

	[Address(RVA = "0x15996DC", Offset = "0x15996DC", Length = "0x434")]
	[Token(Token = "0x600131B")]
	private void CleanupComplexType(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x15994A4", Offset = "0x15994A4", Length = "0x180")]
	[Token(Token = "0x600131D")]
	private void CleanupElement(XmlSchemaElement element) { }

	[Address(RVA = "0x159964C", Offset = "0x159964C", Length = "0x3C")]
	[Token(Token = "0x600131F")]
	private void CleanupGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x159E98C", Offset = "0x159E98C", Length = "0x1A4")]
	[Token(Token = "0x6001320")]
	private void CleanupParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x1599B10", Offset = "0x1599B10", Length = "0xB4")]
	[Token(Token = "0x600131C")]
	private void CleanupSimpleType(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x159531C", Offset = "0x159531C", Length = "0x1D88")]
	[Token(Token = "0x6001318")]
	internal bool Compile() { }

	[Address(RVA = "0x15A7874", Offset = "0x15A7874", Length = "0x94")]
	[Token(Token = "0x600134E")]
	private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	[Address(RVA = "0x15A7908", Offset = "0x15A7908", Length = "0x94")]
	[Token(Token = "0x600134D")]
	private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	[Address(RVA = "0x159C904", Offset = "0x159C904", Length = "0x910")]
	[Token(Token = "0x600134F")]
	private void CompileAttribute(XmlSchemaAttribute xa) { }

	[Address(RVA = "0x1599EDC", Offset = "0x1599EDC", Length = "0x8E0")]
	[Token(Token = "0x6001349")]
	private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x159FF00", Offset = "0x159FF00", Length = "0x394")]
	[Token(Token = "0x6001327")]
	private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x15A2618", Offset = "0x15A2618", Length = "0x8FC")]
	[Token(Token = "0x6001353")]
	private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x15A09C4", Offset = "0x15A09C4", Length = "0x380")]
	[Token(Token = "0x600132C")]
	private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension) { }

	[Address(RVA = "0x15A0D44", Offset = "0x15A0D44", Length = "0x2BC")]
	[Token(Token = "0x600132D")]
	private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction) { }

	[Address(RVA = "0x159A7BC", Offset = "0x159A7BC", Length = "0xAF8")]
	[Token(Token = "0x6001329")]
	private void CompileComplexType(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x159D88C", Offset = "0x159D88C", Length = "0x14C")]
	[Token(Token = "0x6001357")]
	private void CompileComplexTypeElements(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x15A2448", Offset = "0x15A2448", Length = "0x160")]
	[Token(Token = "0x6001330")]
	private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x159BB54", Offset = "0x159BB54", Length = "0xDB0")]
	[Token(Token = "0x6001352")]
	private void CompileElement(XmlSchemaElement xe) { }

	[Address(RVA = "0x1599E14", Offset = "0x1599E14", Length = "0xC8")]
	[Token(Token = "0x6001325")]
	private void CompileGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x159D214", Offset = "0x159D214", Length = "0x678")]
	[Token(Token = "0x6001351")]
	private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi) { }

	[Address(RVA = "0x15A1000", Offset = "0x15A1000", Length = "0x1448")]
	[Token(Token = "0x600134A")]
	private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy) { }

	[Address(RVA = "0x159F2C8", Offset = "0x159F2C8", Length = "0x188")]
	[Token(Token = "0x6001356")]
	private void CompileParticleElements(XmlSchemaParticle particle) { }

	[Address(RVA = "0x15A8124", Offset = "0x15A8124", Length = "0x25C")]
	[Token(Token = "0x6001355")]
	private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle) { }

	[Address(RVA = "0x15A03AC", Offset = "0x15A03AC", Length = "0x238")]
	[Token(Token = "0x600132A")]
	private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension) { }

	[Address(RVA = "0x15A05E4", Offset = "0x15A05E4", Length = "0x3E0")]
	[Token(Token = "0x600132B")]
	private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction) { }

	[Address(RVA = "0x159B2B4", Offset = "0x159B2B4", Length = "0x8A0")]
	[Token(Token = "0x6001326")]
	private void CompileSimpleType(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x159EB30", Offset = "0x159EB30", Length = "0x56C")]
	[Token(Token = "0x6001322")]
	private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup) { }

	[Address(RVA = "0x15A507C", Offset = "0x15A507C", Length = "0x5C")]
	[Token(Token = "0x600135B")]
	private void CopyPosition(XmlSchemaAnnotated to, XmlSchemaAnnotated from, bool copyParent) { }

	[Address(RVA = "0x15952A8", Offset = "0x15952A8", Length = "0x74")]
	[Token(Token = "0x6001313")]
	public bool Execute(XmlSchemaSet schemaSet, SchemaInfo schemaCompiledInfo) { }

	[Address(RVA = "0x15A2F14", Offset = "0x15A2F14", Length = "0x158")]
	[Token(Token = "0x600135A")]
	private XmlSchemaType GetAnySchemaType(XmlQualifiedName name) { }

	[Address(RVA = "0x15A306C", Offset = "0x15A306C", Length = "0xA8")]
	[Token(Token = "0x6001359")]
	private XmlSchemaComplexType GetComplexType(XmlQualifiedName name) { }

	[Address(RVA = "0x15A7760", Offset = "0x15A7760", Length = "0xF4")]
	[Token(Token = "0x6001344")]
	private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection) { }

	[Address(RVA = "0x15A25A8", Offset = "0x15A25A8", Length = "0x70")]
	[Token(Token = "0x6001348")]
	private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle) { }

	[Address(RVA = "0x159FE28", Offset = "0x159FE28", Length = "0xD8")]
	[Token(Token = "0x6001358")]
	private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name) { }

	[Address(RVA = "0x1599D0C", Offset = "0x1599D0C", Length = "0x108")]
	[Token(Token = "0x6001317")]
	internal void ImportAllCompiledSchemas(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x15A552C", Offset = "0x15A552C", Length = "0xF8")]
	[Token(Token = "0x600133B")]
	private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x15A6810", Offset = "0x15A6810", Length = "0x180")]
	[Token(Token = "0x600133E")]
	private bool IsChoiceFromChoiceSubstGroup(XmlSchemaChoice derivedChoice, XmlSchemaChoice baseChoice) { }

	[Address(RVA = "0x15A539C", Offset = "0x15A539C", Length = "0x190")]
	[Token(Token = "0x600133A")]
	private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x15A519C", Offset = "0x15A519C", Length = "0x200")]
	[Token(Token = "0x6001339")]
	private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement) { }

	[Address(RVA = "0x15A5A2C", Offset = "0x15A5A2C", Length = "0x804")]
	[Token(Token = "0x600133D")]
	private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase) { }

	[Address(RVA = "0x15A6D30", Offset = "0x15A6D30", Length = "0x158")]
	[Token(Token = "0x600135C")]
	private bool IsFixedEqual(SchemaDeclBase baseDecl, SchemaDeclBase derivedDecl) { }

	[Address(RVA = "0x15A5624", Offset = "0x15A5624", Length = "0x408")]
	[Token(Token = "0x600133C")]
	private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x15A6230", Offset = "0x15A6230", Length = "0x2DC")]
	[Token(Token = "0x600133F")]
	private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	[Address(RVA = "0x15A50D8", Offset = "0x15A50D8", Length = "0xC4")]
	[Token(Token = "0x6001345")]
	private bool IsParticleEmptiable(XmlSchemaParticle particle) { }

	[Address(RVA = "0x15A799C", Offset = "0x15A799C", Length = "0xDC")]
	[Token(Token = "0x600134C")]
	private bool IsProcessContentsRestricted(XmlSchemaComplexType baseType, XmlSchemaAnyAttribute derivedAttributeWildcard, XmlSchemaAnyAttribute baseAttributeWildcard) { }

	[Address(RVA = "0x15A650C", Offset = "0x15A650C", Length = "0x304")]
	[Token(Token = "0x6001340")]
	private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll) { }

	[Address(RVA = "0x15A6990", Offset = "0x15A6990", Length = "0x35C")]
	[Token(Token = "0x6001341")]
	private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice) { }

	[Address(RVA = "0x15A7678", Offset = "0x15A7678", Length = "0xE8")]
	[Token(Token = "0x6001343")]
	private bool IsValidOccurrenceRangeRestriction(decimal minOccurs, decimal maxOccurs, decimal baseMinOccurs, decimal baseMaxOccurs) { }

	[Address(RVA = "0x15A6CEC", Offset = "0x15A6CEC", Length = "0x44")]
	[Token(Token = "0x6001342")]
	private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	[Address(RVA = "0x15A3358", Offset = "0x15A3358", Length = "0x9F4")]
	[Token(Token = "0x6001338")]
	private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	[Address(RVA = "0x15970A4", Offset = "0x15970A4", Length = "0xF54")]
	[Token(Token = "0x6001316")]
	private void Output(SchemaInfo schemaInfo) { }

	[Address(RVA = "0x1597FF8", Offset = "0x1597FF8", Length = "0x14AC")]
	[Token(Token = "0x6001314")]
	internal void Prepare(XmlSchema schema, bool cleanup) { }

	[Address(RVA = "0x159D9D8", Offset = "0x159D9D8", Length = "0x7FC")]
	[Token(Token = "0x6001321")]
	private void ProcessSubstitutionGroups() { }

	[Address(RVA = "0x15A7854", Offset = "0x15A7854", Length = "0x20")]
	[Token(Token = "0x6001347")]
	private void PushComplexType(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x159E83C", Offset = "0x159E83C", Length = "0x78")]
	[Token(Token = "0x6001324")]
	private void RecursivelyCheckRedefinedAttributeGroups(XmlSchemaAttributeGroup attributeGroup, XmlSchemaAttributeGroup baseAttributeGroup) { }

	[Address(RVA = "0x159E78C", Offset = "0x159E78C", Length = "0xB0")]
	[Token(Token = "0x6001323")]
	private void RecursivelyCheckRedefinedGroups(XmlSchemaGroup redefinedGroup, XmlSchemaGroup baseGroup) { }

	[Address(RVA = "0x15A7A78", Offset = "0x15A7A78", Length = "0x18C")]
	[Token(Token = "0x6001350")]
	private void SetDefaultFixed(XmlSchemaAttribute xa, SchemaAttDef decl) { }

	[Address(RVA = "0x1599BC4", Offset = "0x1599BC4", Length = "0x148")]
	[Token(Token = "0x6001315")]
	private void UpdateSForSSimpleTypes() { }

}

