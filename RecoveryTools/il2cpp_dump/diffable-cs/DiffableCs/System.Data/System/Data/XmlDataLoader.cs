namespace System.Data;

[Token(Token = "0x2000097")]
internal sealed class XmlDataLoader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002F1")]
	private DataSet _dataSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002F2")]
	private XmlToDatasetMap _nodeToSchemaMap; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002F3")]
	private Hashtable _nodeToRowMap; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002F4")]
	private Stack _childRowsStack; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002F5")]
	private Hashtable _htableExcludedNS; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002F6")]
	private bool _fIsXdr; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40002F7")]
	internal bool _isDiffgram; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002F8")]
	private XmlElement _topMostNode; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002F9")]
	private bool _ignoreSchema; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002FA")]
	private DataTable _dataTable; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002FB")]
	private bool _isTableLevel; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40002FC")]
	private bool _fromInference; //Field offset: 0x59
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002FD")]
	private XmlReader _dataReader; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002FE")]
	private object _XSD_XMLNS_NS; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002FF")]
	private object _XDR_SCHEMA; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000300")]
	private object _XDRNS; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000301")]
	private object _SQL_SYNC; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000302")]
	private object _UPDGNS; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000303")]
	private object _XSD_SCHEMA; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000304")]
	private object _XSDNS; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000305")]
	private object _DFFNS; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000306")]
	private object _MSDNS; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000307")]
	private object _DIFFID; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000308")]
	private object _HASCHANGES; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000309")]
	private object _ROWORDER; //Field offset: 0xC0

	[Token(Token = "0x1700011B")]
	internal bool FromInference
	{
		[Address(RVA = "0x14B962C", Offset = "0x14B962C", Length = "0x8")]
		[Token(Token = "0x60007A9")]
		internal get { } //Length: 8
		[Address(RVA = "0x14B9634", Offset = "0x14B9634", Length = "0x8")]
		[Token(Token = "0x60007AA")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x14B9344", Offset = "0x14B9344", Length = "0x94")]
	[Token(Token = "0x60007A5")]
	internal XmlDataLoader(DataSet dataset, bool IsXdr, bool ignoreSchema) { }

	[Address(RVA = "0x14B93D8", Offset = "0x14B93D8", Length = "0xD4")]
	[Token(Token = "0x60007A6")]
	internal XmlDataLoader(DataSet dataset, bool IsXdr, XmlElement topNode, bool ignoreSchema) { }

	[Address(RVA = "0x14B94AC", Offset = "0x14B94AC", Length = "0xA0")]
	[Token(Token = "0x60007A7")]
	internal XmlDataLoader(DataTable datatable, bool IsXdr, bool ignoreSchema) { }

	[Address(RVA = "0x14B954C", Offset = "0x14B954C", Length = "0xE0")]
	[Token(Token = "0x60007A8")]
	internal XmlDataLoader(DataTable datatable, bool IsXdr, XmlElement topNode, bool ignoreSchema) { }

	[Address(RVA = "0x14B963C", Offset = "0x14B963C", Length = "0x15C")]
	[Token(Token = "0x60007AB")]
	private void AttachRows(DataRow parentRow, XmlNode parentElement) { }

	[Address(RVA = "0x14B9830", Offset = "0x14B9830", Length = "0xF4")]
	[Token(Token = "0x60007AC")]
	private int CountNonNSAttributes(XmlNode node) { }

	[Address(RVA = "0x14B9E5C", Offset = "0x14B9E5C", Length = "0xE8")]
	[Token(Token = "0x60007B1")]
	internal bool FColumnElement(XmlElement e) { }

	[Address(RVA = "0x14B9924", Offset = "0x14B9924", Length = "0x8C")]
	[Token(Token = "0x60007B2")]
	private bool FExcludedNamespace(string ns) { }

	[Address(RVA = "0x14B9F44", Offset = "0x14B9F44", Length = "0xE0")]
	[Token(Token = "0x60007B3")]
	private bool FIgnoreNamespace(XmlNode node) { }

	[Address(RVA = "0x14BA204", Offset = "0x14BA204", Length = "0x88")]
	[Token(Token = "0x60007B4")]
	private bool FIgnoreNamespace(XmlReader node) { }

	[Address(RVA = "0x14B962C", Offset = "0x14B962C", Length = "0x8")]
	[Token(Token = "0x60007A9")]
	internal bool get_FromInference() { }

	[Address(RVA = "0x14B9BC8", Offset = "0x14B9BC8", Length = "0x1D0")]
	[Token(Token = "0x60007AE")]
	private string GetInitialTextFromNodes(ref XmlNode n) { }

	[Address(RVA = "0x14B9798", Offset = "0x14B9798", Length = "0x98")]
	[Token(Token = "0x60007B0")]
	internal DataRow GetRowFromElement(XmlElement e) { }

	[Address(RVA = "0x14B9D98", Offset = "0x14B9D98", Length = "0x94")]
	[Token(Token = "0x60007AF")]
	private DataColumn GetTextOnlyColumn(DataRow row) { }

	[Address(RVA = "0x14B99B0", Offset = "0x14B99B0", Length = "0x1C4")]
	[Token(Token = "0x60007AD")]
	private string GetValueForTextOnlyColums(XmlNode n) { }

	[Address(RVA = "0x14BB644", Offset = "0x14BB644", Length = "0x27C")]
	[Token(Token = "0x60007BB")]
	private void InitNameTable() { }

	[Address(RVA = "0x14B9B74", Offset = "0x14B9B74", Length = "0x54")]
	[Token(Token = "0x60007B5")]
	internal bool IsTextLikeNode(XmlNodeType n) { }

	[Address(RVA = "0x14B9E2C", Offset = "0x14B9E2C", Length = "0x30")]
	[Token(Token = "0x60007B6")]
	internal bool IsTextOnly(DataColumn c) { }

	[Address(RVA = "0x14BD5F8", Offset = "0x14BD5F8", Length = "0x900")]
	[Token(Token = "0x60007BF")]
	private void LoadColumn(DataColumn column, Object[] foundColumns) { }

	[Address(RVA = "0x14BA28C", Offset = "0x14BA28C", Length = "0x2EC")]
	[Token(Token = "0x60007B7")]
	internal void LoadData(XmlDocument xdoc) { }

	[Address(RVA = "0x14BB8C0", Offset = "0x14BB8C0", Length = "0x338")]
	[Token(Token = "0x60007BC")]
	internal void LoadData(XmlReader reader) { }

	[Address(RVA = "0x14BA6C8", Offset = "0x14BA6C8", Length = "0xBD0")]
	[Token(Token = "0x60007B8")]
	private void LoadRowData(DataRow row, XmlElement rowElement) { }

	[Address(RVA = "0x14BB298", Offset = "0x14BB298", Length = "0x33C")]
	[Token(Token = "0x60007B9")]
	private void LoadRows(DataRow parentRow, XmlNode parentElement) { }

	[Address(RVA = "0x14BC81C", Offset = "0x14BC81C", Length = "0xCC0")]
	[Token(Token = "0x60007BE")]
	private void LoadTable(DataTable table, bool isNested) { }

	[Address(RVA = "0x14BBC60", Offset = "0x14BBC60", Length = "0x8E8")]
	[Token(Token = "0x60007BD")]
	private void LoadTopMostTable(DataTable table) { }

	[Address(RVA = "0x14BC608", Offset = "0x14BC608", Length = "0x214")]
	[Token(Token = "0x60007C0")]
	private bool ProcessXsdSchema() { }

	[Address(RVA = "0x14B9634", Offset = "0x14B9634", Length = "0x8")]
	[Token(Token = "0x60007AA")]
	internal void set_FromInference(bool value) { }

	[Address(RVA = "0x14BB5D4", Offset = "0x14BB5D4", Length = "0x48")]
	[Token(Token = "0x60007BA")]
	private void SetRowValueFromXmlText(DataRow row, DataColumn col, string xmlText) { }

}

