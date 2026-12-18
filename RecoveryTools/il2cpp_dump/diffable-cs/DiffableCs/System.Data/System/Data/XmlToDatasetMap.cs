namespace System.Data;

[Token(Token = "0x2000099")]
internal sealed class XmlToDatasetMap
{
	[Token(Token = "0x200009C")]
	private sealed class TableSchemaInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000317")]
		public DataTable TableSchema; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000318")]
		public XmlNodeIdHashtable ColumnsSchemaMap; //Field offset: 0x18

		[Address(RVA = "0x14BFD60", Offset = "0x14BFD60", Length = "0x90")]
		[Token(Token = "0x60007DC")]
		public TableSchemaInfo(DataTable tableSchema) { }

	}

	[Token(Token = "0x200009A")]
	private sealed class XmlNodeIdentety
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000314")]
		public string LocalName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000315")]
		public string NamespaceURI; //Field offset: 0x18

		[Address(RVA = "0x14BFDF0", Offset = "0x14BFDF0", Length = "0x2C")]
		[Token(Token = "0x60007D4")]
		public XmlNodeIdentety(string localName, string namespaceURI) { }

		[Address(RVA = "0x14C0A24", Offset = "0x14C0A24", Length = "0x9C")]
		[Token(Token = "0x60007D6")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x14C0A08", Offset = "0x14C0A08", Length = "0x1C")]
		[Token(Token = "0x60007D5")]
		public virtual int GetHashCode() { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x200009B")]
	public sealed class XmlNodeIdHashtable : Hashtable
	{
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000316")]
		private XmlNodeIdentety _id; //Field offset: 0x50

		[Token(Token = "0x1700011C")]
		public object Item
		{
			[Address(RVA = "0x14C0874", Offset = "0x14C0874", Length = "0x78")]
			[Token(Token = "0x60007D8")]
			 get { } //Length: 120
		}

		[Token(Token = "0x1700011D")]
		public object Item
		{
			[Address(RVA = "0x14C0998", Offset = "0x14C0998", Length = "0x70")]
			[Token(Token = "0x60007D9")]
			 get { } //Length: 112
		}

		[Token(Token = "0x1700011E")]
		public object Item
		{
			[Address(RVA = "0x14C0928", Offset = "0x14C0928", Length = "0x70")]
			[Token(Token = "0x60007DA")]
			 get { } //Length: 112
		}

		[Token(Token = "0x1700011F")]
		public object Item
		{
			[Address(RVA = "0x14C08EC", Offset = "0x14C08EC", Length = "0x3C")]
			[Token(Token = "0x60007DB")]
			 get { } //Length: 60
		}

		[Address(RVA = "0x14C03C4", Offset = "0x14C03C4", Length = "0x88")]
		[Token(Token = "0x60007D7")]
		public XmlNodeIdHashtable(int capacity) { }

		[Address(RVA = "0x14C0874", Offset = "0x14C0874", Length = "0x78")]
		[Token(Token = "0x60007D8")]
		public object get_Item(XmlNode node) { }

		[Address(RVA = "0x14C0998", Offset = "0x14C0998", Length = "0x70")]
		[Token(Token = "0x60007D9")]
		public object get_Item(XmlReader dataReader) { }

		[Address(RVA = "0x14C0928", Offset = "0x14C0928", Length = "0x70")]
		[Token(Token = "0x60007DA")]
		public object get_Item(DataTable table) { }

		[Address(RVA = "0x14C08EC", Offset = "0x14C08EC", Length = "0x3C")]
		[Token(Token = "0x60007DB")]
		public object get_Item(string name) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000312")]
	private XmlNodeIdHashtable _tableSchemaMap; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000313")]
	private TableSchemaInfo _lastTableSchemaInfo; //Field offset: 0x18

	[Address(RVA = "0x14BA5AC", Offset = "0x14BA5AC", Length = "0x34")]
	[Token(Token = "0x60007C1")]
	public XmlToDatasetMap(DataSet dataSet, XmlNameTable nameTable) { }

	[Address(RVA = "0x14BBBF8", Offset = "0x14BBBF8", Length = "0x34")]
	[Token(Token = "0x60007C2")]
	public XmlToDatasetMap(XmlNameTable nameTable, DataSet dataSet) { }

	[Address(RVA = "0x14BA578", Offset = "0x14BA578", Length = "0x34")]
	[Token(Token = "0x60007C3")]
	public XmlToDatasetMap(DataTable dataTable, XmlNameTable nameTable) { }

	[Address(RVA = "0x14BBC2C", Offset = "0x14BBC2C", Length = "0x34")]
	[Token(Token = "0x60007C4")]
	public XmlToDatasetMap(XmlNameTable nameTable, DataTable dataTable) { }

	[Address(RVA = "0x14BFF8C", Offset = "0x14BFF8C", Length = "0x130")]
	[Token(Token = "0x60007C8")]
	private bool AddColumnSchema(DataColumn col, XmlNameTable nameTable, XmlNodeIdHashtable columns) { }

	[Address(RVA = "0x14C0218", Offset = "0x14C0218", Length = "0x1AC")]
	[Token(Token = "0x60007C9")]
	private bool AddColumnSchema(XmlNameTable nameTable, DataColumn col, XmlNodeIdHashtable columns) { }

	[Address(RVA = "0x14BFC40", Offset = "0x14BFC40", Length = "0x120")]
	[Token(Token = "0x60007C6")]
	private TableSchemaInfo AddTableSchema(DataTable table, XmlNameTable nameTable) { }

	[Address(RVA = "0x14BFE1C", Offset = "0x14BFE1C", Length = "0x170")]
	[Token(Token = "0x60007C7")]
	private TableSchemaInfo AddTableSchema(XmlNameTable nameTable, DataTable table) { }

	[Address(RVA = "0x14BF220", Offset = "0x14BF220", Length = "0xA20")]
	[Token(Token = "0x60007CD")]
	private void BuildIdentityMap(XmlNameTable nameTable, DataTable dataTable) { }

	[Address(RVA = "0x14BEEF8", Offset = "0x14BEEF8", Length = "0x328")]
	[Token(Token = "0x60007CC")]
	private void BuildIdentityMap(DataTable dataTable, XmlNameTable nameTable) { }

	[Address(RVA = "0x14BDEF8", Offset = "0x14BDEF8", Length = "0x5A8")]
	[Token(Token = "0x60007CA")]
	private void BuildIdentityMap(DataSet dataSet, XmlNameTable nameTable) { }

	[Address(RVA = "0x14BE4A0", Offset = "0x14BE4A0", Length = "0xA58")]
	[Token(Token = "0x60007CB")]
	private void BuildIdentityMap(XmlNameTable nameTable, DataSet dataSet) { }

	[Address(RVA = "0x14BA024", Offset = "0x14BA024", Length = "0x1E0")]
	[Token(Token = "0x60007CF")]
	public object GetColumnSchema(XmlNode node, bool fIgnoreNamespace) { }

	[Address(RVA = "0x14BD4DC", Offset = "0x14BD4DC", Length = "0x11C")]
	[Token(Token = "0x60007D0")]
	public object GetColumnSchema(DataTable table, XmlReader dataReader, bool fIgnoreNamespace) { }

	[Address(RVA = "0x14BA5E0", Offset = "0x14BA5E0", Length = "0xE8")]
	[Token(Token = "0x60007D1")]
	public object GetSchemaForNode(XmlNode node, bool fIgnoreNamespace) { }

	[Address(RVA = "0x14C044C", Offset = "0x14C044C", Length = "0x428")]
	[Token(Token = "0x60007CE")]
	private ArrayList GetSelfAndDescendants(DataTable dt) { }

	[Address(RVA = "0x14BC548", Offset = "0x14BC548", Length = "0xC0")]
	[Token(Token = "0x60007D2")]
	public DataTable GetTableForNode(XmlReader node, bool fIgnoreNamespace) { }

	[Address(RVA = "0x14C00BC", Offset = "0x14C00BC", Length = "0x15C")]
	[Token(Token = "0x60007D3")]
	private void HandleSpecialColumn(DataColumn col, XmlNameTable nameTable, XmlNodeIdHashtable columns) { }

	[Address(RVA = "0x14BB61C", Offset = "0x14BB61C", Length = "0x28")]
	[Token(Token = "0x60007C5")]
	internal static bool IsMappedColumn(DataColumn c) { }

}

