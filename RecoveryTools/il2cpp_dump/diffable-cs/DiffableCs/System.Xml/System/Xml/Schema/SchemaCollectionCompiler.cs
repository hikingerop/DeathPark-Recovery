namespace System.Xml.Schema;

[Token(Token = "0x20001D5")]
internal sealed class SchemaCollectionCompiler : BaseProcessor
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008CA")]
	private bool compileContentModel; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008CB")]
	private XmlSchemaObjectTable examplars; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008CC")]
	private Stack complexTypeStack; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008CD")]
	private XmlSchema schema; //Field offset: 0x58

	[Address(RVA = "0x1574F4C", Offset = "0x1574F4C", Length = "0xB0")]
	[Token(Token = "0x600121C")]
	public SchemaCollectionCompiler(XmlNameTable nameTable, ValidationEventHandler eventHandler) { }

	[Address(RVA = "0x1584E60", Offset = "0x1584E60", Length = "0x53C")]
	[Token(Token = "0x6001257")]
	private void BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle) { }

	[Address(RVA = "0x1583F40", Offset = "0x1583F40", Length = "0x818")]
	[Token(Token = "0x600124C")]
	private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out decimal minOccurs, out decimal maxOccurs) { }

	[Address(RVA = "0x1584934", Offset = "0x1584934", Length = "0x3E4")]
	[Token(Token = "0x6001247")]
	private void CalculateSequenceRange(XmlSchemaSequence sequence, out decimal minOccurs, out decimal maxOccurs) { }

	[Address(RVA = "0x158213C", Offset = "0x158213C", Length = "0x490")]
	[Token(Token = "0x600123B")]
	private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root, bool substitution) { }

	[Address(RVA = "0x15825CC", Offset = "0x15825CC", Length = "0x4E4")]
	[Token(Token = "0x600123C")]
	private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root, bool substitution) { }

	[Address(RVA = "0x1581A88", Offset = "0x1581A88", Length = "0x154")]
	[Token(Token = "0x6001239")]
	private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element, bool substitution) { }

	[Address(RVA = "0x1581BDC", Offset = "0x1581BDC", Length = "0x560")]
	[Token(Token = "0x600123A")]
	private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root, bool substitution) { }

	[Address(RVA = "0x157DF6C", Offset = "0x157DF6C", Length = "0x25C")]
	[Token(Token = "0x6001238")]
	private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root, bool substitution) { }

	[Address(RVA = "0x1582AB0", Offset = "0x1582AB0", Length = "0x484")]
	[Token(Token = "0x600123D")]
	private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root, bool substitution) { }

	[Address(RVA = "0x157DA50", Offset = "0x157DA50", Length = "0x12C")]
	[Token(Token = "0x6001236")]
	private void CheckParticleDerivation(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x157DB7C", Offset = "0x157DB7C", Length = "0x1C8")]
	[Token(Token = "0x600122C")]
	private void CheckSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup) { }

	[Address(RVA = "0x157E6A8", Offset = "0x157E6A8", Length = "0x118")]
	[Token(Token = "0x6001230")]
	private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType) { }

	[Address(RVA = "0x15754A4", Offset = "0x15754A4", Length = "0xDD0")]
	[Token(Token = "0x600121F")]
	private void Cleanup() { }

	[Address(RVA = "0x1579454", Offset = "0x1579454", Length = "0x610")]
	[Token(Token = "0x6001220")]
	internal static void Cleanup(XmlSchema schema) { }

	[Address(RVA = "0x1579424", Offset = "0x1579424", Length = "0x30")]
	[Token(Token = "0x6001223")]
	private static void CleanupAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1578F30", Offset = "0x1578F30", Length = "0x3C")]
	[Token(Token = "0x6001224")]
	private static void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x157DD44", Offset = "0x157DD44", Length = "0xC4")]
	[Token(Token = "0x6001228")]
	private static void CleanupAttributes(XmlSchemaObjectCollection attributes) { }

	[Address(RVA = "0x1578F6C", Offset = "0x1578F6C", Length = "0x32C")]
	[Token(Token = "0x6001225")]
	private static void CleanupComplexType(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x15792B0", Offset = "0x15792B0", Length = "0x174")]
	[Token(Token = "0x6001227")]
	private static void CleanupElement(XmlSchemaElement element) { }

	[Address(RVA = "0x1578F0C", Offset = "0x1578F0C", Length = "0x24")]
	[Token(Token = "0x6001229")]
	private static void CleanupGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x157DE08", Offset = "0x157DE08", Length = "0x164")]
	[Token(Token = "0x600122A")]
	private static void CleanupParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x1579298", Offset = "0x1579298", Length = "0x18")]
	[Token(Token = "0x6001226")]
	private static void CleanupSimpleType(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x1576274", Offset = "0x1576274", Length = "0x1DC4")]
	[Token(Token = "0x6001221")]
	private void Compile() { }

	[Address(RVA = "0x1584D38", Offset = "0x1584D38", Length = "0x94")]
	[Token(Token = "0x6001252")]
	private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	[Address(RVA = "0x1584DCC", Offset = "0x1584DCC", Length = "0x94")]
	[Token(Token = "0x6001251")]
	private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	[Address(RVA = "0x157C86C", Offset = "0x157C86C", Length = "0xA88")]
	[Token(Token = "0x6001253")]
	private void CompileAttribute(XmlSchemaAttribute xa) { }

	[Address(RVA = "0x1579FB0", Offset = "0x1579FB0", Length = "0x740")]
	[Token(Token = "0x600124F")]
	private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x157E314", Offset = "0x157E314", Length = "0x394")]
	[Token(Token = "0x600122F")]
	private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x157D97C", Offset = "0x157D97C", Length = "0xD4")]
	[Token(Token = "0x6001259")]
	private void CompileCompexTypeElements(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x1580A1C", Offset = "0x1580A1C", Length = "0x8C0")]
	[Token(Token = "0x6001256")]
	private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x157EDD8", Offset = "0x157EDD8", Length = "0x3C8")]
	[Token(Token = "0x6001234")]
	private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension) { }

	[Address(RVA = "0x157F1A0", Offset = "0x157F1A0", Length = "0x2D8")]
	[Token(Token = "0x6001235")]
	private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction) { }

	[Address(RVA = "0x157A6F0", Offset = "0x157A6F0", Length = "0xC64")]
	[Token(Token = "0x6001231")]
	private void CompileComplexType(XmlSchemaComplexType complexType) { }

	[Address(RVA = "0x1580844", Offset = "0x1580844", Length = "0x168")]
	[Token(Token = "0x6001237")]
	private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle, bool substitution) { }

	[Address(RVA = "0x157BBBC", Offset = "0x157BBBC", Length = "0xCB0")]
	[Token(Token = "0x6001255")]
	private void CompileElement(XmlSchemaElement xe) { }

	[Address(RVA = "0x1579EE4", Offset = "0x1579EE4", Length = "0xCC")]
	[Token(Token = "0x600122D")]
	private void CompileGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x157D2F4", Offset = "0x157D2F4", Length = "0x688")]
	[Token(Token = "0x6001254")]
	private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi) { }

	[Address(RVA = "0x157F478", Offset = "0x157F478", Length = "0x13CC")]
	[Token(Token = "0x6001250")]
	private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy) { }

	[Address(RVA = "0x158539C", Offset = "0x158539C", Length = "0x25C")]
	[Token(Token = "0x6001258")]
	private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle) { }

	[Address(RVA = "0x157E7C0", Offset = "0x157E7C0", Length = "0x238")]
	[Token(Token = "0x6001232")]
	private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension) { }

	[Address(RVA = "0x157E9F8", Offset = "0x157E9F8", Length = "0x3E0")]
	[Token(Token = "0x6001233")]
	private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction) { }

	[Address(RVA = "0x157B354", Offset = "0x157B354", Length = "0x868")]
	[Token(Token = "0x600122E")]
	private void CompileSimpleType(XmlSchemaSimpleType simpleType) { }

	[Address(RVA = "0x1579A64", Offset = "0x1579A64", Length = "0x480")]
	[Token(Token = "0x600122B")]
	private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroupV1Compat substitutionGroup) { }

	[Address(RVA = "0x1574FFC", Offset = "0x1574FFC", Length = "0x68")]
	[Token(Token = "0x600121D")]
	public bool Execute(XmlSchema schema, SchemaInfo schemaInfo, bool compileContentModel) { }

	[Address(RVA = "0x15812DC", Offset = "0x15812DC", Length = "0x164")]
	[Token(Token = "0x600125C")]
	private XmlSchemaType GetAnySchemaType(XmlQualifiedName name) { }

	[Address(RVA = "0x1581440", Offset = "0x1581440", Length = "0xB4")]
	[Token(Token = "0x600125B")]
	private XmlSchemaComplexType GetComplexType(XmlQualifiedName name) { }

	[Address(RVA = "0x1584840", Offset = "0x1584840", Length = "0xF4")]
	[Token(Token = "0x600124A")]
	private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection) { }

	[Address(RVA = "0x15809AC", Offset = "0x15809AC", Length = "0x70")]
	[Token(Token = "0x600124E")]
	private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle) { }

	[Address(RVA = "0x157E1C8", Offset = "0x157E1C8", Length = "0x14C")]
	[Token(Token = "0x600125A")]
	private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name) { }

	[Address(RVA = "0x1583168", Offset = "0x1583168", Length = "0x4C")]
	[Token(Token = "0x6001241")]
	private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x158310C", Offset = "0x158310C", Length = "0x5C")]
	[Token(Token = "0x6001240")]
	private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x1582FF8", Offset = "0x1582FF8", Length = "0x114")]
	[Token(Token = "0x600123F")]
	private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement) { }

	[Address(RVA = "0x15833D4", Offset = "0x15833D4", Length = "0x398")]
	[Token(Token = "0x6001243")]
	private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	[Address(RVA = "0x15831B4", Offset = "0x15831B4", Length = "0x220")]
	[Token(Token = "0x6001242")]
	private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny) { }

	[Address(RVA = "0x158376C", Offset = "0x158376C", Length = "0x274")]
	[Token(Token = "0x6001244")]
	private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	[Address(RVA = "0x1582F34", Offset = "0x1582F34", Length = "0xC4")]
	[Token(Token = "0x600124B")]
	private bool IsParticleEmptiable(XmlSchemaParticle particle) { }

	[Address(RVA = "0x15839E0", Offset = "0x15839E0", Length = "0x304")]
	[Token(Token = "0x6001245")]
	private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll) { }

	[Address(RVA = "0x1583CE4", Offset = "0x1583CE4", Length = "0x218")]
	[Token(Token = "0x6001246")]
	private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice) { }

	[Address(RVA = "0x1584758", Offset = "0x1584758", Length = "0xE8")]
	[Token(Token = "0x6001249")]
	private bool IsValidOccurrenceRangeRestriction(decimal minOccurs, decimal maxOccurs, decimal baseMinOccurs, decimal baseMaxOccurs) { }

	[Address(RVA = "0x1583EFC", Offset = "0x1583EFC", Length = "0x44")]
	[Token(Token = "0x6001248")]
	private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	[Address(RVA = "0x15814F4", Offset = "0x15814F4", Length = "0x594")]
	[Token(Token = "0x600123E")]
	private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	[Address(RVA = "0x1578038", Offset = "0x1578038", Length = "0xED4")]
	[Token(Token = "0x6001222")]
	private void Output(SchemaInfo schemaInfo) { }

	[Address(RVA = "0x1575064", Offset = "0x1575064", Length = "0x440")]
	[Token(Token = "0x600121E")]
	private void Prepare() { }

	[Address(RVA = "0x1584D18", Offset = "0x1584D18", Length = "0x20")]
	[Token(Token = "0x600124D")]
	private void PushComplexType(XmlSchemaComplexType complexType) { }

}

