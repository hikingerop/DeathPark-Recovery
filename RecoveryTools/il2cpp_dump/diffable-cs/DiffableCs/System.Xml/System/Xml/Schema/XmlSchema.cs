namespace System.Xml.Schema;

[Token(Token = "0x20001F7")]
[XmlRoot("schema", Namespace = "http://www.w3.org/2001/XMLSchema")]
public class XmlSchema : XmlSchemaObject
{
	[Token(Token = "0x4000ADF")]
	private static int globalIdCounter; //Field offset: 0x0
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000AC9")]
	private XmlSchemaForm attributeFormDefault; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000ACA")]
	private XmlSchemaForm elementFormDefault; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000ACB")]
	private XmlSchemaDerivationMethod blockDefault; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000ACC")]
	private XmlSchemaDerivationMethod finalDefault; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000ACD")]
	private string targetNs; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000ACE")]
	private string version; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000ACF")]
	private XmlSchemaObjectCollection includes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000AD0")]
	private XmlSchemaObjectCollection items; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000AD1")]
	private string id; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000AD2")]
	private XmlAttribute[] moreAttributes; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AD3")]
	private bool isCompiled; //Field offset: 0x78
	[FieldOffset(Offset = "0x79")]
	[Token(Token = "0x4000AD4")]
	private bool isCompiledBySet; //Field offset: 0x79
	[FieldOffset(Offset = "0x7A")]
	[Token(Token = "0x4000AD5")]
	private bool isPreprocessed; //Field offset: 0x7A
	[FieldOffset(Offset = "0x7B")]
	[Token(Token = "0x4000AD6")]
	private bool isRedefined; //Field offset: 0x7B
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000AD7")]
	private int errorCount; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AD8")]
	private XmlSchemaObjectTable attributes; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AD9")]
	private XmlSchemaObjectTable attributeGroups; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000ADA")]
	private XmlSchemaObjectTable elements; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000ADB")]
	private XmlSchemaObjectTable types; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000ADC")]
	private XmlSchemaObjectTable groups; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000ADD")]
	private XmlSchemaObjectTable notations; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000ADE")]
	private XmlSchemaObjectTable identityConstraints; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000AE0")]
	private ArrayList importedSchemas; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000AE1")]
	private ArrayList importedNamespaces; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000AE2")]
	private int schemaId; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000AE3")]
	private Uri baseUri; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000AE4")]
	private bool isChameleon; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000AE5")]
	private Hashtable ids; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000AE6")]
	private XmlDocument document; //Field offset: 0xE8

