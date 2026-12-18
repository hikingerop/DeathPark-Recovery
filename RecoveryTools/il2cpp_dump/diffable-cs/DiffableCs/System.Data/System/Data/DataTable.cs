namespace System.Data;

[DefaultEvent("RowChanging")]
[DefaultProperty("TableName")]
[DesignTimeVisible(False)]
[Token(Token = "0x2000019")]
[ToolboxItem(False)]
[XmlSchemaProvider("GetDataTableSchema")]
public class DataTable : MarshalByValueComponent, ISerializable, IXmlSerializable
{
	[Token(Token = "0x200001B")]
	public struct DSRowDiffIdUsageSection
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009A")]
		private DataSet _targetDS; //Field offset: 0x0

		[Address(RVA = "0x1464CCC", Offset = "0x1464CCC", Length = "0x70")]
		[Token(Token = "0x60002E6")]
		internal void Prepare(DataSet ds) { }

	}

	[Token(Token = "0x200001A")]
	public struct RowDiffIdUsageSection
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000099")]
		private DataTable _targetTable; //Field offset: 0x0

		[Address(RVA = "0x14683E0", Offset = "0x14683E0", Length = "0x18")]
		[Token(Token = "0x60002E5")]
		internal void Prepare(DataTable table) { }

	}

	[Token(Token = "0x4000097")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000050")]
	private DataSet _dataSet; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000051")]
	private DataView _defaultView; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000052")]
	internal long _nextRowID; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000053")]
	internal readonly DataRowCollection _rowCollection; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000054")]
	internal readonly DataColumnCollection _columnCollection; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000055")]
	private readonly ConstraintCollection _constraintCollection; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000056")]
	private int _elementColumnCount; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000057")]
	internal DataRelationCollection _parentRelationsCollection; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000058")]
	internal DataRelationCollection _childRelationsCollection; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000059")]
	internal readonly RecordManager _recordManager; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400005A")]
	internal readonly List<Index> _indexes; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400005B")]
	private List<Index> _shadowIndexes; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400005C")]
	private int _shadowCount; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400005D")]
	internal PropertyCollection _extendedProperties; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400005E")]
	private string _tableName; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400005F")]
	internal string _tableNamespace; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000060")]
	private string _tablePrefix; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000061")]
	internal DataExpression _displayExpression; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000062")]
	internal bool _fNestedInDataset; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000063")]
	private CultureInfo _culture; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000064")]
	private bool _cultureUserSet; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000065")]
	private CompareInfo _compareInfo; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000066")]
	private CompareOptions _compareFlags; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000067")]
	private IFormatProvider _formatProvider; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000068")]
	private StringComparer _hashCodeProvider; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000069")]
	private bool _caseSensitive; //Field offset: 0xE8
	[FieldOffset(Offset = "0xE9")]
	[Token(Token = "0x400006A")]
	private bool _caseSensitiveUserSet; //Field offset: 0xE9
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400006B")]
	internal string _encodedTableName; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400006C")]
	internal DataColumn _xmlText; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400006D")]
	internal DataColumn _colUnique; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400006E")]
	internal decimal _minOccurs; //Field offset: 0x108
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x400006F")]
	internal decimal _maxOccurs; //Field offset: 0x118
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000070")]
	internal bool _repeatableElement; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000071")]
	private object _typeName; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000072")]
	internal UniqueConstraint _primaryKey; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000073")]
	internal IndexField[] _primaryIndex; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000074")]
	private DataColumn[] _delayedSetPrimaryKey; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000075")]
	private Index _loadIndex; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000076")]
	private Index _loadIndexwithOriginalAdded; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000077")]
	private Index _loadIndexwithCurrentDeleted; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000078")]
	private int _suspendIndexEvents; //Field offset: 0x168
	[FieldOffset(Offset = "0x16C")]
	[Token(Token = "0x4000079")]
	private bool _inDataLoad; //Field offset: 0x16C
	[FieldOffset(Offset = "0x16D")]
	[Token(Token = "0x400007A")]
	private bool _schemaLoading; //Field offset: 0x16D
	[FieldOffset(Offset = "0x16E")]
	[Token(Token = "0x400007B")]
	private bool _enforceConstraints; //Field offset: 0x16E
	[FieldOffset(Offset = "0x16F")]
	[Token(Token = "0x400007C")]
	internal bool _suspendEnforceConstraints; //Field offset: 0x16F
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x400007D")]
	protected private bool fInitInProgress; //Field offset: 0x170
	[FieldOffset(Offset = "0x171")]
	[Token(Token = "0x400007E")]
	private bool _inLoad; //Field offset: 0x171
	[FieldOffset(Offset = "0x172")]
	[Token(Token = "0x400007F")]
	internal bool _fInLoadDiffgram; //Field offset: 0x172
	[FieldOffset(Offset = "0x173")]
	[Token(Token = "0x4000080")]
	private byte _isTypedDataTable; //Field offset: 0x173
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000081")]
	private DataRow[] _emptyDataRowArray; //Field offset: 0x178
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000082")]
	private PropertyDescriptorCollection _propertyDescriptorCollectionCache; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x4000083")]
	private DataRelation[] _nestedParentRelations; //Field offset: 0x188
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000084")]
	internal List<DataColumn> _dependentColumns; //Field offset: 0x190
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000085")]
	private bool _mergingData; //Field offset: 0x198
	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x4000086")]
	private DataRowChangeEventHandler _onRowChangedDelegate; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000087")]
	private DataRowChangeEventHandler _onRowChangingDelegate; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000088")]
	private DataRowChangeEventHandler _onRowDeletingDelegate; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000089")]
	private DataRowChangeEventHandler _onRowDeletedDelegate; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x400008A")]
	private DataColumnChangeEventHandler _onColumnChangedDelegate; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x400008B")]
	private DataColumnChangeEventHandler _onColumnChangingDelegate; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x400008C")]
	private DataTableClearEventHandler _onTableClearingDelegate; //Field offset: 0x1D0
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x400008D")]
	private DataTableClearEventHandler _onTableClearedDelegate; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x400008E")]
	private DataTableNewRowEventHandler _onTableNewRowDelegate; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x400008F")]
	private PropertyChangedEventHandler _onPropertyChangingDelegate; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000090")]
	private readonly DataRowBuilder _rowBuilder; //Field offset: 0x1F0
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000091")]
	internal readonly List<DataView> _delayedViews; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x4000092")]
	private readonly List<DataViewListener> _dataViewListeners; //Field offset: 0x200
	[FieldOffset(Offset = "0x208")]
	[Token(Token = "0x4000093")]
	internal Hashtable _rowDiffId; //Field offset: 0x208
	[FieldOffset(Offset = "0x210")]
	[Token(Token = "0x4000094")]
	internal readonly ReaderWriterLockSlim _indexesLock; //Field offset: 0x210
	[FieldOffset(Offset = "0x218")]
	[Token(Token = "0x4000095")]
	internal int _ukColumnPositionForInference; //Field offset: 0x218
	[FieldOffset(Offset = "0x21C")]
	[Token(Token = "0x4000096")]
	private SerializationFormat _remotingFormat; //Field offset: 0x21C
	[FieldOffset(Offset = "0x220")]
	[Token(Token = "0x4000098")]
	private readonly int _objectID; //Field offset: 0x220

	[Token(Token = "0x17000047")]
	internal bool AreIndexEventsSuspended
	{
		[Address(RVA = "0x143F76C", Offset = "0x143F76C", Length = "0x10")]
		[Token(Token = "0x6000228")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000046")]
	public bool CaseSensitive
	{
		[Address(RVA = "0x143F6C4", Offset = "0x143F6C4", Length = "0x8")]
		[Token(Token = "0x6000226")]
		 get { } //Length: 8
		[Address(RVA = "0x143F6CC", Offset = "0x143F6CC", Length = "0xA0")]
		[Token(Token = "0x6000227")]
		 set { } //Length: 160
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x1700004D")]
	public DataRelationCollection ChildRelations
	{
		[Address(RVA = "0x1440178", Offset = "0x1440178", Length = "0x6C")]
		[Token(Token = "0x6000234")]
		 get { } //Length: 108
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	[Token(Token = "0x1700004E")]
	public DataColumnCollection Columns
	{
		[Address(RVA = "0x14401E4", Offset = "0x14401E4", Length = "0x8")]
		[Token(Token = "0x6000235")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	private CompareInfo CompareInfo
	{
		[Address(RVA = "0x14401EC", Offset = "0x14401EC", Length = "0x34")]
		[Token(Token = "0x6000236")]
		private get { } //Length: 52
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	[Token(Token = "0x17000050")]
	public ConstraintCollection Constraints
	{
		[Address(RVA = "0x1440220", Offset = "0x1440220", Length = "0x8")]
		[Token(Token = "0x6000237")]
		 get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000051")]
	public DataSet DataSet
	{
		[Address(RVA = "0x1440240", Offset = "0x1440240", Length = "0x8")]
		[Token(Token = "0x6000239")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000052")]
	internal string DisplayExpressionInternal
	{
		[Address(RVA = "0x14402F4", Offset = "0x14402F4", Length = "0x28")]
		[Token(Token = "0x600023B")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700005A")]
	internal int ElementColumnCount
	{
		[Address(RVA = "0x1440E74", Offset = "0x1440E74", Length = "0x8")]
		[Token(Token = "0x600024A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1440E7C", Offset = "0x1440E7C", Length = "0x40")]
		[Token(Token = "0x600024B")]
		internal set { } //Length: 64
	}

	[Token(Token = "0x17000063")]
	internal string EncodedTableName
	{
		[Address(RVA = "0x1441F9C", Offset = "0x1441F9C", Length = "0x6C")]
		[Token(Token = "0x6000259")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x17000053")]
	internal bool EnforceConstraints
	{
		[Address(RVA = "0x144031C", Offset = "0x144031C", Length = "0x30")]
		[Token(Token = "0x600023C")]
		internal get { } //Length: 48
		[Address(RVA = "0x144034C", Offset = "0x144034C", Length = "0x44")]
		[Token(Token = "0x600023D")]
		internal set { } //Length: 68
	}

	[Browsable(False)]
	[Token(Token = "0x17000055")]
	public PropertyCollection ExtendedProperties
	{
		[Address(RVA = "0x143CD04", Offset = "0x143CD04", Length = "0x64")]
		[Token(Token = "0x6000241")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000056")]
	internal IFormatProvider FormatProvider
	{
		[Address(RVA = "0x1440918", Offset = "0x1440918", Length = "0x90")]
		[Token(Token = "0x6000242")]
		internal get { } //Length: 144
	}

	[Token(Token = "0x17000048")]
	private bool IsTypedDataTable
	{
		[Address(RVA = "0x143FC34", Offset = "0x143FC34", Length = "0xB4")]
		[Token(Token = "0x600022B")]
		private get { } //Length: 180
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x1700004A")]
	internal List<Index> LiveIndexes
	{
		[Address(RVA = "0x1440044", Offset = "0x1440044", Length = "0xBC")]
		[Token(Token = "0x600022F")]
		internal get { } //Length: 188
	}

	[Token(Token = "0x17000057")]
	public CultureInfo Locale
	{
		[Address(RVA = "0x14409A8", Offset = "0x14409A8", Length = "0x8")]
		[Token(Token = "0x6000243")]
		 get { } //Length: 8
		[Address(RVA = "0x14409B0", Offset = "0x14409B0", Length = "0x39C")]
		[Token(Token = "0x6000244")]
		 set { } //Length: 924
	}

	[Token(Token = "0x17000067")]
	internal decimal MaxOccurs
	{
		[Address(RVA = "0x1443448", Offset = "0x1443448", Length = "0xC")]
		[Token(Token = "0x6000266")]
		internal get { } //Length: 12
		[Address(RVA = "0x1443454", Offset = "0x1443454", Length = "0x8")]
		[Token(Token = "0x6000267")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005C")]
	internal bool MergingData
	{
		[Address(RVA = "0x1440EBC", Offset = "0x1440EBC", Length = "0x8")]
		[Token(Token = "0x600024D")]
		internal get { } //Length: 8
		[Address(RVA = "0x1440EC4", Offset = "0x1440EC4", Length = "0x8")]
		[Token(Token = "0x600024E")]
		internal set { } //Length: 8
	}

	[DefaultValue(50)]
	[Token(Token = "0x17000058")]
	public int MinimumCapacity
	{
		[Address(RVA = "0x1440E44", Offset = "0x1440E44", Length = "0x18")]
		[Token(Token = "0x6000247")]
		 get { } //Length: 24
		[Address(RVA = "0x143E20C", Offset = "0x143E20C", Length = "0x28")]
		[Token(Token = "0x6000248")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000068")]
	internal decimal MinOccurs
	{
		[Address(RVA = "0x144345C", Offset = "0x144345C", Length = "0xC")]
		[Token(Token = "0x6000268")]
		internal get { } //Length: 12
		[Address(RVA = "0x1443468", Offset = "0x1443468", Length = "0x8")]
		[Token(Token = "0x6000269")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000064")]
	public string Namespace
	{
		[Address(RVA = "0x143A5B8", Offset = "0x143A5B8", Length = "0x84")]
		[Token(Token = "0x600025B")]
		 get { } //Length: 132
		[Address(RVA = "0x143C9F0", Offset = "0x143C9F0", Length = "0x280")]
		[Token(Token = "0x600025C")]
		 set { } //Length: 640
	}

	[Token(Token = "0x1700006A")]
	internal bool NeedColumnChangeEvents
	{
		[Address(RVA = "0x1448644", Offset = "0x1448644", Length = "0x34")]
		[Token(Token = "0x6000296")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x1700005D")]
	internal DataRelation[] NestedParentRelations
	{
		[Address(RVA = "0x1440ECC", Offset = "0x1440ECC", Length = "0x8")]
		[Token(Token = "0x600024F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	internal int NestedParentsCount
	{
		[Address(RVA = "0x14412E4", Offset = "0x14412E4", Length = "0x2B8")]
		[Token(Token = "0x6000253")]
		internal get { } //Length: 696
	}

	[Token(Token = "0x1700006D")]
	internal int ObjectID
	{
		[Address(RVA = "0x144F894", Offset = "0x144F894", Length = "0x8")]
		[Token(Token = "0x60002DD")]
		internal get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x1700005B")]
	public DataRelationCollection ParentRelations
	{
		[Address(RVA = "0x143FFD8", Offset = "0x143FFD8", Length = "0x6C")]
		[Token(Token = "0x600024C")]
		 get { } //Length: 108
	}

	[DefaultValue(null)]
	[Token(Token = "0x17000065")]
	public string Prefix
	{
		[Address(RVA = "0x144322C", Offset = "0x144322C", Length = "0x8")]
		[Token(Token = "0x6000262")]
		 get { } //Length: 8
		[Address(RVA = "0x1443234", Offset = "0x1443234", Length = "0x164")]
		[Token(Token = "0x6000263")]
		 set { } //Length: 356
	}

	[Token(Token = "0x17000060")]
	[TypeConverter(typeof(PrimaryKeyTypeConverter))]
	public DataColumn[] PrimaryKey
	{
		[Address(RVA = "0x144159C", Offset = "0x144159C", Length = "0xBC")]
		[Token(Token = "0x6000254")]
		 get { } //Length: 188
		[Address(RVA = "0x1441658", Offset = "0x1441658", Length = "0x3F4")]
		[Token(Token = "0x6000255")]
		 set { } //Length: 1012
	}

	[Token(Token = "0x17000059")]
	internal int RecordCapacity
	{
		[Address(RVA = "0x1440E5C", Offset = "0x1440E5C", Length = "0x18")]
		[Token(Token = "0x6000249")]
		internal get { } //Length: 24
	}

	[DefaultValue(SerializationFormat::Xml (0))]
	[Token(Token = "0x1700004B")]
	public SerializationFormat RemotingFormat
	{
		[Address(RVA = "0x1440100", Offset = "0x1440100", Length = "0x8")]
		[Token(Token = "0x6000230")]
		 get { } //Length: 8
		[Address(RVA = "0x1440108", Offset = "0x1440108", Length = "0x60")]
		[Token(Token = "0x6000231")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700006C")]
	internal Hashtable RowDiffId
	{
		[Address(RVA = "0x144F830", Offset = "0x144F830", Length = "0x64")]
		[Token(Token = "0x60002DC")]
		internal get { } //Length: 100
	}

	[Browsable(False)]
	[Token(Token = "0x17000061")]
	public DataRowCollection Rows
	{
		[Address(RVA = "0x1441A4C", Offset = "0x1441A4C", Length = "0x8")]
		[Token(Token = "0x6000256")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	internal bool SchemaLoading
	{
		[Address(RVA = "0x1440ED4", Offset = "0x1440ED4", Length = "0x8")]
		[Token(Token = "0x6000250")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	internal bool SelfNested
	{
		[Address(RVA = "0x143FCF0", Offset = "0x143FCF0", Length = "0x2E8")]
		[Token(Token = "0x600022E")]
		internal get { } //Length: 744
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000069")]
	public virtual ISite Site
	{
		[Address(RVA = "0x1444DE8", Offset = "0x1444DE8", Length = "0x8")]
		[Token(Token = "0x6000275")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	internal bool SuspendEnforceConstraints
	{
		[Address(RVA = "0x1440908", Offset = "0x1440908", Length = "0x8")]
		[Token(Token = "0x600023E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1440910", Offset = "0x1440910", Length = "0x8")]
		[Token(Token = "0x600023F")]
		internal set { } //Length: 8
	}

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x17000062")]
	public string TableName
	{
		[Address(RVA = "0x1441A54", Offset = "0x1441A54", Length = "0x8")]
		[Token(Token = "0x6000257")]
		 get { } //Length: 8
		[Address(RVA = "0x1441A5C", Offset = "0x1441A5C", Length = "0x4C8")]
		[Token(Token = "0x6000258")]
		 set { } //Length: 1224
	}

	[Token(Token = "0x1700006B")]
	internal XmlQualifiedName TypeName
	{
		[Address(RVA = "0x143CC70", Offset = "0x143CC70", Length = "0x94")]
		[Token(Token = "0x60002C3")]
		internal get { } //Length: 148
		[Address(RVA = "0x144AE14", Offset = "0x144AE14", Length = "0x8")]
		[Token(Token = "0x60002C4")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	internal int UKColumnPositionForInference
	{
		[Address(RVA = "0x1440168", Offset = "0x1440168", Length = "0x8")]
		[Token(Token = "0x6000232")]
		internal get { } //Length: 8
		[Address(RVA = "0x1440170", Offset = "0x1440170", Length = "0x8")]
		[Token(Token = "0x6000233")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000066")]
	internal DataColumn XmlText
	{
		[Address(RVA = "0x1443398", Offset = "0x1443398", Length = "0x8")]
		[Token(Token = "0x6000264")]
		internal get { } //Length: 8
		[Address(RVA = "0x14433A0", Offset = "0x14433A0", Length = "0xA8")]
		[Token(Token = "0x6000265")]
		internal set { } //Length: 168
	}

	[Address(RVA = "0x143865C", Offset = "0x143865C", Length = "0x4D0")]
	[Token(Token = "0x6000215")]
	public DataTable() { }

	[Address(RVA = "0x1438B2C", Offset = "0x1438B2C", Length = "0x64")]
	[Token(Token = "0x6000216")]
	public DataTable(string tableName) { }

	[Address(RVA = "0x1438B90", Offset = "0x1438B90", Length = "0x198")]
	[Token(Token = "0x6000217")]
	protected DataTable(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x144F89C", Offset = "0x144F89C", Length = "0xD8")]
	[Token(Token = "0x60002DE")]
	internal void AddDependentColumn(DataColumn expressionColumn) { }

	[Address(RVA = "0x144AB24", Offset = "0x144AB24", Length = "0xAC")]
	[Token(Token = "0x60002C0")]
	internal DataColumn AddForeignKey(DataColumn parentKey) { }

	[Address(RVA = "0x1444DF0", Offset = "0x1444DF0", Length = "0x10")]
	[Token(Token = "0x6000276")]
	internal void AddRow(DataRow row, int proposedID) { }

	[Address(RVA = "0x144AB1C", Offset = "0x144AB1C", Length = "0x8")]
	[Token(Token = "0x60002BF")]
	internal DataColumn AddUniqueKey() { }

	[Address(RVA = "0x144A8C4", Offset = "0x144A8C4", Length = "0x258")]
	[Token(Token = "0x60002BE")]
	internal DataColumn AddUniqueKey(int position) { }

	[Address(RVA = "0x1440EDC", Offset = "0x1440EDC", Length = "0x18")]
	[Token(Token = "0x6000251")]
	internal void CacheNestedParent() { }

	[Address(RVA = "0x144648C", Offset = "0x144648C", Length = "0xB8")]
	[Token(Token = "0x600027C")]
	internal void CascadeAll(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x1442200", Offset = "0x1442200", Length = "0x3A0")]
	[Token(Token = "0x600025E")]
	internal void CheckCascadingNamespaceConflict(string realNamespace) { }

	[Address(RVA = "0x144B41C", Offset = "0x144B41C", Length = "0xC4")]
	[Token(Token = "0x60002C8")]
	private bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy) { }

	[Address(RVA = "0x143CD68", Offset = "0x143CD68", Length = "0x544")]
	[Token(Token = "0x60002C9")]
	private bool CheckForClosureOnExpressionTables(List<DataTable> tableList) { }

	[Address(RVA = "0x1442EE0", Offset = "0x1442EE0", Length = "0x34C")]
	[Token(Token = "0x6000260")]
	internal void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable) { }

	[Address(RVA = "0x14425A0", Offset = "0x14425A0", Length = "0x3D8")]
	[Token(Token = "0x600025F")]
	internal void CheckNamespaceValidityForNestedRelations(string realNamespace) { }

	[Address(RVA = "0x1445AB0", Offset = "0x1445AB0", Length = "0x28")]
	[Token(Token = "0x6000279")]
	internal void CheckNotModifying(DataRow row) { }

	[Address(RVA = "0x1445AD8", Offset = "0x1445AD8", Length = "0x8")]
	[Token(Token = "0x600027A")]
	public void Clear() { }

	[Address(RVA = "0x1445AE0", Offset = "0x1445AE0", Length = "0x7DC")]
	[Token(Token = "0x600027B")]
	internal void Clear(bool clearAll) { }

	[Address(RVA = "0x14444B4", Offset = "0x14444B4", Length = "0x1E4")]
	[Token(Token = "0x6000271")]
	internal DataTable Clone(DataSet cloneDS) { }

	[Address(RVA = "0x14444AC", Offset = "0x14444AC", Length = "0x8")]
	[Token(Token = "0x6000270")]
	public override DataTable Clone() { }

	[Address(RVA = "0x14449A4", Offset = "0x14449A4", Length = "0x444")]
	[Token(Token = "0x6000273")]
	private DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap) { }

	[Address(RVA = "0x143BDD8", Offset = "0x143BDD8", Length = "0xC18")]
	[Token(Token = "0x6000274")]
	private DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns) { }

	[Address(RVA = "0x1446544", Offset = "0x1446544", Length = "0x70")]
	[Token(Token = "0x600027D")]
	internal void CommitRow(DataRow row) { }

	[Address(RVA = "0x1446704", Offset = "0x1446704", Length = "0x164")]
	[Token(Token = "0x600027F")]
	internal int Compare(string s1, string s2, CompareInfo comparer) { }

	[Address(RVA = "0x14466FC", Offset = "0x14466FC", Length = "0x8")]
	[Token(Token = "0x600027E")]
	internal int Compare(string s1, string s2) { }

	[Address(RVA = "0x143F414", Offset = "0x143F414", Length = "0x2B0")]
	[Token(Token = "0x6000225")]
	private void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	[Address(RVA = "0x143F36C", Offset = "0x143F36C", Length = "0xA8")]
	[Token(Token = "0x6000223")]
	private DataRowState ConvertToRowState(BitArray bitStates, int bitIndex) { }

	[Address(RVA = "0x1448038", Offset = "0x1448038", Length = "0x3A4")]
	[Token(Token = "0x6000290")]
	internal DataRow CreateEmptyRow() { }

	[Address(RVA = "0x1444420", Offset = "0x1444420", Length = "0x8C")]
	[Token(Token = "0x600026F")]
	protected override DataTable CreateInstance() { }

	[Address(RVA = "0x144ED48", Offset = "0x144ED48", Length = "0x4F4")]
	[Token(Token = "0x60002D5")]
	private void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList) { }

	[Address(RVA = "0x144B4E0", Offset = "0x144B4E0", Length = "0x35C")]
	[Token(Token = "0x60002D4")]
	private void CreateTableList(DataTable currentTable, List<DataTable> tableList) { }

	[Address(RVA = "0x14468E8", Offset = "0x14468E8", Length = "0x58")]
	[Token(Token = "0x6000282")]
	internal void DeleteRow(DataRow row) { }

	[Address(RVA = "0x143E234", Offset = "0x143E234", Length = "0xC00")]
	[Token(Token = "0x600021E")]
	internal void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	[Address(RVA = "0x1438D28", Offset = "0x1438D28", Length = "0x2E8")]
	[Token(Token = "0x600021A")]
	internal void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	[Address(RVA = "0x143EF84", Offset = "0x143EF84", Length = "0x158")]
	[Token(Token = "0x6000220")]
	internal void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	[Address(RVA = "0x143B464", Offset = "0x143B464", Length = "0x96C")]
	[Token(Token = "0x6000222")]
	internal void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	[Address(RVA = "0x143A63C", Offset = "0x143A63C", Length = "0xE28")]
	[Token(Token = "0x600021C")]
	internal void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	[Address(RVA = "0x1442978", Offset = "0x1442978", Length = "0x558")]
	[Token(Token = "0x6000261")]
	internal void DoRaiseNamespaceChange() { }

	[Address(RVA = "0x1440390", Offset = "0x1440390", Length = "0x578")]
	[Token(Token = "0x6000240")]
	internal void EnableConstraints() { }

	[Address(RVA = "0x1449738", Offset = "0x1449738", Length = "0x7E4")]
	[Token(Token = "0x60002E4")]
	internal void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows) { }

	[Address(RVA = "0x14462BC", Offset = "0x14462BC", Length = "0x1D0")]
	[Token(Token = "0x60002E3")]
	internal void EvaluateDependentExpressions(DataColumn column) { }

	[Address(RVA = "0x144FD48", Offset = "0x144FD48", Length = "0x228")]
	[Token(Token = "0x60002E2")]
	internal void EvaluateExpressions(DataColumn column) { }

	[Address(RVA = "0x1447548", Offset = "0x1447548", Length = "0x65C")]
	[Token(Token = "0x60002E1")]
	internal void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows) { }

	[Address(RVA = "0x144FA04", Offset = "0x144FA04", Length = "0x344")]
	[Token(Token = "0x60002E0")]
	internal void EvaluateExpressions() { }

	[Address(RVA = "0x1443504", Offset = "0x1443504", Length = "0x98")]
	[Token(Token = "0x600026B")]
	internal DataRow FindByIndex(Index ndx, Object[] key) { }

	[Address(RVA = "0x144359C", Offset = "0x144359C", Length = "0x80")]
	[Token(Token = "0x600026C")]
	internal DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx) { }

	[Address(RVA = "0x1440EF4", Offset = "0x1440EF4", Length = "0x3F0")]
	[Token(Token = "0x6000252")]
	private DataRelation[] FindNestedParentRelations() { }

	[Address(RVA = "0x1446940", Offset = "0x1446940", Length = "0x128")]
	[Token(Token = "0x6000283")]
	internal string FormatSortString(IndexField[] indexDesc) { }

	[Address(RVA = "0x1446A68", Offset = "0x1446A68", Length = "0x18")]
	[Token(Token = "0x6000284")]
	internal void FreeRecord(ref int record) { }

	[Address(RVA = "0x143F76C", Offset = "0x143F76C", Length = "0x10")]
	[Token(Token = "0x6000228")]
	internal bool get_AreIndexEventsSuspended() { }

	[Address(RVA = "0x143F6C4", Offset = "0x143F6C4", Length = "0x8")]
	[Token(Token = "0x6000226")]
	public bool get_CaseSensitive() { }

	[Address(RVA = "0x1440178", Offset = "0x1440178", Length = "0x6C")]
	[Token(Token = "0x6000234")]
	public DataRelationCollection get_ChildRelations() { }

	[Address(RVA = "0x14401E4", Offset = "0x14401E4", Length = "0x8")]
	[Token(Token = "0x6000235")]
	public DataColumnCollection get_Columns() { }

	[Address(RVA = "0x14401EC", Offset = "0x14401EC", Length = "0x34")]
	[Token(Token = "0x6000236")]
	private CompareInfo get_CompareInfo() { }

	[Address(RVA = "0x1440220", Offset = "0x1440220", Length = "0x8")]
	[Token(Token = "0x6000237")]
	public ConstraintCollection get_Constraints() { }

	[Address(RVA = "0x1440240", Offset = "0x1440240", Length = "0x8")]
	[Token(Token = "0x6000239")]
	public DataSet get_DataSet() { }

	[Address(RVA = "0x14402F4", Offset = "0x14402F4", Length = "0x28")]
	[Token(Token = "0x600023B")]
	internal string get_DisplayExpressionInternal() { }

	[Address(RVA = "0x1440E74", Offset = "0x1440E74", Length = "0x8")]
	[Token(Token = "0x600024A")]
	internal int get_ElementColumnCount() { }

	[Address(RVA = "0x1441F9C", Offset = "0x1441F9C", Length = "0x6C")]
	[Token(Token = "0x6000259")]
	internal string get_EncodedTableName() { }

	[Address(RVA = "0x144031C", Offset = "0x144031C", Length = "0x30")]
	[Token(Token = "0x600023C")]
	internal bool get_EnforceConstraints() { }

	[Address(RVA = "0x143CD04", Offset = "0x143CD04", Length = "0x64")]
	[Token(Token = "0x6000241")]
	public PropertyCollection get_ExtendedProperties() { }

	[Address(RVA = "0x1440918", Offset = "0x1440918", Length = "0x90")]
	[Token(Token = "0x6000242")]
	internal IFormatProvider get_FormatProvider() { }

	[Address(RVA = "0x143FC34", Offset = "0x143FC34", Length = "0xB4")]
	[Token(Token = "0x600022B")]
	private bool get_IsTypedDataTable() { }

	[Address(RVA = "0x1440044", Offset = "0x1440044", Length = "0xBC")]
	[Token(Token = "0x600022F")]
	internal List<Index> get_LiveIndexes() { }

	[Address(RVA = "0x14409A8", Offset = "0x14409A8", Length = "0x8")]
	[Token(Token = "0x6000243")]
	public CultureInfo get_Locale() { }

	[Address(RVA = "0x1443448", Offset = "0x1443448", Length = "0xC")]
	[Token(Token = "0x6000266")]
	internal decimal get_MaxOccurs() { }

	[Address(RVA = "0x1440EBC", Offset = "0x1440EBC", Length = "0x8")]
	[Token(Token = "0x600024D")]
	internal bool get_MergingData() { }

	[Address(RVA = "0x1440E44", Offset = "0x1440E44", Length = "0x18")]
	[Token(Token = "0x6000247")]
	public int get_MinimumCapacity() { }

	[Address(RVA = "0x144345C", Offset = "0x144345C", Length = "0xC")]
	[Token(Token = "0x6000268")]
	internal decimal get_MinOccurs() { }

	[Address(RVA = "0x143A5B8", Offset = "0x143A5B8", Length = "0x84")]
	[Token(Token = "0x600025B")]
	public string get_Namespace() { }

	[Address(RVA = "0x1448644", Offset = "0x1448644", Length = "0x34")]
	[Token(Token = "0x6000296")]
	internal bool get_NeedColumnChangeEvents() { }

	[Address(RVA = "0x1440ECC", Offset = "0x1440ECC", Length = "0x8")]
	[Token(Token = "0x600024F")]
	internal DataRelation[] get_NestedParentRelations() { }

	[Address(RVA = "0x14412E4", Offset = "0x14412E4", Length = "0x2B8")]
	[Token(Token = "0x6000253")]
	internal int get_NestedParentsCount() { }

	[Address(RVA = "0x144F894", Offset = "0x144F894", Length = "0x8")]
	[Token(Token = "0x60002DD")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x143FFD8", Offset = "0x143FFD8", Length = "0x6C")]
	[Token(Token = "0x600024C")]
	public DataRelationCollection get_ParentRelations() { }

	[Address(RVA = "0x144322C", Offset = "0x144322C", Length = "0x8")]
	[Token(Token = "0x6000262")]
	public string get_Prefix() { }

	[Address(RVA = "0x144159C", Offset = "0x144159C", Length = "0xBC")]
	[Token(Token = "0x6000254")]
	public DataColumn[] get_PrimaryKey() { }

	[Address(RVA = "0x1440E5C", Offset = "0x1440E5C", Length = "0x18")]
	[Token(Token = "0x6000249")]
	internal int get_RecordCapacity() { }

	[Address(RVA = "0x1440100", Offset = "0x1440100", Length = "0x8")]
	[Token(Token = "0x6000230")]
	public SerializationFormat get_RemotingFormat() { }

	[Address(RVA = "0x144F830", Offset = "0x144F830", Length = "0x64")]
	[Token(Token = "0x60002DC")]
	internal Hashtable get_RowDiffId() { }

	[Address(RVA = "0x1441A4C", Offset = "0x1441A4C", Length = "0x8")]
	[Token(Token = "0x6000256")]
	public DataRowCollection get_Rows() { }

	[Address(RVA = "0x1440ED4", Offset = "0x1440ED4", Length = "0x8")]
	[Token(Token = "0x6000250")]
	internal bool get_SchemaLoading() { }

	[Address(RVA = "0x143FCF0", Offset = "0x143FCF0", Length = "0x2E8")]
	[Token(Token = "0x600022E")]
	internal bool get_SelfNested() { }

	[Address(RVA = "0x1444DE8", Offset = "0x1444DE8", Length = "0x8")]
	[Token(Token = "0x6000275")]
	public virtual ISite get_Site() { }

	[Address(RVA = "0x1440908", Offset = "0x1440908", Length = "0x8")]
	[Token(Token = "0x600023E")]
	internal bool get_SuspendEnforceConstraints() { }

	[Address(RVA = "0x1441A54", Offset = "0x1441A54", Length = "0x8")]
	[Token(Token = "0x6000257")]
	public string get_TableName() { }

	[Address(RVA = "0x143CC70", Offset = "0x143CC70", Length = "0x94")]
	[Token(Token = "0x60002C3")]
	internal XmlQualifiedName get_TypeName() { }

	[Address(RVA = "0x1440168", Offset = "0x1440168", Length = "0x8")]
	[Token(Token = "0x6000232")]
	internal int get_UKColumnPositionForInference() { }

	[Address(RVA = "0x1443398", Offset = "0x1443398", Length = "0x8")]
	[Token(Token = "0x6000264")]
	internal DataColumn get_XmlText() { }

	[Address(RVA = "0x144F23C", Offset = "0x144F23C", Length = "0x230")]
	[Token(Token = "0x60002D6")]
	public static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x1446E18", Offset = "0x1446E18", Length = "0x1D0")]
	[Token(Token = "0x6000286")]
	internal Index GetIndex(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x1446A80", Offset = "0x1446A80", Length = "0x34")]
	[Token(Token = "0x6000285")]
	internal Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter) { }

	[Address(RVA = "0x1442008", Offset = "0x1442008", Length = "0x1F8")]
	[Token(Token = "0x600025A")]
	private string GetInheritedNamespace(List<DataTable> visitedTables) { }

	[Address(RVA = "0x1446FE8", Offset = "0x1446FE8", Length = "0x8")]
	[Token(Token = "0x6000287")]
	internal List<DataViewListener> GetListeners() { }

	[Address(RVA = "0x1439010", Offset = "0x1439010", Length = "0xD8")]
	[Token(Token = "0x6000218")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x144ABD8", Offset = "0x144ABD8", Length = "0x23C")]
	[Token(Token = "0x60002C2")]
	internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes) { }

	[Address(RVA = "0x143F0DC", Offset = "0x143F0DC", Length = "0x23C")]
	[Token(Token = "0x6000224")]
	internal void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	[Address(RVA = "0x1448438", Offset = "0x1448438", Length = "0x60")]
	[Token(Token = "0x6000294")]
	protected override Type GetRowType() { }

	[Address(RVA = "0x144F47C", Offset = "0x144F47C", Length = "0x1C8")]
	[Token(Token = "0x60002D8")]
	protected override XmlSchema GetSchema() { }

	[Address(RVA = "0x1440D4C", Offset = "0x1440D4C", Length = "0xF0")]
	[Token(Token = "0x6000288")]
	internal int GetSpecialHashCode(string name) { }

	[Address(RVA = "0x1444698", Offset = "0x1444698", Length = "0x30C")]
	[Token(Token = "0x6000272")]
	private DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable) { }

	[Address(RVA = "0x1446868", Offset = "0x1446868", Length = "0x40")]
	[Token(Token = "0x6000280")]
	internal int IndexOf(string s1, string s2) { }

	[Address(RVA = "0x1449438", Offset = "0x1449438", Length = "0x190")]
	[Token(Token = "0x60002AC")]
	internal Int32[] InsertRecordToIndexes(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1444E00", Offset = "0x1444E00", Length = "0xC")]
	[Token(Token = "0x6000277")]
	internal void InsertRow(DataRow row, int proposedID, int pos) { }

	[Address(RVA = "0x1443F84", Offset = "0x1443F84", Length = "0x49C")]
	[Token(Token = "0x6000289")]
	internal void InsertRow(DataRow row, long proposedID) { }

	[Address(RVA = "0x1444E0C", Offset = "0x1444E0C", Length = "0x3AC")]
	[Token(Token = "0x6000278")]
	internal void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent) { }

	[Address(RVA = "0x144BBA4", Offset = "0x144BBA4", Length = "0x1D0")]
	[Token(Token = "0x60002CC")]
	private bool IsEmptyXml(XmlReader reader) { }

	[Address(RVA = "0x1442ED0", Offset = "0x1442ED0", Length = "0x10")]
	[Token(Token = "0x600025D")]
	internal bool IsNamespaceInherited() { }

	[Address(RVA = "0x14468A8", Offset = "0x14468A8", Length = "0x40")]
	[Token(Token = "0x6000281")]
	internal bool IsSuffix(string s1, string s2) { }

	[Address(RVA = "0x144AE1C", Offset = "0x144AE1C", Length = "0xC")]
	[Token(Token = "0x60002C5")]
	public void Merge(DataTable table) { }

	[Address(RVA = "0x144AE28", Offset = "0x144AE28", Length = "0x260")]
	[Token(Token = "0x60002C6")]
	public void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	[Address(RVA = "0x144398C", Offset = "0x144398C", Length = "0x5F8")]
	[Token(Token = "0x600026E")]
	internal DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch) { }

	[Address(RVA = "0x144EB00", Offset = "0x144EB00", Length = "0xB4")]
	[Token(Token = "0x60002D0")]
	internal bool MoveToElement(XmlReader reader, int depth) { }

	[Address(RVA = "0x143F318", Offset = "0x143F318", Length = "0x54")]
	[Token(Token = "0x600028D")]
	internal DataRow NewEmptyRow() { }

	[Address(RVA = "0x1447DCC", Offset = "0x1447DCC", Length = "0xE4")]
	[Token(Token = "0x600028C")]
	internal int NewRecord(int sourceRecord) { }

	[Address(RVA = "0x1447DC4", Offset = "0x1447DC4", Length = "0x8")]
	[Token(Token = "0x600028A")]
	internal int NewRecord() { }

	[Address(RVA = "0x1447EF4", Offset = "0x1447EF4", Length = "0x8C")]
	[Token(Token = "0x6000292")]
	internal DataRow NewRow(int record) { }

	[Address(RVA = "0x1447F80", Offset = "0x1447F80", Length = "0x34")]
	[Token(Token = "0x600028F")]
	public DataRow NewRow() { }

	[Address(RVA = "0x1448498", Offset = "0x1448498", Length = "0x1AC")]
	[Token(Token = "0x6000295")]
	protected private DataRow[] NewRowArray(int size) { }

	[Address(RVA = "0x1447FB4", Offset = "0x1447FB4", Length = "0x84")]
	[Token(Token = "0x6000291")]
	private void NewRowCreated(DataRow row) { }

	[Address(RVA = "0x14483DC", Offset = "0x14483DC", Length = "0x5C")]
	[Token(Token = "0x6000293")]
	protected override DataRow NewRowFromBuilder(DataRowBuilder builder) { }

	[Address(RVA = "0x1447EB0", Offset = "0x1447EB0", Length = "0x18")]
	[Token(Token = "0x600028B")]
	internal int NewUninitializedRecord() { }

	[Address(RVA = "0x1447EC8", Offset = "0x1447EC8", Length = "0x2C")]
	[Token(Token = "0x600028E")]
	private DataRow NewUninitializedRow() { }

	[Address(RVA = "0x1448750", Offset = "0x1448750", Length = "0xD8")]
	[Token(Token = "0x6000298")]
	protected private override void OnColumnChanged(DataColumnChangeEventArgs e) { }

	[Address(RVA = "0x1448678", Offset = "0x1448678", Length = "0xD8")]
	[Token(Token = "0x6000297")]
	protected private override void OnColumnChanging(DataColumnChangeEventArgs e) { }

	[Address(RVA = "0x1448828", Offset = "0x1448828", Length = "0xD8")]
	[Token(Token = "0x6000299")]
	protected override void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	[Address(RVA = "0x1448910", Offset = "0x1448910", Length = "0x4")]
	[Token(Token = "0x600029B")]
	protected override void OnRemoveColumn(DataColumn column) { }

	[Address(RVA = "0x1448900", Offset = "0x1448900", Length = "0x10")]
	[Token(Token = "0x600029A")]
	internal void OnRemoveColumnInternal(DataColumn column) { }

	[Address(RVA = "0x1446658", Offset = "0x1446658", Length = "0xA4")]
	[Token(Token = "0x600029C")]
	private DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	[Address(RVA = "0x1448914", Offset = "0x1448914", Length = "0xD8")]
	[Token(Token = "0x600029E")]
	protected override void OnRowChanged(DataRowChangeEventArgs e) { }

	[Address(RVA = "0x14465B4", Offset = "0x14465B4", Length = "0xA4")]
	[Token(Token = "0x600029D")]
	private DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	[Address(RVA = "0x14489EC", Offset = "0x14489EC", Length = "0xD8")]
	[Token(Token = "0x600029F")]
	protected override void OnRowChanging(DataRowChangeEventArgs e) { }

	[Address(RVA = "0x1448B9C", Offset = "0x1448B9C", Length = "0xD8")]
	[Token(Token = "0x60002A1")]
	protected override void OnRowDeleted(DataRowChangeEventArgs e) { }

	[Address(RVA = "0x1448AC4", Offset = "0x1448AC4", Length = "0xD8")]
	[Token(Token = "0x60002A0")]
	protected override void OnRowDeleting(DataRowChangeEventArgs e) { }

	[Address(RVA = "0x1448C74", Offset = "0x1448C74", Length = "0xD8")]
	[Token(Token = "0x60002A2")]
	protected override void OnTableCleared(DataTableClearEventArgs e) { }

	[Address(RVA = "0x1448D4C", Offset = "0x1448D4C", Length = "0xD8")]
	[Token(Token = "0x60002A3")]
	protected override void OnTableClearing(DataTableClearEventArgs e) { }

	[Address(RVA = "0x1448E24", Offset = "0x1448E24", Length = "0xD8")]
	[Token(Token = "0x60002A4")]
	protected override void OnTableNewRow(DataTableNewRowEventArgs e) { }

	[Address(RVA = "0x1446AB4", Offset = "0x1446AB4", Length = "0x364")]
	[Token(Token = "0x60002A5")]
	internal IndexField[] ParseSortString(string sortString) { }

	[Address(RVA = "0x1441F24", Offset = "0x1441F24", Length = "0x78")]
	[Token(Token = "0x60002A6")]
	internal void RaisePropertyChanging(string name) { }

	[Address(RVA = "0x1447BA4", Offset = "0x1447BA4", Length = "0x220")]
	[Token(Token = "0x60002B3")]
	private DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	[Address(RVA = "0x1446FF0", Offset = "0x1446FF0", Length = "0x194")]
	[Token(Token = "0x60002B5")]
	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent) { }

	[Address(RVA = "0x144A5B8", Offset = "0x144A5B8", Length = "0x200")]
	[Token(Token = "0x60002B4")]
	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	[Address(RVA = "0x144D60C", Offset = "0x144D60C", Length = "0x9C")]
	[Token(Token = "0x60002CE")]
	internal void ReadEndElement(XmlReader reader) { }

	[Address(RVA = "0x144D6A8", Offset = "0x144D6A8", Length = "0x70")]
	[Token(Token = "0x60002CF")]
	internal void ReadXDRSchema(XmlReader reader) { }

	[Address(RVA = "0x144BD74", Offset = "0x144BD74", Length = "0xF00")]
	[Token(Token = "0x60002CD")]
	internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving) { }

	[Address(RVA = "0x144CC74", Offset = "0x144CC74", Length = "0x998")]
	[Token(Token = "0x60002D1")]
	private void ReadXmlDiffgram(XmlReader reader) { }

	[Address(RVA = "0x144D718", Offset = "0x144D718", Length = "0x13E8")]
	[Token(Token = "0x60002D3")]
	internal void ReadXmlSchema(XmlReader reader, bool denyResolving) { }

	[Address(RVA = "0x144F824", Offset = "0x144F824", Length = "0xC")]
	[Token(Token = "0x60002DB")]
	protected override void ReadXmlSerializable(XmlReader reader) { }

	[Address(RVA = "0x144EBB4", Offset = "0x144EBB4", Length = "0x194")]
	[Token(Token = "0x60002D2")]
	internal void ReadXSDSchema(XmlReader reader, bool denyResolving) { }

	[Address(RVA = "0x1448EFC", Offset = "0x1448EFC", Length = "0x188")]
	[Token(Token = "0x60002A7")]
	internal void RecordChanged(int record) { }

	[Address(RVA = "0x1449084", Offset = "0x1449084", Length = "0x1E4")]
	[Token(Token = "0x60002A8")]
	internal void RecordChanged(Int32[] oldIndex, Int32[] newIndex) { }

	[Address(RVA = "0x1447184", Offset = "0x1447184", Length = "0x1A0")]
	[Token(Token = "0x60002A9")]
	internal void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState) { }

	[Address(RVA = "0x1447324", Offset = "0x1447324", Length = "0x224")]
	[Token(Token = "0x60002AA")]
	internal void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2) { }

	[Address(RVA = "0x144F974", Offset = "0x144F974", Length = "0x90")]
	[Token(Token = "0x60002DF")]
	internal void RemoveDependentColumn(DataColumn expressionColumn) { }

	[Address(RVA = "0x1449268", Offset = "0x1449268", Length = "0x1D0")]
	[Token(Token = "0x60002AB")]
	internal Int32[] RemoveRecordFromIndexes(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1449F1C", Offset = "0x1449F1C", Length = "0x1A0")]
	[Token(Token = "0x60002AE")]
	internal void RemoveRow(DataRow row, bool check) { }

	[Address(RVA = "0x144A0BC", Offset = "0x144A0BC", Length = "0x2A4")]
	[Token(Token = "0x60002AF")]
	public override void Reset() { }

	[Address(RVA = "0x1440228", Offset = "0x1440228", Length = "0x18")]
	[Token(Token = "0x6000238")]
	private void ResetConstraints() { }

	[Address(RVA = "0x143BDD0", Offset = "0x143BDD0", Length = "0x8")]
	[Token(Token = "0x60002B0")]
	internal void ResetIndexes() { }

	[Address(RVA = "0x144A360", Offset = "0x144A360", Length = "0x1EC")]
	[Token(Token = "0x60002B1")]
	internal void ResetInternalIndexes(DataColumn column) { }

	[Address(RVA = "0x144BB50", Offset = "0x144BB50", Length = "0x54")]
	[Token(Token = "0x60002CB")]
	private void RestoreConstraint(bool originalEnforceConstraint) { }

	[Address(RVA = "0x143F77C", Offset = "0x143F77C", Length = "0x3C0")]
	[Token(Token = "0x6000229")]
	internal void RestoreIndexEvents(bool forceReset) { }

	[Address(RVA = "0x144A7B8", Offset = "0x144A7B8", Length = "0x1C")]
	[Token(Token = "0x60002B9")]
	private void RestoreShadowIndexes() { }

	[Address(RVA = "0x144A54C", Offset = "0x144A54C", Length = "0x4C")]
	[Token(Token = "0x60002B2")]
	internal void RollbackRow(DataRow row) { }

	[Address(RVA = "0x143D2AC", Offset = "0x143D2AC", Length = "0x724")]
	[Token(Token = "0x600021D")]
	internal void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	[Address(RVA = "0x14390E8", Offset = "0x14390E8", Length = "0x2A8")]
	[Token(Token = "0x6000219")]
	private void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	[Address(RVA = "0x143EE34", Offset = "0x143EE34", Length = "0x150")]
	[Token(Token = "0x600021F")]
	internal void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	[Address(RVA = "0x143A000", Offset = "0x143A000", Length = "0x5B8")]
	[Token(Token = "0x6000221")]
	internal void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	[Address(RVA = "0x1439390", Offset = "0x1439390", Length = "0xC70")]
	[Token(Token = "0x600021B")]
	internal void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	[Address(RVA = "0x143F6CC", Offset = "0x143F6CC", Length = "0xA0")]
	[Token(Token = "0x6000227")]
	public void set_CaseSensitive(bool value) { }

	[Address(RVA = "0x1440E7C", Offset = "0x1440E7C", Length = "0x40")]
	[Token(Token = "0x600024B")]
	internal void set_ElementColumnCount(int value) { }

	[Address(RVA = "0x144034C", Offset = "0x144034C", Length = "0x44")]
	[Token(Token = "0x600023D")]
	internal void set_EnforceConstraints(bool value) { }

	[Address(RVA = "0x14409B0", Offset = "0x14409B0", Length = "0x39C")]
	[Token(Token = "0x6000244")]
	public void set_Locale(CultureInfo value) { }

	[Address(RVA = "0x1443454", Offset = "0x1443454", Length = "0x8")]
	[Token(Token = "0x6000267")]
	internal void set_MaxOccurs(decimal value) { }

	[Address(RVA = "0x1440EC4", Offset = "0x1440EC4", Length = "0x8")]
	[Token(Token = "0x600024E")]
	internal void set_MergingData(bool value) { }

	[Address(RVA = "0x143E20C", Offset = "0x143E20C", Length = "0x28")]
	[Token(Token = "0x6000248")]
	public void set_MinimumCapacity(int value) { }

	[Address(RVA = "0x1443468", Offset = "0x1443468", Length = "0x8")]
	[Token(Token = "0x6000269")]
	internal void set_MinOccurs(decimal value) { }

	[Address(RVA = "0x143C9F0", Offset = "0x143C9F0", Length = "0x280")]
	[Token(Token = "0x600025C")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x1443234", Offset = "0x1443234", Length = "0x164")]
	[Token(Token = "0x6000263")]
	public void set_Prefix(string value) { }

	[Address(RVA = "0x1441658", Offset = "0x1441658", Length = "0x3F4")]
	[Token(Token = "0x6000255")]
	public void set_PrimaryKey(DataColumn[] value) { }

	[Address(RVA = "0x1440108", Offset = "0x1440108", Length = "0x60")]
	[Token(Token = "0x6000231")]
	public void set_RemotingFormat(SerializationFormat value) { }

	[Address(RVA = "0x1440910", Offset = "0x1440910", Length = "0x8")]
	[Token(Token = "0x600023F")]
	internal void set_SuspendEnforceConstraints(bool value) { }

	[Address(RVA = "0x1441A5C", Offset = "0x1441A5C", Length = "0x4C8")]
	[Token(Token = "0x6000258")]
	public void set_TableName(string value) { }

	[Address(RVA = "0x144AE14", Offset = "0x144AE14", Length = "0x8")]
	[Token(Token = "0x60002C4")]
	internal void set_TypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x1440170", Offset = "0x1440170", Length = "0x8")]
	[Token(Token = "0x6000233")]
	internal void set_UKColumnPositionForInference(int value) { }

	[Address(RVA = "0x14433A0", Offset = "0x14433A0", Length = "0xA8")]
	[Token(Token = "0x6000265")]
	internal void set_XmlText(DataColumn value) { }

	[Address(RVA = "0x143D9D0", Offset = "0x143D9D0", Length = "0x2EC")]
	[Token(Token = "0x600022C")]
	internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes) { }

	[Address(RVA = "0x1440248", Offset = "0x1440248", Length = "0xAC")]
	[Token(Token = "0x600023A")]
	internal void SetDataSet(DataSet dataSet) { }

	[Address(RVA = "0x1443470", Offset = "0x1443470", Length = "0x94")]
	[Token(Token = "0x600026A")]
	internal void SetKeyValues(DataKey key, Object[] keyValues, int record) { }

	[Address(RVA = "0x143DCBC", Offset = "0x143DCBC", Length = "0x550")]
	[Token(Token = "0x6000245")]
	internal bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes) { }

	[Address(RVA = "0x144361C", Offset = "0x144361C", Length = "0xAC")]
	[Token(Token = "0x600026D")]
	private void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action) { }

	[Address(RVA = "0x14436C8", Offset = "0x14436C8", Length = "0x50")]
	[Token(Token = "0x60002B6")]
	internal void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = 2, bool isInMerge = false, bool fireEvent = true, bool suppressEnsurePropertyChanged = false) { }

	[Address(RVA = "0x14451B8", Offset = "0x14451B8", Length = "0x8F8")]
	[Token(Token = "0x60002B7")]
	private void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException) { }

	[Address(RVA = "0x1443718", Offset = "0x1443718", Length = "0x274")]
	[Token(Token = "0x60002B8")]
	internal void SetOldRecord(DataRow row, int proposedRecord) { }

	[Address(RVA = "0x143FB3C", Offset = "0x143FB3C", Length = "0x38")]
	[Token(Token = "0x60002BA")]
	private void SetShadowIndexes() { }

	[Address(RVA = "0x144A7D4", Offset = "0x144A7D4", Length = "0x7C")]
	[Token(Token = "0x60002BB")]
	internal void ShadowIndexCopy() { }

	[Address(RVA = "0x143FCE8", Offset = "0x143FCE8", Length = "0x8")]
	[Token(Token = "0x600022D")]
	internal bool ShouldSerializeCaseSensitive() { }

	[Address(RVA = "0x1440E3C", Offset = "0x1440E3C", Length = "0x8")]
	[Token(Token = "0x6000246")]
	internal bool ShouldSerializeLocale() { }

	[Address(RVA = "0x14495C8", Offset = "0x14495C8", Length = "0x170")]
	[Token(Token = "0x60002AD")]
	internal void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, object newValue) { }

	[Address(RVA = "0x143FB74", Offset = "0x143FB74", Length = "0xC0")]
	[Token(Token = "0x600022A")]
	internal void SuspendIndexEvents() { }

	[Address(RVA = "0x144F46C", Offset = "0x144F46C", Length = "0x10")]
	[Token(Token = "0x60002D7")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x144F644", Offset = "0x144F644", Length = "0x1AC")]
	[Token(Token = "0x60002D9")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x144F7F0", Offset = "0x144F7F0", Length = "0x34")]
	[Token(Token = "0x60002DA")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x144A850", Offset = "0x144A850", Length = "0x74")]
	[Token(Token = "0x60002BC")]
	public virtual string ToString() { }

	[Address(RVA = "0x144ABD0", Offset = "0x144ABD0", Length = "0x8")]
	[Token(Token = "0x60002C1")]
	internal void UpdatePropertyDescriptorCollectionCache() { }

	[Address(RVA = "0x144A598", Offset = "0x144A598", Length = "0x20")]
	[Token(Token = "0x60002BD")]
	internal bool UpdatingCurrent(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x144B088", Offset = "0x144B088", Length = "0x394")]
	[Token(Token = "0x60002C7")]
	public void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy) { }

	[Address(RVA = "0x144B83C", Offset = "0x144B83C", Length = "0x314")]
	[Token(Token = "0x60002CA")]
	public void WriteXmlSchema(XmlWriter writer, bool writeHierarchy) { }

}

