namespace System.Xml.Schema;

[Token(Token = "0x20001C8")]
public sealed class XmlSchemaInference
{
	[Token(Token = "0x20001C9")]
	internal enum InferenceOption
	{
		Restricted = 0,
		Relaxed = 1,
	}

	[Token(Token = "0x4000867")]
	internal static XmlQualifiedName ST_boolean; //Field offset: 0x0
	[Token(Token = "0x4000868")]
	internal static XmlQualifiedName ST_byte; //Field offset: 0x8
	[Token(Token = "0x4000869")]
	internal static XmlQualifiedName ST_unsignedByte; //Field offset: 0x10
	[Token(Token = "0x400086A")]
	internal static XmlQualifiedName ST_short; //Field offset: 0x18
	[Token(Token = "0x400086B")]
	internal static XmlQualifiedName ST_unsignedShort; //Field offset: 0x20
	[Token(Token = "0x400086C")]
	internal static XmlQualifiedName ST_int; //Field offset: 0x28
	[Token(Token = "0x400086D")]
	internal static XmlQualifiedName ST_unsignedInt; //Field offset: 0x30
	[Token(Token = "0x400086E")]
	internal static XmlQualifiedName ST_long; //Field offset: 0x38
	[Token(Token = "0x400086F")]
	internal static XmlQualifiedName ST_unsignedLong; //Field offset: 0x40
	[Token(Token = "0x4000870")]
	internal static XmlQualifiedName ST_integer; //Field offset: 0x48
	[Token(Token = "0x4000871")]
	internal static XmlQualifiedName ST_decimal; //Field offset: 0x50
	[Token(Token = "0x4000872")]
	internal static XmlQualifiedName ST_float; //Field offset: 0x58
	[Token(Token = "0x4000873")]
	internal static XmlQualifiedName ST_double; //Field offset: 0x60
	[Token(Token = "0x4000874")]
	internal static XmlQualifiedName ST_duration; //Field offset: 0x68
	[Token(Token = "0x4000875")]
	internal static XmlQualifiedName ST_dateTime; //Field offset: 0x70
	[Token(Token = "0x4000876")]
	internal static XmlQualifiedName ST_time; //Field offset: 0x78
	[Token(Token = "0x4000877")]
	internal static XmlQualifiedName ST_date; //Field offset: 0x80
	[Token(Token = "0x4000878")]
	internal static XmlQualifiedName ST_gYearMonth; //Field offset: 0x88
	[Token(Token = "0x4000879")]
	internal static XmlQualifiedName ST_string; //Field offset: 0x90
	[Token(Token = "0x400087A")]
	internal static XmlQualifiedName ST_anySimpleType; //Field offset: 0x98
	[Token(Token = "0x400087B")]
	internal static XmlQualifiedName[] SimpleTypes; //Field offset: 0xA0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400087C")]
	private XmlSchema rootSchema; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400087D")]
	private XmlSchemaSet schemaSet; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400087E")]
	private XmlReader xtr; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400087F")]
	private NameTable nametable; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000880")]
	private string TargetNamespace; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000881")]
	private XmlNamespaceManager NamespaceManager; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000882")]
	private ArrayList schemaList; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000883")]
	private InferenceOption occurrence; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000884")]
	private InferenceOption typeInference; //Field offset: 0x4C

