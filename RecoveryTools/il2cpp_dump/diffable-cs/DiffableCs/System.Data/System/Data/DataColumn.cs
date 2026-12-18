namespace System.Data;

[DefaultMember("Item")]
[DefaultProperty("ColumnName")]
[DesignTimeVisible(False)]
[Token(Token = "0x2000009")]
[ToolboxItem(False)]
public class DataColumn : MarshalByValueComponent
{
	[Token(Token = "0x4000028")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000009")]
	private bool _allowNull; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000A")]
	private string _caption; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000B")]
	private string _columnName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000C")]
	private Type _dataType; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000D")]
	private StorageType _storageType; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400000E")]
	internal object _defaultValue; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400000F")]
	private DataSetDateTime _dateTimeMode; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000010")]
	private DataExpression _expression; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000011")]
	private int _maxLength; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000012")]
	private int _ordinal; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000013")]
	private bool _readOnly; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000014")]
	internal Index _sortIndex; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000015")]
	internal DataTable _table; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000016")]
	private bool _unique; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000017")]
	internal MappingType _columnMapping; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000018")]
	internal int _hashCode; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000019")]
	internal int _errors; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400001A")]
	private bool _isSqlType; //Field offset: 0x90
	[FieldOffset(Offset = "0x91")]
	[Token(Token = "0x400001B")]
	private bool _implementsINullable; //Field offset: 0x91
	[FieldOffset(Offset = "0x92")]
	[Token(Token = "0x400001C")]
	private bool _implementsIChangeTracking; //Field offset: 0x92
	[FieldOffset(Offset = "0x93")]
	[Token(Token = "0x400001D")]
	private bool _implementsIRevertibleChangeTracking; //Field offset: 0x93
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400001E")]
	private bool _implementsIXMLSerializable; //Field offset: 0x94
	[FieldOffset(Offset = "0x95")]
	[Token(Token = "0x400001F")]
	private bool _defaultValueIsNull; //Field offset: 0x95
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000020")]
	internal List<DataColumn> _dependentColumns; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000021")]
	internal PropertyCollection _extendedProperties; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000022")]
	private DataStorage _storage; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000023")]
	private AutoIncrementValue _autoInc; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000024")]
	internal string _columnUri; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000025")]
	private string _columnPrefix; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000026")]
	internal string _encodedColumnName; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000027")]
	internal SimpleType _simpleType; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000029")]
	private readonly int _objectID; //Field offset: 0xD8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400002A")]
	private string <XmlDataType>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400002B")]
	private PropertyChangedEventHandler PropertyChanging; //Field offset: 0xE8

	[DefaultValue(True)]
	[Token(Token = "0x17000003")]
	public bool AllowDBNull
	{
		[Address(RVA = "0x1451240", Offset = "0x1451240", Length = "0x8")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 8
		[Address(RVA = "0x1451248", Offset = "0x1451248", Length = "0x188")]
		[Token(Token = "0x6000014")]
		 set { } //Length: 392
	}

	[Token(Token = "0x17000006")]
	internal AutoIncrementValue AutoInc
	{
		[Address(RVA = "0x145248C", Offset = "0x145248C", Length = "0xE8")]
		[Token(Token = "0x6000019")]
		internal get { } //Length: 232
	}

	[DefaultValue(False)]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x17000004")]
	public bool AutoIncrement
	{
		[Address(RVA = "0x14517D8", Offset = "0x14517D8", Length = "0x20")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 32
		[Address(RVA = "0x14517F8", Offset = "0x14517F8", Length = "0x198")]
		[Token(Token = "0x6000016")]
		 set { } //Length: 408
	}

	[Token(Token = "0x17000005")]
	internal object AutoIncrementCurrent
	{
		[Address(RVA = "0x1452574", Offset = "0x1452574", Length = "0x38")]
		[Token(Token = "0x6000017")]
		internal get { } //Length: 56
		[Address(RVA = "0x14525C4", Offset = "0x14525C4", Length = "0x104")]
		[Token(Token = "0x6000018")]
		internal set { } //Length: 260
	}

	[DefaultValue(0)]
	[Token(Token = "0x17000007")]
	public long AutoIncrementSeed
	{
		[Address(RVA = "0x14525AC", Offset = "0x14525AC", Length = "0x18")]
		[Token(Token = "0x600001A")]
		 get { } //Length: 24
		[Address(RVA = "0x14527B0", Offset = "0x14527B0", Length = "0xF8")]
		[Token(Token = "0x600001B")]
		 set { } //Length: 248
	}

	[DefaultValue(1)]
	[Token(Token = "0x17000008")]
	public long AutoIncrementStep
	{
		[Address(RVA = "0x14528A8", Offset = "0x14528A8", Length = "0x1C")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 28
		[Address(RVA = "0x14528C4", Offset = "0x14528C4", Length = "0x100")]
		[Token(Token = "0x600001D")]
		 set { } //Length: 256
	}

	[Token(Token = "0x17000009")]
	public string Caption
	{
		[Address(RVA = "0x14529C4", Offset = "0x14529C4", Length = "0x1C")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 28
		[Address(RVA = "0x14529E0", Offset = "0x14529E0", Length = "0x64")]
		[Token(Token = "0x600001F")]
		 set { } //Length: 100
	}

	[DefaultValue(MappingType::Element (1))]
	[Token(Token = "0x17000028")]
	public override MappingType ColumnMapping
	{
		[Address(RVA = "0x145580C", Offset = "0x145580C", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
		[Address(RVA = "0x1455814", Offset = "0x1455814", Length = "0x220")]
		[Token(Token = "0x6000055")]
		 set { } //Length: 544
	}

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x1700000A")]
	public string ColumnName
	{
		[Address(RVA = "0x1452AB0", Offset = "0x1452AB0", Length = "0x8")]
		[Token(Token = "0x6000020")]
		 get { } //Length: 8
		[Address(RVA = "0x1452AB8", Offset = "0x1452AB8", Length = "0x338")]
		[Token(Token = "0x6000021")]
		 set { } //Length: 824
	}

	[Token(Token = "0x17000010")]
	internal bool Computed
	{
		[Address(RVA = "0x14531EC", Offset = "0x14531EC", Length = "0x10")]
		[Token(Token = "0x6000029")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000011")]
	internal DataExpression DataExpression
	{
		[Address(RVA = "0x14531FC", Offset = "0x14531FC", Length = "0x8")]
		[Token(Token = "0x600002A")]
		internal get { } //Length: 8
	}

	[DefaultValue(typeof(string))]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x17000012")]
	[TypeConverter(typeof(ColumnTypeConverter))]
	public Type DataType
	{
		[Address(RVA = "0x1453204", Offset = "0x1453204", Length = "0x8")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 8
		[Address(RVA = "0x1451CF4", Offset = "0x1451CF4", Length = "0x798")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 1944
	}

	[DefaultValue(DataSetDateTime::UnspecifiedLocal (3))]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x17000013")]
	public DataSetDateTime DateTimeMode
	{
		[Address(RVA = "0x14539AC", Offset = "0x14539AC", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
		[Address(RVA = "0x14539B4", Offset = "0x14539B4", Length = "0x120")]
		[Token(Token = "0x600002E")]
		 set { } //Length: 288
	}

	[Token(Token = "0x17000014")]
	[TypeConverter(typeof(DefaultValueTypeConverter))]
	public object DefaultValue
	{
		[Address(RVA = "0x145341C", Offset = "0x145341C", Length = "0x11C")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 284
		[Address(RVA = "0x1453538", Offset = "0x1453538", Length = "0x304")]
		[Token(Token = "0x6000030")]
		 set { } //Length: 772
	}

	[Token(Token = "0x17000015")]
	internal bool DefaultValueIsNull
	{
		[Address(RVA = "0x1453D0C", Offset = "0x1453D0C", Length = "0x8")]
		[Token(Token = "0x6000031")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	internal string EncodedColumnName
	{
		[Address(RVA = "0x1452EA4", Offset = "0x1452EA4", Length = "0x6C")]
		[Token(Token = "0x6000022")]
		internal get { } //Length: 108
	}

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	[Token(Token = "0x17000016")]
	public string Expression
	{
		[Address(RVA = "0x1453D14", Offset = "0x1453D14", Length = "0x5C")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 92
		[Address(RVA = "0x1450A04", Offset = "0x1450A04", Length = "0x83C")]
		[Token(Token = "0x6000033")]
		 set { } //Length: 2108
	}

	[Browsable(False)]
	[Token(Token = "0x17000017")]
	public PropertyCollection ExtendedProperties
	{
		[Address(RVA = "0x14541B4", Offset = "0x14541B4", Length = "0x64")]
		[Token(Token = "0x6000034")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700000C")]
	internal IFormatProvider FormatProvider
	{
		[Address(RVA = "0x14526C8", Offset = "0x14526C8", Length = "0x6C")]
		[Token(Token = "0x6000023")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x17000018")]
	internal bool HasData
	{
		[Address(RVA = "0x1451C98", Offset = "0x1451C98", Length = "0x10")]
		[Token(Token = "0x6000035")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x1700001A")]
	internal bool ImplementsIChangeTracking
	{
		[Address(RVA = "0x1454220", Offset = "0x1454220", Length = "0x8")]
		[Token(Token = "0x6000037")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	internal bool ImplementsINullable
	{
		[Address(RVA = "0x1454218", Offset = "0x1454218", Length = "0x8")]
		[Token(Token = "0x6000036")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	internal bool ImplementsIRevertibleChangeTracking
	{
		[Address(RVA = "0x1454228", Offset = "0x1454228", Length = "0x8")]
		[Token(Token = "0x6000038")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	internal bool ImplementsIXMLSerializable
	{
		[Address(RVA = "0x14567CC", Offset = "0x14567CC", Length = "0x8")]
		[Token(Token = "0x6000068")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	internal bool IsCustomType
	{
		[Address(RVA = "0x1456698", Offset = "0x1456698", Length = "0x74")]
		[Token(Token = "0x6000066")]
		internal get { } //Length: 116
	}

	[Token(Token = "0x1700001D")]
	internal bool IsSqlType
	{
		[Address(RVA = "0x1454248", Offset = "0x1454248", Length = "0x8")]
		[Token(Token = "0x600003A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	internal bool IsValueType
	{
		[Address(RVA = "0x1454230", Offset = "0x1454230", Length = "0x18")]
		[Token(Token = "0x6000039")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000024")]
	internal object Item
	{
		[Address(RVA = "0x1453194", Offset = "0x1453194", Length = "0x1C")]
		[Token(Token = "0x6000048")]
		internal get { } //Length: 28
		[Address(RVA = "0x1454F80", Offset = "0x1454F80", Length = "0x180")]
		[Token(Token = "0x6000049")]
		internal set { } //Length: 384
	}

	[Token(Token = "0x1700000D")]
	internal CultureInfo Locale
	{
		[Address(RVA = "0x1452A44", Offset = "0x1452A44", Length = "0x6C")]
		[Token(Token = "0x6000024")]
		internal get { } //Length: 108
	}

	[DefaultValue(-1)]
	[Token(Token = "0x1700001E")]
	public int MaxLength
	{
		[Address(RVA = "0x14542CC", Offset = "0x14542CC", Length = "0x8")]
		[Token(Token = "0x600003C")]
		 get { } //Length: 8
		[Address(RVA = "0x14542D4", Offset = "0x14542D4", Length = "0x324")]
		[Token(Token = "0x600003D")]
		 set { } //Length: 804
	}

	[Token(Token = "0x1700001F")]
	public string Namespace
	{
		[Address(RVA = "0x1454A90", Offset = "0x1454A90", Length = "0x44")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 68
		[Address(RVA = "0x1454AD4", Offset = "0x1454AD4", Length = "0x138")]
		[Token(Token = "0x600003F")]
		 set { } //Length: 312
	}

	[Token(Token = "0x1700000E")]
	internal int ObjectID
	{
		[Address(RVA = "0x1452F10", Offset = "0x1452F10", Length = "0x8")]
		[Token(Token = "0x6000025")]
		internal get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000020")]
	public int Ordinal
	{
		[Address(RVA = "0x1454C58", Offset = "0x1454C58", Length = "0x8")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x1700000F")]
	public string Prefix
	{
		[Address(RVA = "0x1452F18", Offset = "0x1452F18", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 8
		[Address(RVA = "0x1452F20", Offset = "0x1452F20", Length = "0x160")]
		[Token(Token = "0x6000027")]
		 set { } //Length: 352
	}

	[DefaultValue(False)]
	[Token(Token = "0x17000021")]
	public bool ReadOnly
	{
		[Address(RVA = "0x1454D98", Offset = "0x1454D98", Length = "0x8")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 8
		[Address(RVA = "0x1453E28", Offset = "0x1453E28", Length = "0xF8")]
		[Token(Token = "0x6000043")]
		 set { } //Length: 248
	}

	[Token(Token = "0x17000027")]
	internal SimpleType SimpleType
	{
		[Address(RVA = "0x1455804", Offset = "0x1455804", Length = "0x8")]
		[Token(Token = "0x6000052")]
		internal get { } //Length: 8
		[Address(RVA = "0x14508D0", Offset = "0x14508D0", Length = "0x3C")]
		[Token(Token = "0x6000053")]
		internal set { } //Length: 60
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x17000022")]
	private Index SortIndex
	{
		[Address(RVA = "0x1454DE0", Offset = "0x1454DE0", Length = "0xC4")]
		[Token(Token = "0x6000044")]
		private get { } //Length: 196
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000023")]
	public DataTable Table
	{
		[Address(RVA = "0x1454EA4", Offset = "0x1454EA4", Length = "0x8")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 8
	}

	[DefaultValue(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000025")]
	public bool Unique
	{
		[Address(RVA = "0x1455300", Offset = "0x1455300", Length = "0x8")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 8
		[Address(RVA = "0x1455308", Offset = "0x1455308", Length = "0x458")]
		[Token(Token = "0x600004E")]
		 set { } //Length: 1112
	}

	[Token(Token = "0x17000026")]
	internal string XmlDataType
	{
		[Address(RVA = "0x14557F4", Offset = "0x14557F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		internal get { } //Length: 8
		[Address(RVA = "0x14557FC", Offset = "0x14557FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x14504C8", Offset = "0x14504C8", Length = "0x58")]
	[Token(Token = "0x600000F")]
	public DataColumn() { }

	[Address(RVA = "0x1450808", Offset = "0x1450808", Length = "0xC")]
	[Token(Token = "0x6000010")]
	public DataColumn(string columnName, Type dataType) { }

	[Address(RVA = "0x1450520", Offset = "0x1450520", Length = "0x2E8")]
	[Token(Token = "0x6000011")]
	public DataColumn(string columnName, Type dataType, string expr, MappingType type) { }

	[Address(RVA = "0x1457124", Offset = "0x1457124", Length = "0xB4")]
	[Token(Token = "0x6000079")]
	internal void AddDependentColumn(DataColumn expressionColumn) { }

	[Address(RVA = "0x1455B1C", Offset = "0x1455B1C", Length = "0x54")]
	[Token(Token = "0x6000056")]
	internal void CheckColumnConstraint(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x14546A0", Offset = "0x14546A0", Length = "0x34C")]
	[Token(Token = "0x6000057")]
	internal bool CheckMaxLength() { }

	[Address(RVA = "0x1455BE8", Offset = "0x1455BE8", Length = "0x7C")]
	[Token(Token = "0x6000058")]
	internal void CheckMaxLength(DataRow dr) { }

	[Address(RVA = "0x14513D0", Offset = "0x14513D0", Length = "0x408")]
	[Token(Token = "0x6000059")]
	protected private void CheckNotAllowNull() { }

	[Address(RVA = "0x1455B70", Offset = "0x1455B70", Length = "0x78")]
	[Token(Token = "0x600005A")]
	internal void CheckNullable(DataRow row) { }

	[Address(RVA = "0x14557A0", Offset = "0x14557A0", Length = "0x4C")]
	[Token(Token = "0x600005B")]
	protected void CheckUnique() { }

	[Address(RVA = "0x1455FB0", Offset = "0x1455FB0", Length = "0x494")]
	[Token(Token = "0x6000061")]
	internal DataColumn Clone() { }

	[Address(RVA = "0x1455DB8", Offset = "0x1455DB8", Length = "0x1C")]
	[Token(Token = "0x600005C")]
	internal int Compare(int record1, int record2) { }

	[Address(RVA = "0x1455DD4", Offset = "0x1455DD4", Length = "0x188")]
	[Token(Token = "0x600005D")]
	internal bool CompareValueTo(int record1, object value, bool checkType) { }

	[Address(RVA = "0x1455F5C", Offset = "0x1455F5C", Length = "0x1C")]
	[Token(Token = "0x600005E")]
	internal int CompareValueTo(int record1, object value) { }

	[Address(RVA = "0x1457048", Offset = "0x1457048", Length = "0x54")]
	[Token(Token = "0x6000075")]
	internal void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x14531B0", Offset = "0x14531B0", Length = "0x3C")]
	[Token(Token = "0x6000074")]
	internal string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x1455F78", Offset = "0x1455F78", Length = "0x1C")]
	[Token(Token = "0x600005F")]
	internal object ConvertValue(object value) { }

	[Address(RVA = "0x1457004", Offset = "0x1457004", Length = "0x44")]
	[Token(Token = "0x6000073")]
	internal object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x1456FC8", Offset = "0x1456FC8", Length = "0x3C")]
	[Token(Token = "0x6000072")]
	internal object ConvertXmlToObject(string s) { }

	[Address(RVA = "0x1455F94", Offset = "0x1455F94", Length = "0x1C")]
	[Token(Token = "0x6000060")]
	internal void Copy(int srcRecordNo, int dstRecordNo) { }

	[Address(RVA = "0x14570D0", Offset = "0x14570D0", Length = "0x18")]
	[Token(Token = "0x6000077")]
	internal void CopyValueIntoStore(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14552E0", Offset = "0x14552E0", Length = "0x20")]
	[Token(Token = "0x600004C")]
	internal void FreeRecord(int record) { }

	[Address(RVA = "0x1451240", Offset = "0x1451240", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public bool get_AllowDBNull() { }

	[Address(RVA = "0x145248C", Offset = "0x145248C", Length = "0xE8")]
	[Token(Token = "0x6000019")]
	internal AutoIncrementValue get_AutoInc() { }

	[Address(RVA = "0x14517D8", Offset = "0x14517D8", Length = "0x20")]
	[Token(Token = "0x6000015")]
	public bool get_AutoIncrement() { }

	[Address(RVA = "0x1452574", Offset = "0x1452574", Length = "0x38")]
	[Token(Token = "0x6000017")]
	internal object get_AutoIncrementCurrent() { }

	[Address(RVA = "0x14525AC", Offset = "0x14525AC", Length = "0x18")]
	[Token(Token = "0x600001A")]
	public long get_AutoIncrementSeed() { }

	[Address(RVA = "0x14528A8", Offset = "0x14528A8", Length = "0x1C")]
	[Token(Token = "0x600001C")]
	public long get_AutoIncrementStep() { }

	[Address(RVA = "0x14529C4", Offset = "0x14529C4", Length = "0x1C")]
	[Token(Token = "0x600001E")]
	public string get_Caption() { }

	[Address(RVA = "0x145580C", Offset = "0x145580C", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public override MappingType get_ColumnMapping() { }

	[Address(RVA = "0x1452AB0", Offset = "0x1452AB0", Length = "0x8")]
	[Token(Token = "0x6000020")]
	public string get_ColumnName() { }

	[Address(RVA = "0x14531EC", Offset = "0x14531EC", Length = "0x10")]
	[Token(Token = "0x6000029")]
	internal bool get_Computed() { }

	[Address(RVA = "0x14531FC", Offset = "0x14531FC", Length = "0x8")]
	[Token(Token = "0x600002A")]
	internal DataExpression get_DataExpression() { }

	[Address(RVA = "0x1453204", Offset = "0x1453204", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public Type get_DataType() { }

	[Address(RVA = "0x14539AC", Offset = "0x14539AC", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public DataSetDateTime get_DateTimeMode() { }

	[Address(RVA = "0x145341C", Offset = "0x145341C", Length = "0x11C")]
	[Token(Token = "0x600002F")]
	public object get_DefaultValue() { }

	[Address(RVA = "0x1453D0C", Offset = "0x1453D0C", Length = "0x8")]
	[Token(Token = "0x6000031")]
	internal bool get_DefaultValueIsNull() { }

	[Address(RVA = "0x1452EA4", Offset = "0x1452EA4", Length = "0x6C")]
	[Token(Token = "0x6000022")]
	internal string get_EncodedColumnName() { }

	[Address(RVA = "0x1453D14", Offset = "0x1453D14", Length = "0x5C")]
	[Token(Token = "0x6000032")]
	public string get_Expression() { }

	[Address(RVA = "0x14541B4", Offset = "0x14541B4", Length = "0x64")]
	[Token(Token = "0x6000034")]
	public PropertyCollection get_ExtendedProperties() { }

	[Address(RVA = "0x14526C8", Offset = "0x14526C8", Length = "0x6C")]
	[Token(Token = "0x6000023")]
	internal IFormatProvider get_FormatProvider() { }

	[Address(RVA = "0x1451C98", Offset = "0x1451C98", Length = "0x10")]
	[Token(Token = "0x6000035")]
	internal bool get_HasData() { }

	[Address(RVA = "0x1454220", Offset = "0x1454220", Length = "0x8")]
	[Token(Token = "0x6000037")]
	internal bool get_ImplementsIChangeTracking() { }

	[Address(RVA = "0x1454218", Offset = "0x1454218", Length = "0x8")]
	[Token(Token = "0x6000036")]
	internal bool get_ImplementsINullable() { }

	[Address(RVA = "0x1454228", Offset = "0x1454228", Length = "0x8")]
	[Token(Token = "0x6000038")]
	internal bool get_ImplementsIRevertibleChangeTracking() { }

	[Address(RVA = "0x14567CC", Offset = "0x14567CC", Length = "0x8")]
	[Token(Token = "0x6000068")]
	internal bool get_ImplementsIXMLSerializable() { }

	[Address(RVA = "0x1456698", Offset = "0x1456698", Length = "0x74")]
	[Token(Token = "0x6000066")]
	internal bool get_IsCustomType() { }

	[Address(RVA = "0x1454248", Offset = "0x1454248", Length = "0x8")]
	[Token(Token = "0x600003A")]
	internal bool get_IsSqlType() { }

	[Address(RVA = "0x1454230", Offset = "0x1454230", Length = "0x18")]
	[Token(Token = "0x6000039")]
	internal bool get_IsValueType() { }

	[Address(RVA = "0x1453194", Offset = "0x1453194", Length = "0x1C")]
	[Token(Token = "0x6000048")]
	internal object get_Item(int record) { }

	[Address(RVA = "0x1452A44", Offset = "0x1452A44", Length = "0x6C")]
	[Token(Token = "0x6000024")]
	internal CultureInfo get_Locale() { }

	[Address(RVA = "0x14542CC", Offset = "0x14542CC", Length = "0x8")]
	[Token(Token = "0x600003C")]
	public int get_MaxLength() { }

	[Address(RVA = "0x1454A90", Offset = "0x1454A90", Length = "0x44")]
	[Token(Token = "0x600003E")]
	public string get_Namespace() { }

	[Address(RVA = "0x1452F10", Offset = "0x1452F10", Length = "0x8")]
	[Token(Token = "0x6000025")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x1454C58", Offset = "0x1454C58", Length = "0x8")]
	[Token(Token = "0x6000040")]
	public int get_Ordinal() { }

	[Address(RVA = "0x1452F18", Offset = "0x1452F18", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public string get_Prefix() { }

	[Address(RVA = "0x1454D98", Offset = "0x1454D98", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public bool get_ReadOnly() { }

	[Address(RVA = "0x1455804", Offset = "0x1455804", Length = "0x8")]
	[Token(Token = "0x6000052")]
	internal SimpleType get_SimpleType() { }

	[Address(RVA = "0x1454DE0", Offset = "0x1454DE0", Length = "0xC4")]
	[Token(Token = "0x6000044")]
	private Index get_SortIndex() { }

	[Address(RVA = "0x1454EA4", Offset = "0x1454EA4", Length = "0x8")]
	[Token(Token = "0x6000045")]
	public DataTable get_Table() { }

	[Address(RVA = "0x1455300", Offset = "0x1455300", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public bool get_Unique() { }

	[Address(RVA = "0x14557F4", Offset = "0x14557F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	internal string get_XmlDataType() { }

	[Address(RVA = "0x1456554", Offset = "0x1456554", Length = "0xB8")]
	[Token(Token = "0x6000062")]
	internal object GetAggregateValue(Int32[] records, AggregateType kind) { }

	[Address(RVA = "0x14530CC", Offset = "0x14530CC", Length = "0xC8")]
	[Token(Token = "0x6000028")]
	internal string GetColumnValueAsString(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1454F5C", Offset = "0x1454F5C", Length = "0x24")]
	[Token(Token = "0x6000047")]
	private DataRow GetDataRow(int index) { }

	[Address(RVA = "0x145709C", Offset = "0x145709C", Length = "0x34")]
	[Token(Token = "0x6000076")]
	internal object GetEmptyColumnStore(int recordCount) { }

	[Address(RVA = "0x1455C64", Offset = "0x1455C64", Length = "0x1C")]
	[Token(Token = "0x6000063")]
	private int GetStringLength(int record) { }

	[Address(RVA = "0x1453FF0", Offset = "0x1453FF0", Length = "0x138")]
	[Token(Token = "0x600007B")]
	internal void HandleDependentColumnList(DataExpression oldExpression, DataExpression newExpression) { }

	[Address(RVA = "0x145660C", Offset = "0x145660C", Length = "0x8C")]
	[Token(Token = "0x6000064")]
	internal void Init(int record) { }

	[Address(RVA = "0x1454128", Offset = "0x1454128", Length = "0x3C")]
	[Token(Token = "0x600004A")]
	internal void InitializeRecord(int record) { }

	[Address(RVA = "0x1456E9C", Offset = "0x1456E9C", Length = "0x78")]
	[Token(Token = "0x600006E")]
	private void InsureStorage() { }

	[Address(RVA = "0x14557EC", Offset = "0x14557EC", Length = "0x8")]
	[Token(Token = "0x600004F")]
	internal void InternalUnique(bool value) { }

	[Address(RVA = "0x1451A10", Offset = "0x1451A10", Length = "0x288")]
	[Token(Token = "0x6000065")]
	internal static bool IsAutoIncrementType(Type dataType) { }

	[Address(RVA = "0x145328C", Offset = "0x145328C", Length = "0x150")]
	[Token(Token = "0x6000069")]
	internal bool IsInRelation() { }

	[Address(RVA = "0x14567D4", Offset = "0x14567D4", Length = "0x4E4")]
	[Token(Token = "0x600006A")]
	internal bool IsMaxLengthViolated() { }

	[Address(RVA = "0x1456D00", Offset = "0x1456D00", Length = "0x12C")]
	[Token(Token = "0x600006B")]
	internal bool IsNotAllowDBNullViolated() { }

	[Address(RVA = "0x145670C", Offset = "0x145670C", Length = "0xC0")]
	[Token(Token = "0x6000067")]
	internal bool IsValueCustomTypeInstance(object value) { }

	[Address(RVA = "0x1456E74", Offset = "0x1456E74", Length = "0x28")]
	[Token(Token = "0x600006C")]
	protected override void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	[Address(RVA = "0x1456F50", Offset = "0x1456F50", Length = "0x4")]
	[Token(Token = "0x6000070")]
	internal void OnSetDataSet() { }

	[Address(RVA = "0x1452E30", Offset = "0x1452E30", Length = "0x74")]
	[Token(Token = "0x600006D")]
	protected private void RaisePropertyChanging(string name) { }

	[Address(RVA = "0x14571D8", Offset = "0x14571D8", Length = "0x98")]
	[Token(Token = "0x600007A")]
	internal void RemoveDependentColumn(DataColumn expressionColumn) { }

	[Address(RVA = "0x1451248", Offset = "0x1451248", Length = "0x188")]
	[Token(Token = "0x6000014")]
	public void set_AllowDBNull(bool value) { }

	[Address(RVA = "0x14517F8", Offset = "0x14517F8", Length = "0x198")]
	[Token(Token = "0x6000016")]
	public void set_AutoIncrement(bool value) { }

	[Address(RVA = "0x14525C4", Offset = "0x14525C4", Length = "0x104")]
	[Token(Token = "0x6000018")]
	internal void set_AutoIncrementCurrent(object value) { }

	[Address(RVA = "0x14527B0", Offset = "0x14527B0", Length = "0xF8")]
	[Token(Token = "0x600001B")]
	public void set_AutoIncrementSeed(long value) { }

	[Address(RVA = "0x14528C4", Offset = "0x14528C4", Length = "0x100")]
	[Token(Token = "0x600001D")]
	public void set_AutoIncrementStep(long value) { }

	[Address(RVA = "0x14529E0", Offset = "0x14529E0", Length = "0x64")]
	[Token(Token = "0x600001F")]
	public void set_Caption(string value) { }

	[Address(RVA = "0x1455814", Offset = "0x1455814", Length = "0x220")]
	[Token(Token = "0x6000055")]
	public override void set_ColumnMapping(MappingType value) { }

	[Address(RVA = "0x1452AB8", Offset = "0x1452AB8", Length = "0x338")]
	[Token(Token = "0x6000021")]
	public void set_ColumnName(string value) { }

	[Address(RVA = "0x1451CF4", Offset = "0x1451CF4", Length = "0x798")]
	[Token(Token = "0x600002C")]
	public void set_DataType(Type value) { }

	[Address(RVA = "0x14539B4", Offset = "0x14539B4", Length = "0x120")]
	[Token(Token = "0x600002E")]
	public void set_DateTimeMode(DataSetDateTime value) { }

	[Address(RVA = "0x1453538", Offset = "0x1453538", Length = "0x304")]
	[Token(Token = "0x6000030")]
	public void set_DefaultValue(object value) { }

	[Address(RVA = "0x1450A04", Offset = "0x1450A04", Length = "0x83C")]
	[Token(Token = "0x6000033")]
	public void set_Expression(string value) { }

	[Address(RVA = "0x1454F80", Offset = "0x1454F80", Length = "0x180")]
	[Token(Token = "0x6000049")]
	internal void set_Item(int record, object value) { }

	[Address(RVA = "0x14542D4", Offset = "0x14542D4", Length = "0x324")]
	[Token(Token = "0x600003D")]
	public void set_MaxLength(int value) { }

	[Address(RVA = "0x1454AD4", Offset = "0x1454AD4", Length = "0x138")]
	[Token(Token = "0x600003F")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x1452F20", Offset = "0x1452F20", Length = "0x160")]
	[Token(Token = "0x6000027")]
	public void set_Prefix(string value) { }

	[Address(RVA = "0x1453E28", Offset = "0x1453E28", Length = "0xF8")]
	[Token(Token = "0x6000043")]
	public void set_ReadOnly(bool value) { }

	[Address(RVA = "0x14508D0", Offset = "0x14508D0", Length = "0x3C")]
	[Token(Token = "0x6000053")]
	internal void set_SimpleType(SimpleType value) { }

	[Address(RVA = "0x1455308", Offset = "0x1455308", Length = "0x458")]
	[Token(Token = "0x600004E")]
	public void set_Unique(bool value) { }

	[Address(RVA = "0x14557FC", Offset = "0x14557FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	internal void set_XmlDataType(string value) { }

	[Address(RVA = "0x1456F14", Offset = "0x1456F14", Length = "0x3C")]
	[Token(Token = "0x600006F")]
	internal void SetCapacity(int capacity) { }

	[Address(RVA = "0x1454250", Offset = "0x1454250", Length = "0x7C")]
	[Token(Token = "0x600003B")]
	private void SetMaxLengthSimpleType() { }

	[Address(RVA = "0x1454C60", Offset = "0x1454C60", Length = "0x138")]
	[Token(Token = "0x6000041")]
	internal void SetOrdinalInternal(int ordinal) { }

	[Address(RVA = "0x14570E8", Offset = "0x14570E8", Length = "0x3C")]
	[Token(Token = "0x6000078")]
	internal void SetStorage(object store, BitArray nullbits) { }

	[Address(RVA = "0x1454EAC", Offset = "0x1454EAC", Length = "0xB0")]
	[Token(Token = "0x6000046")]
	internal void SetTable(DataTable table) { }

	[Address(RVA = "0x14551D8", Offset = "0x14551D8", Length = "0x108")]
	[Token(Token = "0x600004B")]
	internal void SetValue(int record, object value) { }

	[Address(RVA = "0x1456F54", Offset = "0x1456F54", Length = "0x74")]
	[Token(Token = "0x6000071")]
	public virtual string ToString() { }

	[Address(RVA = "0x145090C", Offset = "0x145090C", Length = "0xF8")]
	[Token(Token = "0x6000012")]
	private void UpdateColumnType(Type type, StorageType typeCode) { }

}

