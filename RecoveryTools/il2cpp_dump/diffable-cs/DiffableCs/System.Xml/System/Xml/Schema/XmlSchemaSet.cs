namespace System.Xml.Schema;

[Token(Token = "0x200023E")]
public class XmlSchemaSet
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BC3")]
	private XmlNameTable nameTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BC4")]
	private SchemaNames schemaNames; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BC5")]
	private SortedList schemas; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BC6")]
	private ValidationEventHandler internalEventHandler; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BC7")]
	private ValidationEventHandler eventHandler; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BC8")]
	private bool isCompiled; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BC9")]
	private Hashtable schemaLocations; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BCA")]
	private Hashtable chameleonSchemas; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BCB")]
	private Hashtable targetNamespaces; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BCC")]
	private bool compileAll; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BCD")]
	private SchemaInfo cachedCompiledInfo; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BCE")]
	private XmlReaderSettings readerSettings; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BCF")]
	private XmlSchema schemaForSchema; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000BD0")]
	private XmlSchemaCompilationSettings compilationSettings; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000BD1")]
	internal XmlSchemaObjectTable elements; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000BD2")]
	internal XmlSchemaObjectTable attributes; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000BD3")]
	internal XmlSchemaObjectTable schemaTypes; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000BD4")]
	internal XmlSchemaObjectTable substitutionGroups; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000BD5")]
	private XmlSchemaObjectTable typeExtensions; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000BD6")]
	private object internalSyncObject; //Field offset: 0xA8

	[Token(Token = "0x14000001")]
	public event ValidationEventHandler ValidationEventHandler
	{
		[Address(RVA = "0x15BDB24", Offset = "0x15BDB24", Length = "0xB8")]
		[Token(Token = "0x6001644")]
		 add { } //Length: 184
		[Address(RVA = "0x15BDBDC", Offset = "0x15BDBDC", Length = "0x84")]
		[Token(Token = "0x6001645")]
		 remove { } //Length: 132
	}

	[Token(Token = "0x17000639")]
	public XmlSchemaCompilationSettings CompilationSettings
	{
		[Address(RVA = "0x15BDC80", Offset = "0x15BDC80", Length = "0x8")]
		[Token(Token = "0x6001648")]
		 get { } //Length: 8
		[Address(RVA = "0x15BDC88", Offset = "0x15BDC88", Length = "0x8")]
		[Token(Token = "0x6001649")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000641")]
	internal SchemaInfo CompiledInfo
	{
		[Address(RVA = "0x15C49D8", Offset = "0x15C49D8", Length = "0x8")]
		[Token(Token = "0x6001665")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700063A")]
	public int Count
	{
		[Address(RVA = "0x15BDC90", Offset = "0x15BDC90", Length = "0x20")]
		[Token(Token = "0x600164A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700063C")]
	public XmlSchemaObjectTable GlobalAttributes
	{
		[Address(RVA = "0x15BDD10", Offset = "0x15BDD10", Length = "0x60")]
		[Token(Token = "0x600164C")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700063B")]
	public XmlSchemaObjectTable GlobalElements
	{
		[Address(RVA = "0x15BDCB0", Offset = "0x15BDCB0", Length = "0x60")]
		[Token(Token = "0x600164B")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700063D")]
	public XmlSchemaObjectTable GlobalTypes
	{
		[Address(RVA = "0x15BDD70", Offset = "0x15BDD70", Length = "0x60")]
		[Token(Token = "0x600164D")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000636")]
	internal object InternalSyncObject
	{
		[Address(RVA = "0x15BD7E8", Offset = "0x15BD7E8", Length = "0x70")]
		[Token(Token = "0x6001641")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x17000637")]
	public bool IsCompiled
	{
		[Address(RVA = "0x15BDC60", Offset = "0x15BDC60", Length = "0x8")]
		[Token(Token = "0x6001646")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000642")]
	internal XmlReaderSettings ReaderSettings
	{
		[Address(RVA = "0x15C49E0", Offset = "0x15C49E0", Length = "0x8")]
		[Token(Token = "0x6001666")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700063F")]
	internal Hashtable SchemaLocations
	{
		[Address(RVA = "0x15BDE30", Offset = "0x15BDE30", Length = "0x8")]
		[Token(Token = "0x600164F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000643")]
	internal SortedList SortedSchemas
	{
		[Address(RVA = "0x15C4B48", Offset = "0x15C4B48", Length = "0x8")]
		[Token(Token = "0x600166D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700063E")]
	internal XmlSchemaObjectTable SubstitutionGroups
	{
		[Address(RVA = "0x15BDDD0", Offset = "0x15BDDD0", Length = "0x60")]
		[Token(Token = "0x600164E")]
		internal get { } //Length: 96
	}

	[Token(Token = "0x17000640")]
	internal XmlSchemaObjectTable TypeExtensions
	{
		[Address(RVA = "0x15BDE38", Offset = "0x15BDE38", Length = "0x60")]
		[Token(Token = "0x6001650")]
		internal get { } //Length: 96
	}

	[Token(Token = "0x17000638")]
	public XmlResolver XmlResolver
	{
		[Address(RVA = "0x15BDC68", Offset = "0x15BDC68", Length = "0x18")]
		[Token(Token = "0x6001647")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x15BD858", Offset = "0x15BD858", Length = "0x5C")]
	[Token(Token = "0x6001642")]
	public XmlSchemaSet() { }

	[Address(RVA = "0x15BD8B4", Offset = "0x15BD8B4", Length = "0x270")]
	[Token(Token = "0x6001643")]
	public XmlSchemaSet(XmlNameTable nameTable) { }

	[Address(RVA = "0x15C02A8", Offset = "0x15C02A8", Length = "0x5C")]
	[Token(Token = "0x600165A")]
	private XmlSchema Add(string targetNamespace, XmlSchema schema) { }

	[Address(RVA = "0x15C0304", Offset = "0x15C0304", Length = "0x188")]
	[Token(Token = "0x6001652")]
	public XmlSchema Add(XmlSchema schema) { }

	[Address(RVA = "0x15BDE98", Offset = "0x15BDE98", Length = "0x904")]
	[Token(Token = "0x6001651")]
	public void Add(XmlSchemaSet schemas) { }

	[Address(RVA = "0x15C360C", Offset = "0x15C360C", Length = "0x398")]
	[Token(Token = "0x600165B")]
	internal void Add(string targetNamespace, XmlReader reader, Hashtable validatedNamespaces) { }

	[Address(RVA = "0x15BDB24", Offset = "0x15BDB24", Length = "0xB8")]
	[Token(Token = "0x6001644")]
	public void add_ValidationEventHandler(ValidationEventHandler value) { }

	[Address(RVA = "0x15C329C", Offset = "0x15C329C", Length = "0x370")]
	[Token(Token = "0x600165D")]
	private void AddSchemaToSet(XmlSchema schema) { }

	[Address(RVA = "0x15C4590", Offset = "0x15C4590", Length = "0x2D4")]
	[Token(Token = "0x6001670")]
	private bool AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item) { }

	[Address(RVA = "0x15C1778", Offset = "0x15C1778", Length = "0x5C")]
	[Token(Token = "0x6001661")]
	private void ClearTables() { }

	[Address(RVA = "0x15C12D8", Offset = "0x15C12D8", Length = "0x4A0")]
	[Token(Token = "0x6001655")]
	public void Compile() { }

	[Address(RVA = "0x15C1290", Offset = "0x15C1290", Length = "0x48")]
	[Token(Token = "0x6001654")]
	public bool Contains(string targetNamespace) { }

	[Address(RVA = "0x15BE79C", Offset = "0x15BE79C", Length = "0x18B8")]
	[Token(Token = "0x6001664")]
	internal void CopyFromCompiledSet(XmlSchemaSet otherSet) { }

	[Address(RVA = "0x15C3118", Offset = "0x15C3118", Length = "0x164")]
	[Token(Token = "0x6001657")]
	public void CopyTo(XmlSchema[] schemas, int index) { }

	[Address(RVA = "0x15C0054", Offset = "0x15C0054", Length = "0x254")]
	[Token(Token = "0x600165C")]
	internal XmlSchema FindSchemaByNSAndUrl(Uri schemaUri, string ns, DictionaryEntry[] locationsTable) { }

	[Address(RVA = "0x15BDC80", Offset = "0x15BDC80", Length = "0x8")]
	[Token(Token = "0x6001648")]
	public XmlSchemaCompilationSettings get_CompilationSettings() { }

	[Address(RVA = "0x15C49D8", Offset = "0x15C49D8", Length = "0x8")]
	[Token(Token = "0x6001665")]
	internal SchemaInfo get_CompiledInfo() { }

	[Address(RVA = "0x15BDC90", Offset = "0x15BDC90", Length = "0x20")]
	[Token(Token = "0x600164A")]
	public int get_Count() { }

	[Address(RVA = "0x15BDD10", Offset = "0x15BDD10", Length = "0x60")]
	[Token(Token = "0x600164C")]
	public XmlSchemaObjectTable get_GlobalAttributes() { }

	[Address(RVA = "0x15BDCB0", Offset = "0x15BDCB0", Length = "0x60")]
	[Token(Token = "0x600164B")]
	public XmlSchemaObjectTable get_GlobalElements() { }

	[Address(RVA = "0x15BDD70", Offset = "0x15BDD70", Length = "0x60")]
	[Token(Token = "0x600164D")]
	public XmlSchemaObjectTable get_GlobalTypes() { }

	[Address(RVA = "0x15BD7E8", Offset = "0x15BD7E8", Length = "0x70")]
	[Token(Token = "0x6001641")]
	internal object get_InternalSyncObject() { }

	[Address(RVA = "0x15BDC60", Offset = "0x15BDC60", Length = "0x8")]
	[Token(Token = "0x6001646")]
	public bool get_IsCompiled() { }

	[Address(RVA = "0x15C49E0", Offset = "0x15C49E0", Length = "0x8")]
	[Token(Token = "0x6001666")]
	internal XmlReaderSettings get_ReaderSettings() { }

	[Address(RVA = "0x15BDE30", Offset = "0x15BDE30", Length = "0x8")]
	[Token(Token = "0x600164F")]
	internal Hashtable get_SchemaLocations() { }

	[Address(RVA = "0x15C4B48", Offset = "0x15C4B48", Length = "0x8")]
	[Token(Token = "0x600166D")]
	internal SortedList get_SortedSchemas() { }

	[Address(RVA = "0x15BDDD0", Offset = "0x15BDDD0", Length = "0x60")]
	[Token(Token = "0x600164E")]
	internal XmlSchemaObjectTable get_SubstitutionGroups() { }

	[Address(RVA = "0x15BDE38", Offset = "0x15BDE38", Length = "0x60")]
	[Token(Token = "0x6001650")]
	internal XmlSchemaObjectTable get_TypeExtensions() { }

	[Address(RVA = "0x15C4A00", Offset = "0x15C4A00", Length = "0x8")]
	[Token(Token = "0x6001668")]
	internal ValidationEventHandler GetEventHandler() { }

	[Address(RVA = "0x15C49E8", Offset = "0x15C49E8", Length = "0x18")]
	[Token(Token = "0x6001667")]
	internal XmlResolver GetResolver() { }

	[Address(RVA = "0x15C4A08", Offset = "0x15C4A08", Length = "0x140")]
	[Token(Token = "0x600166B")]
	internal bool GetSchemaByUri(Uri schemaUri, out XmlSchema schema) { }

	[Address(RVA = "0x15C4864", Offset = "0x15C4864", Length = "0x94")]
	[Token(Token = "0x6001669")]
	internal SchemaNames GetSchemaNames(XmlNameTable nt) { }

	[Address(RVA = "0x15C0E64", Offset = "0x15C0E64", Length = "0x30")]
	[Token(Token = "0x600166C")]
	internal string GetTargetNamespace(XmlSchema schema) { }

	[Address(RVA = "0x15C4B50", Offset = "0x15C4B50", Length = "0x44")]
	[Token(Token = "0x6001672")]
	private void InternalValidationCallback(object sender, ValidationEventArgs e) { }

	[Address(RVA = "0x15C39A4", Offset = "0x15C39A4", Length = "0x268")]
	[Token(Token = "0x600166A")]
	internal bool IsSchemaLoaded(Uri schemaUri, string targetNamespace, out XmlSchema schema) { }

	[Address(RVA = "0x15C3C0C", Offset = "0x15C3C0C", Length = "0x16C")]
	[Token(Token = "0x6001663")]
	internal XmlSchema ParseSchema(string targetNamespace, XmlReader reader) { }

	[Address(RVA = "0x15C3024", Offset = "0x15C3024", Length = "0xF4")]
	[Token(Token = "0x6001662")]
	internal bool PreprocessSchema(ref XmlSchema schema, string targetNamespace) { }

	[Address(RVA = "0x15C3D78", Offset = "0x15C3D78", Length = "0x4A0")]
	[Token(Token = "0x600165E")]
	private void ProcessNewSubstitutionGroups(XmlSchemaObjectTable substitutionGroupsTable, bool resolve) { }

	[Address(RVA = "0x15C0F34", Offset = "0x15C0F34", Length = "0x35C")]
	[Token(Token = "0x6001660")]
	internal XmlSchema Remove(XmlSchema schema, bool forceCompile) { }

	[Address(RVA = "0x15BDBDC", Offset = "0x15BDBDC", Length = "0x84")]
	[Token(Token = "0x6001645")]
	public void remove_ValidationEventHandler(ValidationEventHandler value) { }

	[Address(RVA = "0x15C048C", Offset = "0x15C048C", Length = "0x9D8")]
	[Token(Token = "0x6001653")]
	public bool RemoveRecursive(XmlSchema schemaToRemove) { }

	[Address(RVA = "0x15C28BC", Offset = "0x15C28BC", Length = "0x604")]
	[Token(Token = "0x600166E")]
	private void RemoveSchemaFromCaches(XmlSchema schema) { }

	[Address(RVA = "0x15C1ED4", Offset = "0x15C1ED4", Length = "0x9E8")]
	[Token(Token = "0x600166F")]
	private void RemoveSchemaFromGlobalTables(XmlSchema schema) { }

	[Address(RVA = "0x15C17D4", Offset = "0x15C17D4", Length = "0x700")]
	[Token(Token = "0x6001656")]
	public XmlSchema Reprocess(XmlSchema schema) { }

	[Address(RVA = "0x15C4218", Offset = "0x15C4218", Length = "0x378")]
	[Token(Token = "0x600165F")]
	private void ResolveSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup, XmlSchemaObjectTable substTable) { }

	[Address(RVA = "0x15C2EC0", Offset = "0x15C2EC0", Length = "0x164")]
	[Token(Token = "0x6001659")]
	public ICollection Schemas(string targetNamespace) { }

	[Address(RVA = "0x15C327C", Offset = "0x15C327C", Length = "0x20")]
	[Token(Token = "0x6001658")]
	public ICollection Schemas() { }

	[Address(RVA = "0x15C0E94", Offset = "0x15C0E94", Length = "0xA0")]
	[Token(Token = "0x6001673")]
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	[Address(RVA = "0x15BDC88", Offset = "0x15BDC88", Length = "0x8")]
	[Token(Token = "0x6001649")]
	public void set_CompilationSettings(XmlSchemaCompilationSettings value) { }

	[Address(RVA = "0x15BDC68", Offset = "0x15BDC68", Length = "0x18")]
	[Token(Token = "0x6001647")]
	public void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x15C48F8", Offset = "0x15C48F8", Length = "0xC8")]
	[Token(Token = "0x6001671")]
	private void VerifyTables() { }

}

