namespace System.Data;

[Token(Token = "0x2000094")]
internal sealed class XSDSchema : XMLSchema
{
	[Token(Token = "0x2000095")]
	private sealed class NameType : IComparable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002EE")]
		public readonly string name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002EF")]
		public readonly Type type; //Field offset: 0x18

		[Address(RVA = "0x14B9028", Offset = "0x14B9028", Length = "0x2C")]
		[Token(Token = "0x60007A0")]
		public NameType(string n, Type t) { }

		[Address(RVA = "0x14B9054", Offset = "0x14B9054", Length = "0x3C")]
		[Token(Token = "0x60007A1")]
		public override int CompareTo(object obj) { }

	}

	[Token(Token = "0x40002ED")]
	private static readonly NameType[] s_mapNameTypeXsd; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002DA")]
	private XmlSchemaSet _schemaSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002DB")]
	private XmlSchemaElement _dsElement; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002DC")]
	private DataSet _ds; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002DD")]
	private string _schemaName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002DE")]
	private ArrayList _columnExpressions; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002DF")]
	private Hashtable _constraintNodes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E0")]
	private ArrayList _refTables; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002E1")]
	private ArrayList _complexTypes; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002E2")]
	private XmlSchemaObjectCollection _annotations; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002E3")]
	private XmlSchemaObjectCollection _elements; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002E4")]
	private Hashtable _attributes; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002E5")]
	private Hashtable _elementsTable; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002E6")]
	private Hashtable _attributeGroups; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002E7")]
	private Hashtable _schemaTypes; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40002E8")]
	private Hashtable _expressions; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40002E9")]
	private Dictionary<DataTable, List`1<DataTable>> _tableDictionary; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002EA")]
	private Hashtable _udSimpleTypes; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40002EB")]
	private Hashtable _existingSimpleTypeMap; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002EC")]
	private bool _fromInference; //Field offset: 0xA0

	[Token(Token = "0x1700011A")]
	internal bool FromInference
	{
		[Address(RVA = "0x14A9DE4", Offset = "0x14A9DE4", Length = "0x8")]
		[Token(Token = "0x6000769")]
		internal get { } //Length: 8
		[Address(RVA = "0x14A9DEC", Offset = "0x14A9DEC", Length = "0x8")]
		[Token(Token = "0x600076A")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x14B8024", Offset = "0x14B8024", Length = "0x1004")]
	[Token(Token = "0x600079F")]
	private static XSDSchema() { }

	[Address(RVA = "0x14B801C", Offset = "0x14B801C", Length = "0x8")]
	[Token(Token = "0x600079E")]
	public XSDSchema() { }

	[Address(RVA = "0x14B79FC", Offset = "0x14B79FC", Length = "0x234")]
	[Token(Token = "0x6000797")]
	private void AddTablesToList(List<DataTable> tableList, DataTable dt) { }

	[Address(RVA = "0x14B45F4", Offset = "0x14B45F4", Length = "0x2A8")]
	[Token(Token = "0x6000783")]
	internal DataColumn[] BuildKey(XmlSchemaIdentityConstraint keyNode, DataTable table) { }

	[Address(RVA = "0x14A9DF4", Offset = "0x14A9DF4", Length = "0x88")]
	[Token(Token = "0x600076B")]
	private void CollectElementsAnnotations(XmlSchema schema) { }

	[Address(RVA = "0x14A9E7C", Offset = "0x14A9E7C", Length = "0x8FC")]
	[Token(Token = "0x600076C")]
	private void CollectElementsAnnotations(XmlSchema schema, ArrayList schemaList) { }

	[Address(RVA = "0x14ACA08", Offset = "0x14ACA08", Length = "0x210")]
	[Token(Token = "0x6000777")]
	private int DatasetElementCount(XmlSchemaObjectCollection elements) { }

	[Address(RVA = "0x14ACD70", Offset = "0x14ACD70", Length = "0x494")]
	[Token(Token = "0x6000778")]
	private XmlSchemaElement FindDatasetElement(XmlSchemaObjectCollection elements) { }

	[Address(RVA = "0x14B4478", Offset = "0x14B4478", Length = "0x17C")]
	[Token(Token = "0x6000782")]
	internal DataColumn FindField(DataTable table, string field) { }

	[Address(RVA = "0x14B7754", Offset = "0x14B7754", Length = "0xD4")]
	[Token(Token = "0x600078E")]
	private static NameType FindNameType(string name) { }

	[Address(RVA = "0x14AF030", Offset = "0x14AF030", Length = "0x2E4")]
	[Token(Token = "0x6000791")]
	internal XmlSchemaAnnotated FindTypeNode(XmlSchemaAnnotated node) { }

	[Address(RVA = "0x14A9DE4", Offset = "0x14A9DE4", Length = "0x8")]
	[Token(Token = "0x6000769")]
	internal bool get_FromInference() { }

	[Address(RVA = "0x14ACC18", Offset = "0x14ACC18", Length = "0x158")]
	[Token(Token = "0x6000784")]
	internal bool GetBooleanAttribute(XmlSchemaAnnotated element, string attrName, bool defVal) { }

	[Address(RVA = "0x14AB548", Offset = "0x14AB548", Length = "0xD8")]
	[Token(Token = "0x600078B")]
	internal string GetInstanceName(XmlSchemaAnnotated node) { }

	[Address(RVA = "0x14A1E4C", Offset = "0x14A1E4C", Length = "0x11C")]
	[Token(Token = "0x6000771")]
	internal static string GetMsdataAttribute(XmlSchemaAnnotated node, string ln) { }

	[Address(RVA = "0x14B7C30", Offset = "0x14B7C30", Length = "0x3EC")]
	[Token(Token = "0x6000799")]
	private string GetNamespaceFromPrefix(string prefix) { }

	[Address(RVA = "0x14AD204", Offset = "0x14AD204", Length = "0x120")]
	[Token(Token = "0x6000781")]
	internal XmlSchemaParticle GetParticle(XmlSchemaComplexType ct) { }

	[Address(RVA = "0x14AC57C", Offset = "0x14AC57C", Length = "0x220")]
	[Token(Token = "0x600077C")]
	internal XmlSchemaObjectCollection GetParticleItems(XmlSchemaParticle pt) { }

	[Address(RVA = "0x14B5D90", Offset = "0x14B5D90", Length = "0x3E4")]
	[Token(Token = "0x6000798")]
	private string GetPrefix(string ns) { }

	[Address(RVA = "0x14AEFB0", Offset = "0x14AEFB0", Length = "0x80")]
	[Token(Token = "0x6000785")]
	internal string GetStringAttribute(XmlSchemaAnnotated element, string attrName, string defVal) { }

	[Address(RVA = "0x14B5174", Offset = "0x14B5174", Length = "0x118")]
	[Token(Token = "0x600079B")]
	private string GetTableName(XmlSchemaIdentityConstraint key) { }

	[Address(RVA = "0x14B74F4", Offset = "0x14B74F4", Length = "0x184")]
	[Token(Token = "0x600079A")]
	private string GetTableNamespace(XmlSchemaIdentityConstraint key) { }

	[Address(RVA = "0x14B2050", Offset = "0x14B2050", Length = "0x9C0")]
	[Token(Token = "0x6000794")]
	internal void HandleAttributeColumn(XmlSchemaAttribute attrib, DataTable table, bool isBase) { }

	[Address(RVA = "0x14B2A10", Offset = "0x14B2A10", Length = "0x384")]
	[Token(Token = "0x600077F")]
	private void HandleAttributeGroup(XmlSchemaAttributeGroup attributeGroup, DataTable table, bool isBase) { }

	[Address(RVA = "0x14B1D94", Offset = "0x14B1D94", Length = "0x2BC")]
	[Token(Token = "0x600077E")]
	internal void HandleAttributes(XmlSchemaObjectCollection attributes, DataTable table, bool isBase) { }

	[Address(RVA = "0x14AB030", Offset = "0x14AB030", Length = "0x1F0")]
	[Token(Token = "0x6000770")]
	private void HandleColumnExpression(object instance, XmlAttribute[] attrs) { }

	[Address(RVA = "0x14B2D94", Offset = "0x14B2D94", Length = "0x5EC")]
	[Token(Token = "0x6000780")]
	internal void HandleComplexType(XmlSchemaComplexType ct, DataTable table, ArrayList tableChildren, bool isNillable) { }

	[Address(RVA = "0x14B528C", Offset = "0x14B528C", Length = "0x430")]
	[Token(Token = "0x6000789")]
	internal void HandleConstraint(XmlSchemaIdentityConstraint keyNode) { }

	[Address(RVA = "0x14AF48C", Offset = "0x14AF48C", Length = "0x1118")]
	[Token(Token = "0x6000796")]
	internal void HandleDataSet(XmlSchemaElement node, bool isNewDataSet) { }

	[Address(RVA = "0x14B1184", Offset = "0x14B1184", Length = "0xC10")]
	[Token(Token = "0x6000795")]
	internal void HandleElementColumn(XmlSchemaElement elem, DataTable table, bool isBase) { }

	[Address(RVA = "0x14B4A0C", Offset = "0x14B4A0C", Length = "0x768")]
	[Token(Token = "0x6000788")]
	internal void HandleKeyref(XmlSchemaKeyref keyref) { }

	[Address(RVA = "0x14B0888", Offset = "0x14B0888", Length = "0x8FC")]
	[Token(Token = "0x600077D")]
	internal void HandleParticle(XmlSchemaParticle pt, DataTable table, ArrayList tableChildren, bool isBase) { }

	[Address(RVA = "0x14AB464", Offset = "0x14AB464", Length = "0xE4")]
	[Token(Token = "0x6000773")]
	internal void HandleRefTableProperties(ArrayList RefTables, XmlSchemaElement element) { }

	[Address(RVA = "0x14AB620", Offset = "0x14AB620", Length = "0x7F8")]
	[Token(Token = "0x6000774")]
	internal void HandleRelation(XmlElement node, bool fNested) { }

	[Address(RVA = "0x14B05A4", Offset = "0x14B05A4", Length = "0x2E4")]
	[Token(Token = "0x600077B")]
	private void HandleRelations(XmlSchemaAnnotation ann, bool fNested) { }

	[Address(RVA = "0x14B3380", Offset = "0x14B3380", Length = "0x774")]
	[Token(Token = "0x6000793")]
	internal void HandleSimpleContentColumn(string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable) { }

	[Address(RVA = "0x14B3AF4", Offset = "0x14B3AF4", Length = "0x984")]
	[Token(Token = "0x6000792")]
	internal void HandleSimpleTypeSimpleContentColumn(XmlSchemaSimpleType typeNode, string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable) { }

	[Address(RVA = "0x14AF314", Offset = "0x14AF314", Length = "0x178")]
	[Token(Token = "0x600079D")]
	internal DataTable HandleTable(XmlSchemaElement node) { }

	[Address(RVA = "0x14ABE18", Offset = "0x14ABE18", Length = "0x240")]
	[Token(Token = "0x6000775")]
	private bool HasAttributes(XmlSchemaObjectCollection attributes) { }

	[Address(RVA = "0x14B56BC", Offset = "0x14B56BC", Length = "0x6D4")]
	[Token(Token = "0x600078A")]
	internal DataTable InstantiateSimpleTable(XmlSchemaElement node) { }

	[Address(RVA = "0x14B6174", Offset = "0x14B6174", Length = "0x1380")]
	[Token(Token = "0x600078C")]
	internal DataTable InstantiateTable(XmlSchemaElement node, XmlSchemaComplexType typeNode, bool isRef) { }

	[Address(RVA = "0x14AC058", Offset = "0x14AC058", Length = "0x524")]
	[Token(Token = "0x6000776")]
	private bool IsDatasetParticle(XmlSchemaParticle pt) { }

	[Address(RVA = "0x14AC79C", Offset = "0x14AC79C", Length = "0x26C")]
	[Token(Token = "0x600079C")]
	internal bool IsTable(XmlSchemaElement node) { }

	[Address(RVA = "0x14B798C", Offset = "0x14B798C", Length = "0x70")]
	[Token(Token = "0x6000790")]
	internal static bool IsXsdType(string name) { }

	[Address(RVA = "0x14AD340", Offset = "0x14AD340", Length = "0x1C70")]
	[Token(Token = "0x600077A")]
	public void LoadSchema(XmlSchemaSet schemaSet, DataSet ds) { }

	[Address(RVA = "0x14AD324", Offset = "0x14AD324", Length = "0x1C")]
	[Token(Token = "0x6000779")]
	public void LoadSchema(XmlSchemaSet schemaSet, DataTable dt) { }

	[Address(RVA = "0x14B7828", Offset = "0x14B7828", Length = "0x164")]
	[Token(Token = "0x600078F")]
	private Type ParseDataType(string dt) { }

	[Address(RVA = "0x14A2098", Offset = "0x14A2098", Length = "0x7C")]
	[Token(Token = "0x600076D")]
	internal static string QualifiedName(string name) { }

	[Address(RVA = "0x14A9DEC", Offset = "0x14A9DEC", Length = "0x8")]
	[Token(Token = "0x600076A")]
	internal void set_FromInference(bool value) { }

	[Address(RVA = "0x14AACA0", Offset = "0x14AACA0", Length = "0x390")]
	[Token(Token = "0x600076F")]
	private static void SetExtProperties(object instance, XmlAttribute[] attrs) { }

	[Address(RVA = "0x14AB220", Offset = "0x14AB220", Length = "0x244")]
	[Token(Token = "0x6000772")]
	private static void SetExtProperties(object instance, XmlAttributeCollection attrs) { }

	[Address(RVA = "0x14AA778", Offset = "0x14AA778", Length = "0x528")]
	[Token(Token = "0x600076E")]
	internal static void SetProperties(object instance, XmlAttribute[] attrs) { }

	[Address(RVA = "0x14B489C", Offset = "0x14B489C", Length = "0x84")]
	[Token(Token = "0x6000786")]
	internal static AcceptRejectRule TranslateAcceptRejectRule(string strRule) { }

	[Address(RVA = "0x14B4920", Offset = "0x14B4920", Length = "0xEC")]
	[Token(Token = "0x6000787")]
	internal static Rule TranslateRule(string strRule) { }

	[Address(RVA = "0x14B7678", Offset = "0x14B7678", Length = "0xDC")]
	[Token(Token = "0x600078D")]
	public static Type XsdtoClr(string xsdTypeName) { }

}