	[Token(Token = "0x170004CC")]
	public InferenceOption Occurrence
	{
		[Address(RVA = "0x155EF44", Offset = "0x155EF44", Length = "0x8")]
		[Token(Token = "0x6001181")]
		 get { } //Length: 8
		[Address(RVA = "0x155EF3C", Offset = "0x155EF3C", Length = "0x8")]
		[Token(Token = "0x6001180")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170004CD")]
	public InferenceOption TypeInference
	{
		[Address(RVA = "0x155EF4C", Offset = "0x155EF4C", Length = "0x8")]
		[Token(Token = "0x6001182")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1567DCC", Offset = "0x1567DCC", Length = "0x954")]
	[Token(Token = "0x600119D")]
	private static XmlSchemaInference() { }

	[Address(RVA = "0x155EF54", Offset = "0x155EF54", Length = "0x110")]
	[Token(Token = "0x6001183")]
	public XmlSchemaInference() { }

	[Address(RVA = "0x156141C", Offset = "0x156141C", Length = "0x7D0")]
	[Token(Token = "0x6001186")]
	private XmlSchemaAttribute AddAttribute(string localName, string prefix, string childURI, string attrValue, bool bCreatingNewType, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, XmlSchemaObjectTable compiledAttributes) { }

	[Address(RVA = "0x155FA70", Offset = "0x155FA70", Length = "0x5C8")]
	[Token(Token = "0x6001188")]
	private XmlSchemaElement AddElement(string localName, string prefix, string childURI, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, int positionWithinCollection) { }

	[Address(RVA = "0x15648F4", Offset = "0x15648F4", Length = "0x138")]
	[Token(Token = "0x600118A")]
	private XmlSchemaSimpleContentExtension CheckSimpleContentExtension(XmlSchemaComplexType ct) { }

	[Address(RVA = "0x1566358", Offset = "0x1566358", Length = "0x1BC")]
	[Token(Token = "0x600119A")]
	private XmlSchemaElement CreateNewElementforChoice(XmlSchemaElement copyElement) { }

	[Address(RVA = "0x1563C60", Offset = "0x1563C60", Length = "0x90")]
	[Token(Token = "0x6001187")]
	private XmlSchema CreateXmlSchema(string targetNS) { }

	[Address(RVA = "0x1567CB8", Offset = "0x1567CB8", Length = "0x114")]
	[Token(Token = "0x6001199")]
	internal static int DateTime(string s, bool bDate, bool bTime) { }

	[Address(RVA = "0x1561F88", Offset = "0x1561F88", Length = "0x354")]
	[Token(Token = "0x6001190")]
	internal XmlSchemaAttribute FindAttribute(ICollection attributes, string attrName) { }

	[Address(RVA = "0x1561BEC", Offset = "0x1561BEC", Length = "0x39C")]
	[Token(Token = "0x6001193")]
	internal XmlSchemaAttribute FindAttributeRef(ICollection attributes, string attributeName, string nsURI) { }

	[Address(RVA = "0x15660C8", Offset = "0x15660C8", Length = "0x130")]
	[Token(Token = "0x6001192")]
	internal XmlSchemaElement FindElement(XmlSchemaObjectCollection elements, string elementName) { }

	[Address(RVA = "0x15661F8", Offset = "0x15661F8", Length = "0x160")]
	[Token(Token = "0x6001194")]
	internal XmlSchemaElement FindElementRef(XmlSchemaObjectCollection elements, string elementName, string nsURI) { }

	[Address(RVA = "0x1563CF0", Offset = "0x1563CF0", Length = "0x350")]
	[Token(Token = "0x6001191")]
	internal XmlSchemaElement FindGlobalElement(string namespaceURI, string localName, out XmlSchema parentSchema) { }

	[Address(RVA = "0x1564E80", Offset = "0x1564E80", Length = "0x1080")]
	[Token(Token = "0x600118C")]
	internal XmlSchemaElement FindMatchingElement(bool bCreatingNewType, XmlReader xtr, XmlSchemaComplexType ct, ref int lastUsedSeqItem, ref bool bParticleChanged, XmlSchema parentSchema, bool setMaxoccurs) { }

	[Address(RVA = "0x155EF44", Offset = "0x155EF44", Length = "0x8")]
	[Token(Token = "0x6001181")]
	public InferenceOption get_Occurrence() { }

	[Address(RVA = "0x1564040", Offset = "0x1564040", Length = "0x138")]
	[Token(Token = "0x600118B")]
	private XmlSchemaType GetEffectiveSchemaType(XmlSchemaElement elem, bool bCreatingNewType) { }

	[Address(RVA = "0x156348C", Offset = "0x156348C", Length = "0x7D4")]
	[Token(Token = "0x600119B")]
	private static int GetSchemaType(XmlQualifiedName qname) { }

	[Address(RVA = "0x1560038", Offset = "0x1560038", Length = "0x13E4")]
	[Token(Token = "0x6001189")]
	internal void InferElement(XmlSchemaElement xse, bool bCreatingNewType, XmlSchema parentSchema) { }

	[Address(RVA = "0x155F064", Offset = "0x155F064", Length = "0x74")]
	[Token(Token = "0x6001184")]
	public XmlSchemaSet InferSchema(XmlReader instanceDocument) { }

	[Address(RVA = "0x155F0D8", Offset = "0x155F0D8", Length = "0x964")]
	[Token(Token = "0x6001185")]
	internal XmlSchemaSet InferSchema1(XmlReader instanceDocument, XmlSchemaSet schemas) { }

	[Address(RVA = "0x15666DC", Offset = "0x15666DC", Length = "0x15DC")]
	[Token(Token = "0x6001198")]
	internal static int InferSimpleType(string s, ref bool bNeedsRangeCheck) { }

	[Address(RVA = "0x1564864", Offset = "0x1564864", Length = "0x90")]
	[Token(Token = "0x6001195")]
	internal void MakeExistingAttributesOptional(XmlSchemaComplexType ct, XmlSchemaObjectCollection attributesInInstance) { }

	[Address(RVA = "0x1564DE4", Offset = "0x1564DE4", Length = "0x9C")]
	[Token(Token = "0x600118E")]
	private void MoveAttributes(XmlSchemaSimpleContentExtension scExtension, XmlSchemaComplexType ct) { }

	[Address(RVA = "0x1564A2C", Offset = "0x1564A2C", Length = "0x3B8")]
	[Token(Token = "0x600118F")]
	private void MoveAttributes(XmlSchemaComplexType ct, XmlSchemaSimpleContentExtension simpleContentExtension, bool bCreatingNewType) { }

	[Address(RVA = "0x1564178", Offset = "0x1564178", Length = "0x6EC")]
	[Token(Token = "0x600118D")]
	internal void ProcessAttributes(ref XmlSchemaElement xse, XmlSchemaType effectiveSchemaType, bool bCreatingNewType, XmlSchema parentSchema) { }

	[Address(RVA = "0x15622DC", Offset = "0x15622DC", Length = "0x11B0")]
	[Token(Token = "0x6001197")]
	internal XmlQualifiedName RefineSimpleType(string s, ref int iTypeFlags) { }

	[Address(RVA = "0x155EF3C", Offset = "0x155EF3C", Length = "0x8")]
	[Token(Token = "0x6001180")]
	public void set_Occurrence(InferenceOption value) { }

	[Address(RVA = "0x155EF4C", Offset = "0x155EF4C", Length = "0x8")]
	[Token(Token = "0x6001182")]
	public void set_TypeInference(InferenceOption value) { }

	[Address(RVA = "0x1565F00", Offset = "0x1565F00", Length = "0x1C8")]
	[Token(Token = "0x600119C")]
	internal void SetMinMaxOccurs(XmlSchemaElement el, bool setMaxOccurs) { }

	[Address(RVA = "0x15665B8", Offset = "0x15665B8", Length = "0x124")]
	[Token(Token = "0x6001196")]
	private void SwitchUseToOptional(XmlSchemaObjectCollection attributes, XmlSchemaObjectCollection attributesInInstance) { }

}