	[DefaultValue(XmlSchemaForm::None (0))]
	[Token(Token = "0x17000543")]
	[XmlAttribute("attributeFormDefault")]
	public XmlSchemaForm AttributeFormDefault
	{
		[Address(RVA = "0x15B3BD8", Offset = "0x15B3BD8", Length = "0x8")]
		[Token(Token = "0x6001405")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3BE0", Offset = "0x15B3BE0", Length = "0x8")]
		[Token(Token = "0x6001406")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700054F")]
	[XmlIgnore]
	public XmlSchemaObjectTable AttributeGroups
	{
		[Address(RVA = "0x15B3CDC", Offset = "0x15B3CDC", Length = "0x64")]
		[Token(Token = "0x600141A")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700054E")]
	[XmlIgnore]
	public XmlSchemaObjectTable Attributes
	{
		[Address(RVA = "0x15B3C78", Offset = "0x15B3C78", Length = "0x64")]
		[Token(Token = "0x6001419")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000556")]
	[XmlIgnore]
	internal Uri BaseUri
	{
		[Address(RVA = "0x15B3E30", Offset = "0x15B3E30", Length = "0x8")]
		[Token(Token = "0x6001422")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3E38", Offset = "0x15B3E38", Length = "0x8")]
		[Token(Token = "0x6001423")]
		internal set { } //Length: 8
	}

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x17000544")]
	[XmlAttribute("blockDefault")]
	public XmlSchemaDerivationMethod BlockDefault
	{
		[Address(RVA = "0x15B3BE8", Offset = "0x15B3BE8", Length = "0x8")]
		[Token(Token = "0x6001407")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3BF0", Offset = "0x15B3BF0", Length = "0x8")]
		[Token(Token = "0x6001408")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700055A")]
	[XmlIgnore]
	internal XmlDocument Document
	{
		[Address(RVA = "0x15B3EC8", Offset = "0x15B3EC8", Length = "0x64")]
		[Token(Token = "0x6001428")]
		internal get { } //Length: 100
	}

	[DefaultValue(XmlSchemaForm::None (0))]
	[Token(Token = "0x17000546")]
	[XmlAttribute("elementFormDefault")]
	public XmlSchemaForm ElementFormDefault
	{
		[Address(RVA = "0x15B3C08", Offset = "0x15B3C08", Length = "0x8")]
		[Token(Token = "0x600140B")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3C10", Offset = "0x15B3C10", Length = "0x8")]
		[Token(Token = "0x600140C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000551")]
	[XmlIgnore]
	public XmlSchemaObjectTable Elements
	{
		[Address(RVA = "0x15B3DA4", Offset = "0x15B3DA4", Length = "0x64")]
		[Token(Token = "0x600141C")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700055B")]
	[XmlIgnore]
	internal int ErrorCount
	{
		[Address(RVA = "0x15B3F2C", Offset = "0x15B3F2C", Length = "0x8")]
		[Token(Token = "0x6001429")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3F34", Offset = "0x15B3F34", Length = "0x8")]
		[Token(Token = "0x600142A")]
		internal set { } //Length: 8
	}

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x17000545")]
	[XmlAttribute("finalDefault")]
	public XmlSchemaDerivationMethod FinalDefault
	{
		[Address(RVA = "0x15B3BF8", Offset = "0x15B3BF8", Length = "0x8")]
		[Token(Token = "0x6001409")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3C00", Offset = "0x15B3C00", Length = "0x8")]
		[Token(Token = "0x600140A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000553")]
	[XmlIgnore]
	public XmlSchemaObjectTable Groups
	{
		[Address(RVA = "0x15B3E18", Offset = "0x15B3E18", Length = "0x8")]
		[Token(Token = "0x600141F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000552")]
	[XmlAttribute("id", DataType = "ID")]
	public string Id
	{
		[Address(RVA = "0x15B3E08", Offset = "0x15B3E08", Length = "0x8")]
		[Token(Token = "0x600141D")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3E10", Offset = "0x15B3E10", Length = "0x8")]
		[Token(Token = "0x600141E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700055C")]
	[XmlIgnore]
	internal virtual string IdAttribute
	{
		[Address(RVA = "0x15B4DE8", Offset = "0x15B4DE8", Length = "0x8")]
		[Token(Token = "0x600142D")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B4DF0", Offset = "0x15B4DF0", Length = "0x8")]
		[Token(Token = "0x600142E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000555")]
	[XmlIgnore]
	internal XmlSchemaObjectTable IdentityConstraints
	{
		[Address(RVA = "0x15B3E28", Offset = "0x15B3E28", Length = "0x8")]
		[Token(Token = "0x6001421")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000559")]
	[XmlIgnore]
	internal Hashtable Ids
	{
		[Address(RVA = "0x15B3EC0", Offset = "0x15B3EC0", Length = "0x8")]
		[Token(Token = "0x6001427")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700055E")]
	internal ArrayList ImportedNamespaces
	{
		[Address(RVA = "0x15B4E80", Offset = "0x15B4E80", Length = "0x64")]
		[Token(Token = "0x6001433")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x1700055D")]
	internal ArrayList ImportedSchemas
	{
		[Address(RVA = "0x15B4E1C", Offset = "0x15B4E1C", Length = "0x64")]
		[Token(Token = "0x6001432")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x17000549")]
	[XmlElement("import", typeof(XmlSchemaImport))]
	[XmlElement("include", typeof(XmlSchemaInclude))]
	[XmlElement("redefine", typeof(XmlSchemaRedefine))]
	public XmlSchemaObjectCollection Includes
	{
		[Address(RVA = "0x15B3C38", Offset = "0x15B3C38", Length = "0x8")]
		[Token(Token = "0x6001411")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000558")]
	[XmlIgnore]
	internal bool IsChameleon
	{
		[Address(RVA = "0x15B3EB0", Offset = "0x15B3EB0", Length = "0x8")]
		[Token(Token = "0x6001425")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3EB8", Offset = "0x15B3EB8", Length = "0x8")]
		[Token(Token = "0x6001426")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700054B")]
	[XmlIgnore]
	internal bool IsCompiledBySet
	{
		[Address(RVA = "0x15B3C48", Offset = "0x15B3C48", Length = "0x8")]
		[Token(Token = "0x6001413")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3C50", Offset = "0x15B3C50", Length = "0x8")]
		[Token(Token = "0x6001414")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700054C")]
	[XmlIgnore]
	internal bool IsPreprocessed
	{
		[Address(RVA = "0x15B3C58", Offset = "0x15B3C58", Length = "0x8")]
		[Token(Token = "0x6001415")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3C60", Offset = "0x15B3C60", Length = "0x8")]
		[Token(Token = "0x6001416")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700054D")]
	[XmlIgnore]
	internal bool IsRedefined
	{
		[Address(RVA = "0x15B3C68", Offset = "0x15B3C68", Length = "0x8")]
		[Token(Token = "0x6001417")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B3C70", Offset = "0x15B3C70", Length = "0x8")]
		[Token(Token = "0x6001418")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700054A")]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
	[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
	[XmlElement("notation", typeof(XmlSchemaNotation))]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	[XmlElement("group", typeof(XmlSchemaGroup))]
	[XmlElement("element", typeof(XmlSchemaElement))]
	[XmlElement("complexType", typeof(XmlSchemaComplexType))]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15B3C40", Offset = "0x15B3C40", Length = "0x8")]
		[Token(Token = "0x6001412")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000554")]
	[XmlIgnore]
	public XmlSchemaObjectTable Notations
	{
		[Address(RVA = "0x15B3E20", Offset = "0x15B3E20", Length = "0x8")]
		[Token(Token = "0x6001420")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000557")]
	[XmlIgnore]
	internal int SchemaId
	{
		[Address(RVA = "0x15B3E40", Offset = "0x15B3E40", Length = "0x70")]
		[Token(Token = "0x6001424")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x17000550")]
	[XmlIgnore]
	public XmlSchemaObjectTable SchemaTypes
	{
		[Address(RVA = "0x15B3D40", Offset = "0x15B3D40", Length = "0x64")]
		[Token(Token = "0x600141B")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000547")]
	[XmlAttribute("targetNamespace", DataType = "anyURI")]
	public string TargetNamespace
	{
		[Address(RVA = "0x15B3C18", Offset = "0x15B3C18", Length = "0x8")]
		[Token(Token = "0x600140D")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3C20", Offset = "0x15B3C20", Length = "0x8")]
		[Token(Token = "0x600140E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000548")]
	[XmlAttribute("version", DataType = "token")]
	public string Version
	{
		[Address(RVA = "0x15B3C28", Offset = "0x15B3C28", Length = "0x8")]
		[Token(Token = "0x600140F")]
		 get { } //Length: 8
		[Address(RVA = "0x15B3C30", Offset = "0x15B3C30", Length = "0x8")]
		[Token(Token = "0x6001410")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B50A4", Offset = "0x15B50A4", Length = "0x4C")]
	[Token(Token = "0x6001435")]
	private static XmlSchema() { }

	[Address(RVA = "0x15B361C", Offset = "0x15B361C", Length = "0x160")]
	[Token(Token = "0x6001401")]
	public XmlSchema() { }

	[Address(RVA = "0x15B4E08", Offset = "0x15B4E08", Length = "0x14")]
	[Token(Token = "0x6001431")]
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x15B3F3C", Offset = "0x15B3F3C", Length = "0x9C")]
	[Token(Token = "0x600142B")]
	internal XmlSchema Clone() { }

	[Address(RVA = "0x15B3940", Offset = "0x15B3940", Length = "0x1E8")]
	[Token(Token = "0x6001403")]
	internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel) { }

	[Address(RVA = "0x15B3B28", Offset = "0x15B3B28", Length = "0xB0")]
	[Token(Token = "0x6001404")]
	internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	[Address(RVA = "0x15B403C", Offset = "0x15B403C", Length = "0x300")]
	[Token(Token = "0x600142C")]
	internal XmlSchema DeepClone() { }

	[Address(RVA = "0x15B3BD8", Offset = "0x15B3BD8", Length = "0x8")]
	[Token(Token = "0x6001405")]
	public XmlSchemaForm get_AttributeFormDefault() { }

	[Address(RVA = "0x15B3CDC", Offset = "0x15B3CDC", Length = "0x64")]
	[Token(Token = "0x600141A")]
	public XmlSchemaObjectTable get_AttributeGroups() { }

	[Address(RVA = "0x15B3C78", Offset = "0x15B3C78", Length = "0x64")]
	[Token(Token = "0x6001419")]
	public XmlSchemaObjectTable get_Attributes() { }

	[Address(RVA = "0x15B3E30", Offset = "0x15B3E30", Length = "0x8")]
	[Token(Token = "0x6001422")]
	internal Uri get_BaseUri() { }

	[Address(RVA = "0x15B3BE8", Offset = "0x15B3BE8", Length = "0x8")]
	[Token(Token = "0x6001407")]
	public XmlSchemaDerivationMethod get_BlockDefault() { }

	[Address(RVA = "0x15B3EC8", Offset = "0x15B3EC8", Length = "0x64")]
	[Token(Token = "0x6001428")]
	internal XmlDocument get_Document() { }

	[Address(RVA = "0x15B3C08", Offset = "0x15B3C08", Length = "0x8")]
	[Token(Token = "0x600140B")]
	public XmlSchemaForm get_ElementFormDefault() { }

	[Address(RVA = "0x15B3DA4", Offset = "0x15B3DA4", Length = "0x64")]
	[Token(Token = "0x600141C")]
	public XmlSchemaObjectTable get_Elements() { }

	[Address(RVA = "0x15B3F2C", Offset = "0x15B3F2C", Length = "0x8")]
	[Token(Token = "0x6001429")]
	internal int get_ErrorCount() { }

	[Address(RVA = "0x15B3BF8", Offset = "0x15B3BF8", Length = "0x8")]
	[Token(Token = "0x6001409")]
	public XmlSchemaDerivationMethod get_FinalDefault() { }

	[Address(RVA = "0x15B3E18", Offset = "0x15B3E18", Length = "0x8")]
	[Token(Token = "0x600141F")]
	public XmlSchemaObjectTable get_Groups() { }

	[Address(RVA = "0x15B3E08", Offset = "0x15B3E08", Length = "0x8")]
	[Token(Token = "0x600141D")]
	public string get_Id() { }

	[Address(RVA = "0x15B4DE8", Offset = "0x15B4DE8", Length = "0x8")]
	[Token(Token = "0x600142D")]
	internal virtual string get_IdAttribute() { }

	[Address(RVA = "0x15B3E28", Offset = "0x15B3E28", Length = "0x8")]
	[Token(Token = "0x6001421")]
	internal XmlSchemaObjectTable get_IdentityConstraints() { }

	[Address(RVA = "0x15B3EC0", Offset = "0x15B3EC0", Length = "0x8")]
	[Token(Token = "0x6001427")]
	internal Hashtable get_Ids() { }

	[Address(RVA = "0x15B4E80", Offset = "0x15B4E80", Length = "0x64")]
	[Token(Token = "0x6001433")]
	internal ArrayList get_ImportedNamespaces() { }

	[Address(RVA = "0x15B4E1C", Offset = "0x15B4E1C", Length = "0x64")]
	[Token(Token = "0x6001432")]
	internal ArrayList get_ImportedSchemas() { }

	[Address(RVA = "0x15B3C38", Offset = "0x15B3C38", Length = "0x8")]
	[Token(Token = "0x6001411")]
	public XmlSchemaObjectCollection get_Includes() { }

	[Address(RVA = "0x15B3EB0", Offset = "0x15B3EB0", Length = "0x8")]
	[Token(Token = "0x6001425")]
	internal bool get_IsChameleon() { }

	[Address(RVA = "0x15B3C48", Offset = "0x15B3C48", Length = "0x8")]
	[Token(Token = "0x6001413")]
	internal bool get_IsCompiledBySet() { }

	[Address(RVA = "0x15B3C58", Offset = "0x15B3C58", Length = "0x8")]
	[Token(Token = "0x6001415")]
	internal bool get_IsPreprocessed() { }

	[Address(RVA = "0x15B3C68", Offset = "0x15B3C68", Length = "0x8")]
	[Token(Token = "0x6001417")]
	internal bool get_IsRedefined() { }

	[Address(RVA = "0x15B3C40", Offset = "0x15B3C40", Length = "0x8")]
	[Token(Token = "0x6001412")]
	public XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15B3E20", Offset = "0x15B3E20", Length = "0x8")]
	[Token(Token = "0x6001420")]
	public XmlSchemaObjectTable get_Notations() { }

	[Address(RVA = "0x15B3E40", Offset = "0x15B3E40", Length = "0x70")]
	[Token(Token = "0x6001424")]
	internal int get_SchemaId() { }

	[Address(RVA = "0x15B3D40", Offset = "0x15B3D40", Length = "0x64")]
	[Token(Token = "0x600141B")]
	public XmlSchemaObjectTable get_SchemaTypes() { }

	[Address(RVA = "0x15B3C18", Offset = "0x15B3C18", Length = "0x8")]
	[Token(Token = "0x600140D")]
	public string get_TargetNamespace() { }

	[Address(RVA = "0x15B3C28", Offset = "0x15B3C28", Length = "0x8")]
	[Token(Token = "0x600140F")]
	public string get_Version() { }

	[Address(RVA = "0x15B4EE4", Offset = "0x15B4EE4", Length = "0x1C0")]
	[Token(Token = "0x6001434")]
	internal void GetExternalSchemasList(IList extList, XmlSchema schema) { }

	[Address(RVA = "0x15B378C", Offset = "0x15B378C", Length = "0x1B4")]
	[Token(Token = "0x6001402")]
	public static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler) { }

	[Address(RVA = "0x15B3BE0", Offset = "0x15B3BE0", Length = "0x8")]
	[Token(Token = "0x6001406")]
	public void set_AttributeFormDefault(XmlSchemaForm value) { }

	[Address(RVA = "0x15B3E38", Offset = "0x15B3E38", Length = "0x8")]
	[Token(Token = "0x6001423")]
	internal void set_BaseUri(Uri value) { }

	[Address(RVA = "0x15B3BF0", Offset = "0x15B3BF0", Length = "0x8")]
	[Token(Token = "0x6001408")]
	public void set_BlockDefault(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B3C10", Offset = "0x15B3C10", Length = "0x8")]
	[Token(Token = "0x600140C")]
	public void set_ElementFormDefault(XmlSchemaForm value) { }

	[Address(RVA = "0x15B3F34", Offset = "0x15B3F34", Length = "0x8")]
	[Token(Token = "0x600142A")]
	internal void set_ErrorCount(int value) { }

	[Address(RVA = "0x15B3C00", Offset = "0x15B3C00", Length = "0x8")]
	[Token(Token = "0x600140A")]
	public void set_FinalDefault(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B3E10", Offset = "0x15B3E10", Length = "0x8")]
	[Token(Token = "0x600141E")]
	public void set_Id(string value) { }

	[Address(RVA = "0x15B4DF0", Offset = "0x15B4DF0", Length = "0x8")]
	[Token(Token = "0x600142E")]
	internal virtual void set_IdAttribute(string value) { }

	[Address(RVA = "0x15B3EB8", Offset = "0x15B3EB8", Length = "0x8")]
	[Token(Token = "0x6001426")]
	internal void set_IsChameleon(bool value) { }

	[Address(RVA = "0x15B3C50", Offset = "0x15B3C50", Length = "0x8")]
	[Token(Token = "0x6001414")]
	internal void set_IsCompiledBySet(bool value) { }

	[Address(RVA = "0x15B3C60", Offset = "0x15B3C60", Length = "0x8")]
	[Token(Token = "0x6001416")]
	internal void set_IsPreprocessed(bool value) { }

	[Address(RVA = "0x15B3C70", Offset = "0x15B3C70", Length = "0x8")]
	[Token(Token = "0x6001418")]
	internal void set_IsRedefined(bool value) { }

	[Address(RVA = "0x15B3C20", Offset = "0x15B3C20", Length = "0x8")]
	[Token(Token = "0x600140E")]
	public void set_TargetNamespace(string value) { }

	[Address(RVA = "0x15B3C30", Offset = "0x15B3C30", Length = "0x8")]
	[Token(Token = "0x6001410")]
	public void set_Version(string value) { }

	[Address(RVA = "0x15B4DF8", Offset = "0x15B4DF8", Length = "0x8")]
	[Token(Token = "0x600142F")]
	internal void SetIsCompiled(bool isCompiled) { }

	[Address(RVA = "0x15B4E00", Offset = "0x15B4E00", Length = "0x8")]
	[Token(Token = "0x6001430")]
	internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

