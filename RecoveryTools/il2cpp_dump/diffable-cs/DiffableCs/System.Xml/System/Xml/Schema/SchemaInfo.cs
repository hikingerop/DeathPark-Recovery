namespace System.Xml.Schema;

[Token(Token = "0x20001DD")]
internal class SchemaInfo : IDtdInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000915")]
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000916")]
	private Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000917")]
	private Dictionary<XmlQualifiedName, SchemaEntity> generalEntities; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000918")]
	private Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000919")]
	private XmlQualifiedName docTypeName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400091A")]
	private string internalDtdSubset; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400091B")]
	private bool hasNonCDataAttributes; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x400091C")]
	private bool hasDefaultAttributes; //Field offset: 0x41
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400091D")]
	private Dictionary<String, Boolean> targetNamespaces; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400091E")]
	private Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400091F")]
	private int errorCount; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000920")]
	private SchemaType schemaType; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000921")]
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000922")]
	private Dictionary<String, SchemaNotation> notations; //Field offset: 0x68

	[Token(Token = "0x1700052A")]
	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
	{
		[Address(RVA = "0x158EFE4", Offset = "0x158EFE4", Length = "0x8")]
		[Token(Token = "0x60012F0")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000521")]
	public XmlQualifiedName DocTypeName
	{
		[Address(RVA = "0x158EEAC", Offset = "0x158EEAC", Length = "0x8")]
		[Token(Token = "0x60012E5")]
		 get { } //Length: 8
		[Address(RVA = "0x158EEB4", Offset = "0x158EEB4", Length = "0x8")]
		[Token(Token = "0x60012E6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000523")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
	{
		[Address(RVA = "0x158EEC4", Offset = "0x158EEC4", Length = "0x8")]
		[Token(Token = "0x60012E8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000529")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
	{
		[Address(RVA = "0x158EFDC", Offset = "0x158EFDC", Length = "0x8")]
		[Token(Token = "0x60012EF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700052C")]
	internal int ErrorCount
	{
		[Address(RVA = "0x158F064", Offset = "0x158F064", Length = "0x8")]
		[Token(Token = "0x60012F2")]
		internal get { } //Length: 8
		[Address(RVA = "0x158F06C", Offset = "0x158F06C", Length = "0x8")]
		[Token(Token = "0x60012F3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000525")]
	internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
	{
		[Address(RVA = "0x158EED4", Offset = "0x158EED4", Length = "0x78")]
		[Token(Token = "0x60012EA")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x17000522")]
	internal string InternalDtdSubset
	{
		[Address(RVA = "0x158EEBC", Offset = "0x158EEBC", Length = "0x8")]
		[Token(Token = "0x60012E7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700052B")]
	internal Dictionary<String, SchemaNotation> Notations
	{
		[Address(RVA = "0x158EFEC", Offset = "0x158EFEC", Length = "0x78")]
		[Token(Token = "0x60012F1")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x17000526")]
	internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
	{
		[Address(RVA = "0x158EF4C", Offset = "0x158EF4C", Length = "0x78")]
		[Token(Token = "0x60012EB")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x17000527")]
	internal SchemaType SchemaType
	{
		[Address(RVA = "0x158EFC4", Offset = "0x158EFC4", Length = "0x8")]
		[Token(Token = "0x60012EC")]
		internal get { } //Length: 8
		[Address(RVA = "0x158EFCC", Offset = "0x158EFCC", Length = "0x8")]
		[Token(Token = "0x60012ED")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700052D")]
	private override bool System.Xml.IDtdInfo.HasDefaultAttributes
	{
		[Address(RVA = "0x1590690", Offset = "0x1590690", Length = "0x8")]
		[Token(Token = "0x60012FE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700052E")]
	private override bool System.Xml.IDtdInfo.HasNonCDataAttributes
	{
		[Address(RVA = "0x1590698", Offset = "0x1590698", Length = "0x8")]
		[Token(Token = "0x60012FF")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000530")]
	private override string System.Xml.IDtdInfo.InternalDtdSubset
	{
		[Address(RVA = "0x1590824", Offset = "0x1590824", Length = "0x8")]
		[Token(Token = "0x6001303")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700052F")]
	private override XmlQualifiedName System.Xml.IDtdInfo.Name
	{
		[Address(RVA = "0x159081C", Offset = "0x159081C", Length = "0x8")]
		[Token(Token = "0x6001302")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000528")]
	internal Dictionary<String, Boolean> TargetNamespaces
	{
		[Address(RVA = "0x158EFD4", Offset = "0x158EFD4", Length = "0x8")]
		[Token(Token = "0x60012EE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000524")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
	{
		[Address(RVA = "0x158EECC", Offset = "0x158EECC", Length = "0x8")]
		[Token(Token = "0x60012E9")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x158ED20", Offset = "0x158ED20", Length = "0x18C")]
	[Token(Token = "0x60012E4")]
	internal SchemaInfo() { }

	[Address(RVA = "0x158F68C", Offset = "0x158F68C", Length = "0xDDC")]
	[Token(Token = "0x60012FC")]
	internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler) { }

	[Address(RVA = "0x158F1D4", Offset = "0x158F1D4", Length = "0x58")]
	[Token(Token = "0x60012F8")]
	internal bool Contains(string ns) { }

	[Address(RVA = "0x1590468", Offset = "0x1590468", Length = "0x228")]
	[Token(Token = "0x60012FD")]
	internal void Finish() { }

	[Address(RVA = "0x158EFE4", Offset = "0x158EFE4", Length = "0x8")]
	[Token(Token = "0x60012F0")]
	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttributeDecls() { }

	[Address(RVA = "0x158EEAC", Offset = "0x158EEAC", Length = "0x8")]
	[Token(Token = "0x60012E5")]
	public XmlQualifiedName get_DocTypeName() { }

	[Address(RVA = "0x158EEC4", Offset = "0x158EEC4", Length = "0x8")]
	[Token(Token = "0x60012E8")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDecls() { }

	[Address(RVA = "0x158EFDC", Offset = "0x158EFDC", Length = "0x8")]
	[Token(Token = "0x60012EF")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDeclsByType() { }

	[Address(RVA = "0x158F064", Offset = "0x158F064", Length = "0x8")]
	[Token(Token = "0x60012F2")]
	internal int get_ErrorCount() { }

	[Address(RVA = "0x158EED4", Offset = "0x158EED4", Length = "0x78")]
	[Token(Token = "0x60012EA")]
	internal Dictionary<XmlQualifiedName, SchemaEntity> get_GeneralEntities() { }

	[Address(RVA = "0x158EFEC", Offset = "0x158EFEC", Length = "0x78")]
	[Token(Token = "0x60012F1")]
	internal Dictionary<String, SchemaNotation> get_Notations() { }

	[Address(RVA = "0x158EF4C", Offset = "0x158EF4C", Length = "0x78")]
	[Token(Token = "0x60012EB")]
	internal Dictionary<XmlQualifiedName, SchemaEntity> get_ParameterEntities() { }

	[Address(RVA = "0x158EFC4", Offset = "0x158EFC4", Length = "0x8")]
	[Token(Token = "0x60012EC")]
	internal SchemaType get_SchemaType() { }

	[Address(RVA = "0x158EFD4", Offset = "0x158EFD4", Length = "0x8")]
	[Token(Token = "0x60012EE")]
	internal Dictionary<String, Boolean> get_TargetNamespaces() { }

	[Address(RVA = "0x158EECC", Offset = "0x158EECC", Length = "0x8")]
	[Token(Token = "0x60012E9")]
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_UndeclaredElementDecls() { }

	[Address(RVA = "0x158F22C", Offset = "0x158F22C", Length = "0x14C")]
	[Token(Token = "0x60012F9")]
	internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname) { }

	[Address(RVA = "0x158F594", Offset = "0x158F594", Length = "0xF8")]
	[Token(Token = "0x60012FB")]
	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip) { }

	[Address(RVA = "0x158F378", Offset = "0x158F378", Length = "0x21C")]
	[Token(Token = "0x60012FA")]
	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState) { }

	[Address(RVA = "0x158F164", Offset = "0x158F164", Length = "0x18")]
	[Token(Token = "0x60012F6")]
	internal XmlSchemaElement GetElement(XmlQualifiedName qname) { }

	[Address(RVA = "0x158F074", Offset = "0x158F074", Length = "0x78")]
	[Token(Token = "0x60012F4")]
	internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname) { }

	[Address(RVA = "0x158F0EC", Offset = "0x158F0EC", Length = "0x78")]
	[Token(Token = "0x60012F5")]
	internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname) { }

	[Address(RVA = "0x158F17C", Offset = "0x158F17C", Length = "0x58")]
	[Token(Token = "0x60012F7")]
	internal bool HasSchema(string ns) { }

	[Address(RVA = "0x158EEB4", Offset = "0x158EEB4", Length = "0x8")]
	[Token(Token = "0x60012E6")]
	public void set_DocTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x158F06C", Offset = "0x158F06C", Length = "0x8")]
	[Token(Token = "0x60012F3")]
	internal void set_ErrorCount(int value) { }

	[Address(RVA = "0x158EEBC", Offset = "0x158EEBC", Length = "0x8")]
	[Token(Token = "0x60012E7")]
	internal void set_InternalDtdSubset(string value) { }

	[Address(RVA = "0x158EFCC", Offset = "0x158EFCC", Length = "0x8")]
	[Token(Token = "0x60012ED")]
	internal void set_SchemaType(SchemaType value) { }

	[Address(RVA = "0x1590690", Offset = "0x1590690", Length = "0x8")]
	[Token(Token = "0x60012FE")]
	private override bool System.Xml.IDtdInfo.get_HasDefaultAttributes() { }

	[Address(RVA = "0x1590698", Offset = "0x1590698", Length = "0x8")]
	[Token(Token = "0x60012FF")]
	private override bool System.Xml.IDtdInfo.get_HasNonCDataAttributes() { }

	[Address(RVA = "0x1590824", Offset = "0x1590824", Length = "0x8")]
	[Token(Token = "0x6001303")]
	private override string System.Xml.IDtdInfo.get_InternalDtdSubset() { }

	[Address(RVA = "0x159081C", Offset = "0x159081C", Length = "0x8")]
	[Token(Token = "0x6001302")]
	private override XmlQualifiedName System.Xml.IDtdInfo.get_Name() { }

	[Address(RVA = "0x15906A0", Offset = "0x15906A0", Length = "0xC8")]
	[Token(Token = "0x6001300")]
	private override IDtdAttributeListInfo System.Xml.IDtdInfo.LookupAttributeList(string prefix, string localName) { }

	[Address(RVA = "0x1590768", Offset = "0x1590768", Length = "0xB4")]
	[Token(Token = "0x6001301")]
	private override IDtdEntityInfo System.Xml.IDtdInfo.LookupEntity(string name) { }

}

