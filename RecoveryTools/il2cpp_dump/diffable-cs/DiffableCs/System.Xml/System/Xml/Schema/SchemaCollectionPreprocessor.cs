namespace System.Xml.Schema;

[Token(Token = "0x20001D6")]
internal sealed class SchemaCollectionPreprocessor : BaseProcessor
{
	[Token(Token = "0x20001D7")]
	private enum Compositor
	{
		Root = 0,
		Include = 1,
		Import = 2,
	}

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008CE")]
	private XmlSchema schema; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008CF")]
	private string targetNamespace; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008D0")]
	private bool buildinIncluded; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40008D1")]
	private XmlSchemaForm elementFormDefault; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008D2")]
	private XmlSchemaForm attributeFormDefault; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40008D3")]
	private XmlSchemaDerivationMethod blockDefault; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008D4")]
	private XmlSchemaDerivationMethod finalDefault; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008D5")]
	private Hashtable schemaLocations; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008D6")]
	private Hashtable referenceNamespaces; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40008D7")]
	private string Xmlns; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40008D8")]
	private XmlResolver xmlResolver; //Field offset: 0x80

	[Token(Token = "0x170004ED")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x15888EC", Offset = "0x15888EC", Length = "0x8")]
		[Token(Token = "0x6001260")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15855F8", Offset = "0x15855F8", Length = "0x8")]
	[Token(Token = "0x600125D")]
	public SchemaCollectionPreprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	[Address(RVA = "0x1588AB4", Offset = "0x1588AB4", Length = "0x1F8")]
	[Token(Token = "0x6001262")]
	private void BuildRefNamespaces(XmlSchema schema) { }

	[Address(RVA = "0x158B5A8", Offset = "0x158B5A8", Length = "0x168")]
	[Token(Token = "0x6001267")]
	private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x158B710", Offset = "0x158B710", Length = "0x320")]
	[Token(Token = "0x6001269")]
	private void CheckRefinedComplexType(XmlSchemaComplexType ctype) { }

	[Address(RVA = "0x158B510", Offset = "0x158B510", Length = "0x98")]
	[Token(Token = "0x6001266")]
	private void CheckRefinedGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x158BA30", Offset = "0x158BA30", Length = "0x10C")]
	[Token(Token = "0x6001268")]
	private void CheckRefinedSimpleType(XmlSchemaSimpleType stype) { }

	[Address(RVA = "0x1585820", Offset = "0x1585820", Length = "0x218")]
	[Token(Token = "0x600125F")]
	private void Cleanup(XmlSchema schema) { }

	[Address(RVA = "0x158BB3C", Offset = "0x158BB3C", Length = "0x2E0")]
	[Token(Token = "0x6001265")]
	private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name) { }

	[Address(RVA = "0x1585600", Offset = "0x1585600", Length = "0x220")]
	[Token(Token = "0x600125E")]
	public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals, XmlSchemaCollection xsc) { }

	[Address(RVA = "0x15889A0", Offset = "0x15889A0", Length = "0x114")]
	[Token(Token = "0x600127E")]
	private Stream GetSchemaEntity(Uri ruri) { }

	[Address(RVA = "0x1585A38", Offset = "0x1585A38", Length = "0x968")]
	[Token(Token = "0x6001261")]
	private void LoadExternals(XmlSchema schema, XmlSchemaCollection xsc) { }

	[Address(RVA = "0x15865FC", Offset = "0x15865FC", Length = "0x22F0")]
	[Token(Token = "0x6001263")]
	private void Preprocess(XmlSchema schema, string targetNamespace, Compositor compositor) { }

	[Address(RVA = "0x1588CC0", Offset = "0x1588CC0", Length = "0xD4")]
	[Token(Token = "0x600127C")]
	private void PreprocessAnnotation(XmlSchemaObject schemaObject) { }

	[Address(RVA = "0x1589DEC", Offset = "0x1589DEC", Length = "0x164")]
	[Token(Token = "0x600126A")]
	private void PreprocessAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x158C0B8", Offset = "0x158C0B8", Length = "0x238")]
	[Token(Token = "0x600126C")]
	private void PreprocessAttributeContent(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1589F50", Offset = "0x1589F50", Length = "0xF4")]
	[Token(Token = "0x600126D")]
	private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x158C61C", Offset = "0x158C61C", Length = "0x30C")]
	[Token(Token = "0x6001277")]
	private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent) { }

	[Address(RVA = "0x158A044", Offset = "0x158A044", Length = "0x86C")]
	[Token(Token = "0x6001273")]
	private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local) { }

	[Address(RVA = "0x158AE68", Offset = "0x158AE68", Length = "0x248")]
	[Token(Token = "0x600126E")]
	private void PreprocessElement(XmlSchemaElement element) { }

	[Address(RVA = "0x158C928", Offset = "0x158C928", Length = "0x348")]
	[Token(Token = "0x6001270")]
	private void PreprocessElementContent(XmlSchemaElement element) { }

	[Address(RVA = "0x158B0B0", Offset = "0x158B0B0", Length = "0x1C0")]
	[Token(Token = "0x6001274")]
	private void PreprocessGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x158CFD8", Offset = "0x158CFD8", Length = "0x340")]
	[Token(Token = "0x6001271")]
	private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint) { }

	[Address(RVA = "0x158C2F0", Offset = "0x158C2F0", Length = "0x1A4")]
	[Token(Token = "0x600126B")]
	private void PreprocessLocalAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x158CC70", Offset = "0x158CC70", Length = "0x368")]
	[Token(Token = "0x600126F")]
	private void PreprocessLocalElement(XmlSchemaElement element) { }

	[Address(RVA = "0x158B270", Offset = "0x158B270", Length = "0x2A0")]
	[Token(Token = "0x6001275")]
	private void PreprocessNotation(XmlSchemaNotation notation) { }

	[Address(RVA = "0x158D318", Offset = "0x158D318", Length = "0x8FC")]
	[Token(Token = "0x6001276")]
	private void PreprocessParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x1588D94", Offset = "0x1588D94", Length = "0x1058")]
	[Token(Token = "0x6001264")]
	private void PreprocessRedefine(XmlSchemaRedefine redefine) { }

	[Address(RVA = "0x158A8B0", Offset = "0x158A8B0", Length = "0x5B8")]
	[Token(Token = "0x6001272")]
	private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local) { }

	[Address(RVA = "0x15888F4", Offset = "0x15888F4", Length = "0xAC")]
	[Token(Token = "0x600127D")]
	private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location) { }

	[Address(RVA = "0x15888EC", Offset = "0x15888EC", Length = "0x8")]
	[Token(Token = "0x6001260")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x1588CAC", Offset = "0x1588CAC", Length = "0x14")]
	[Token(Token = "0x600127B")]
	private void SetParent(XmlSchemaObject child, XmlSchemaObject parent) { }

	[Address(RVA = "0x15863A0", Offset = "0x15863A0", Length = "0x25C")]
	[Token(Token = "0x6001278")]
	private void ValidateIdAttribute(XmlSchemaObject xso) { }

	[Address(RVA = "0x158BE1C", Offset = "0x158BE1C", Length = "0x29C")]
	[Token(Token = "0x6001279")]
	private void ValidateNameAttribute(XmlSchemaObject xso) { }

	[Address(RVA = "0x158C494", Offset = "0x158C494", Length = "0x188")]
	[Token(Token = "0x600127A")]
	private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value) { }

}

