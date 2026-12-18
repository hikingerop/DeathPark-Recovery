namespace System.Xml.Schema;

[Token(Token = "0x2000209")]
public class XmlSchemaComplexType : XmlSchemaType
{
	[Token(Token = "0x4000B2D")]
	private static XmlSchemaComplexType anyTypeLax; //Field offset: 0x0
	[Token(Token = "0x4000B2E")]
	private static XmlSchemaComplexType anyTypeSkip; //Field offset: 0x8
	[Token(Token = "0x4000B2F")]
	private static XmlSchemaComplexType untypedAnyType; //Field offset: 0x10
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000B23")]
	private XmlSchemaDerivationMethod block; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000B24")]
	private XmlSchemaContentModel contentModel; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B25")]
	private XmlSchemaParticle particle; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000B26")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B27")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000B28")]
	private XmlSchemaParticle contentTypeParticle; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000B29")]
	private XmlSchemaDerivationMethod blockResolved; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000B2A")]
	private XmlSchemaObjectTable localElements; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000B2B")]
	private XmlSchemaObjectTable attributeUses; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000B2C")]
	private XmlSchemaAnyAttribute attributeWildcard; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000B30")]
	private byte pvFlags; //Field offset: 0xE0

	[Token(Token = "0x170005B1")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15B7D8C", Offset = "0x15B7D8C", Length = "0x8")]
		[Token(Token = "0x60014E6")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7D94", Offset = "0x15B7D94", Length = "0x8")]
		[Token(Token = "0x60014E7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005A8")]
	[XmlIgnore]
	internal static XmlSchemaComplexType AnyType
	{
		[Address(RVA = "0x15B7BF0", Offset = "0x15B7BF0", Length = "0x58")]
		[Token(Token = "0x60014D8")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170005AA")]
	internal static ContentValidator AnyTypeContentValidator
	{
		[Address(RVA = "0x15B7B80", Offset = "0x15B7B80", Length = "0x70")]
		[Token(Token = "0x60014DA")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x170005B0")]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15B7D28", Offset = "0x15B7D28", Length = "0x64")]
		[Token(Token = "0x60014E5")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170005B5")]
	[XmlIgnore]
	public XmlSchemaObjectTable AttributeUses
	{
		[Address(RVA = "0x15B7DB4", Offset = "0x15B7DB4", Length = "0x64")]
		[Token(Token = "0x60014EB")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170005B6")]
	[XmlIgnore]
	public XmlSchemaAnyAttribute AttributeWildcard
	{
		[Address(RVA = "0x15B7E18", Offset = "0x15B7E18", Length = "0x8")]
		[Token(Token = "0x60014EC")]
		 get { } //Length: 8
	}

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x170005AC")]
	[XmlAttribute("block")]
	public XmlSchemaDerivationMethod Block
	{
		[Address(RVA = "0x15B7CCC", Offset = "0x15B7CCC", Length = "0x8")]
		[Token(Token = "0x60014DD")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7CD4", Offset = "0x15B7CD4", Length = "0x8")]
		[Token(Token = "0x60014DE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005B4")]
	[XmlIgnore]
	public XmlSchemaDerivationMethod BlockResolved
	{
		[Address(RVA = "0x15B7DAC", Offset = "0x15B7DAC", Length = "0x8")]
		[Token(Token = "0x60014EA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005AE")]
	[XmlElement("complexContent", typeof(XmlSchemaComplexContent))]
	[XmlElement("simpleContent", typeof(XmlSchemaSimpleContent))]
	public XmlSchemaContentModel ContentModel
	{
		[Address(RVA = "0x15B7D08", Offset = "0x15B7D08", Length = "0x8")]
		[Token(Token = "0x60014E1")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7D10", Offset = "0x15B7D10", Length = "0x8")]
		[Token(Token = "0x60014E2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005B2")]
	[XmlIgnore]
	public XmlSchemaContentType ContentType
	{
		[Address(RVA = "0x15B7D9C", Offset = "0x15B7D9C", Length = "0x8")]
		[Token(Token = "0x60014E8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005B3")]
	[XmlIgnore]
	public XmlSchemaParticle ContentTypeParticle
	{
		[Address(RVA = "0x15B7DA4", Offset = "0x15B7DA4", Length = "0x8")]
		[Token(Token = "0x60014E9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005B8")]
	internal bool HasWildCard
	{
		[Address(RVA = "0x15B7E9C", Offset = "0x15B7E9C", Length = "0x14")]
		[Token(Token = "0x60014F1")]
		internal set { } //Length: 20
	}

	[DefaultValue(False)]
	[Token(Token = "0x170005AB")]
	[XmlAttribute("abstract")]
	public bool IsAbstract
	{
		[Address(RVA = "0x15B7CA0", Offset = "0x15B7CA0", Length = "0xC")]
		[Token(Token = "0x60014DB")]
		 get { } //Length: 12
		[Address(RVA = "0x15B7CAC", Offset = "0x15B7CAC", Length = "0x20")]
		[Token(Token = "0x60014DC")]
		 set { } //Length: 32
	}

	[DefaultValue(False)]
	[Token(Token = "0x170005AD")]
	[XmlAttribute("mixed")]
	public virtual bool IsMixed
	{
		[Address(RVA = "0x15B7CDC", Offset = "0x15B7CDC", Length = "0xC")]
		[Token(Token = "0x60014DF")]
		 get { } //Length: 12
		[Address(RVA = "0x15B7CE8", Offset = "0x15B7CE8", Length = "0x20")]
		[Token(Token = "0x60014E0")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170005B7")]
	[XmlIgnore]
	internal XmlSchemaObjectTable LocalElements
	{
		[Address(RVA = "0x15B7E20", Offset = "0x15B7E20", Length = "0x64")]
		[Token(Token = "0x60014ED")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x170005AF")]
	[XmlElement("all", typeof(XmlSchemaAll))]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	public XmlSchemaParticle Particle
	{
		[Address(RVA = "0x15B7D18", Offset = "0x15B7D18", Length = "0x8")]
		[Token(Token = "0x60014E3")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7D20", Offset = "0x15B7D20", Length = "0x8")]
		[Token(Token = "0x60014E4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005A9")]
	[XmlIgnore]
	internal static XmlSchemaComplexType UntypedAnyType
	{
		[Address(RVA = "0x15B7C48", Offset = "0x15B7C48", Length = "0x58")]
		[Token(Token = "0x60014D9")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x15B761C", Offset = "0x15B761C", Length = "0x1CC")]
	[Token(Token = "0x60014D5")]
	private static XmlSchemaComplexType() { }

	[Address(RVA = "0x15B7B10", Offset = "0x15B7B10", Length = "0x70")]
	[Token(Token = "0x60014D7")]
	public XmlSchemaComplexType() { }

	[Address(RVA = "0x15B8740", Offset = "0x15B8740", Length = "0x70")]
	[Token(Token = "0x60014F6")]
	private void ClearCompiledState() { }

	[Address(RVA = "0x15B433C", Offset = "0x15B433C", Length = "0x688")]
	[Token(Token = "0x60014F5")]
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	[Address(RVA = "0x15B8218", Offset = "0x15B8218", Length = "0x8")]
	[Token(Token = "0x60014F4")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15B6378", Offset = "0x15B6378", Length = "0x240")]
	[Token(Token = "0x60014F7")]
	internal static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes) { }

	[Address(RVA = "0x15B8830", Offset = "0x15B8830", Length = "0x140")]
	[Token(Token = "0x60014F8")]
	private static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema) { }

	[Address(RVA = "0x15B849C", Offset = "0x15B849C", Length = "0x2A4")]
	[Token(Token = "0x60014F9")]
	internal static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema) { }

	[Address(RVA = "0x15B7EB8", Offset = "0x15B7EB8", Length = "0x360")]
	[Token(Token = "0x60014F3")]
	internal bool ContainsIdAttribute(bool findAll) { }

	[Address(RVA = "0x15B77E8", Offset = "0x15B77E8", Length = "0x328")]
	[Token(Token = "0x60014D6")]
	private static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents) { }

	[Address(RVA = "0x15B7D8C", Offset = "0x15B7D8C", Length = "0x8")]
	[Token(Token = "0x60014E6")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15B7BF0", Offset = "0x15B7BF0", Length = "0x58")]
	[Token(Token = "0x60014D8")]
	internal static XmlSchemaComplexType get_AnyType() { }

	[Address(RVA = "0x15B7B80", Offset = "0x15B7B80", Length = "0x70")]
	[Token(Token = "0x60014DA")]
	internal static ContentValidator get_AnyTypeContentValidator() { }

	[Address(RVA = "0x15B7D28", Offset = "0x15B7D28", Length = "0x64")]
	[Token(Token = "0x60014E5")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15B7DB4", Offset = "0x15B7DB4", Length = "0x64")]
	[Token(Token = "0x60014EB")]
	public XmlSchemaObjectTable get_AttributeUses() { }

	[Address(RVA = "0x15B7E18", Offset = "0x15B7E18", Length = "0x8")]
	[Token(Token = "0x60014EC")]
	public XmlSchemaAnyAttribute get_AttributeWildcard() { }

	[Address(RVA = "0x15B7CCC", Offset = "0x15B7CCC", Length = "0x8")]
	[Token(Token = "0x60014DD")]
	public XmlSchemaDerivationMethod get_Block() { }

	[Address(RVA = "0x15B7DAC", Offset = "0x15B7DAC", Length = "0x8")]
	[Token(Token = "0x60014EA")]
	public XmlSchemaDerivationMethod get_BlockResolved() { }

	[Address(RVA = "0x15B7D08", Offset = "0x15B7D08", Length = "0x8")]
	[Token(Token = "0x60014E1")]
	public XmlSchemaContentModel get_ContentModel() { }

	[Address(RVA = "0x15B7D9C", Offset = "0x15B7D9C", Length = "0x8")]
	[Token(Token = "0x60014E8")]
	public XmlSchemaContentType get_ContentType() { }

	[Address(RVA = "0x15B7DA4", Offset = "0x15B7DA4", Length = "0x8")]
	[Token(Token = "0x60014E9")]
	public XmlSchemaParticle get_ContentTypeParticle() { }

	[Address(RVA = "0x15B7CA0", Offset = "0x15B7CA0", Length = "0xC")]
	[Token(Token = "0x60014DB")]
	public bool get_IsAbstract() { }

	[Address(RVA = "0x15B7CDC", Offset = "0x15B7CDC", Length = "0xC")]
	[Token(Token = "0x60014DF")]
	public virtual bool get_IsMixed() { }

	[Address(RVA = "0x15B7E20", Offset = "0x15B7E20", Length = "0x64")]
	[Token(Token = "0x60014ED")]
	internal XmlSchemaObjectTable get_LocalElements() { }

	[Address(RVA = "0x15B7D18", Offset = "0x15B7D18", Length = "0x8")]
	[Token(Token = "0x60014E3")]
	public XmlSchemaParticle get_Particle() { }

	[Address(RVA = "0x15B7C48", Offset = "0x15B7C48", Length = "0x58")]
	[Token(Token = "0x60014D9")]
	internal static XmlSchemaComplexType get_UntypedAnyType() { }

	[Address(RVA = "0x15B8A08", Offset = "0x15B8A08", Length = "0x24")]
	[Token(Token = "0x60014FA")]
	private static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element) { }

	[Address(RVA = "0x15B6210", Offset = "0x15B6210", Length = "0x168")]
	[Token(Token = "0x60014FC")]
	internal static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes) { }

	[Address(RVA = "0x15B8220", Offset = "0x15B8220", Length = "0x27C")]
	[Token(Token = "0x60014FB")]
	internal static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema) { }

	[Address(RVA = "0x15B7D94", Offset = "0x15B7D94", Length = "0x8")]
	[Token(Token = "0x60014E7")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B7CD4", Offset = "0x15B7CD4", Length = "0x8")]
	[Token(Token = "0x60014DE")]
	public void set_Block(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B7D10", Offset = "0x15B7D10", Length = "0x8")]
	[Token(Token = "0x60014E2")]
	public void set_ContentModel(XmlSchemaContentModel value) { }

	[Address(RVA = "0x15B7E9C", Offset = "0x15B7E9C", Length = "0x14")]
	[Token(Token = "0x60014F1")]
	internal void set_HasWildCard(bool value) { }

	[Address(RVA = "0x15B7CAC", Offset = "0x15B7CAC", Length = "0x20")]
	[Token(Token = "0x60014DC")]
	public void set_IsAbstract(bool value) { }

	[Address(RVA = "0x15B7CE8", Offset = "0x15B7CE8", Length = "0x20")]
	[Token(Token = "0x60014E0")]
	public virtual void set_IsMixed(bool value) { }

	[Address(RVA = "0x15B7D20", Offset = "0x15B7D20", Length = "0x8")]
	[Token(Token = "0x60014E4")]
	public void set_Particle(XmlSchemaParticle value) { }

	[Address(RVA = "0x15B7EB0", Offset = "0x15B7EB0", Length = "0x8")]
	[Token(Token = "0x60014F2")]
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

	[Address(RVA = "0x15B7E94", Offset = "0x15B7E94", Length = "0x8")]
	[Token(Token = "0x60014F0")]
	internal void SetAttributeWildcard(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B7E8C", Offset = "0x15B7E8C", Length = "0x8")]
	[Token(Token = "0x60014EF")]
	internal void SetBlockResolved(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B7E84", Offset = "0x15B7E84", Length = "0x8")]
	[Token(Token = "0x60014EE")]
	internal void SetContentTypeParticle(XmlSchemaParticle value) { }

}

