namespace System.Data;

[DefaultProperty("RelationName")]
[Token(Token = "0x2000036")]
[TypeConverter(typeof(RelationshipConverter))]
public class DataRelation
{
	[Token(Token = "0x4000123")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000113")]
	private DataSet _dataSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000114")]
	internal PropertyCollection _extendedProperties; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000115")]
	internal string _relationName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000116")]
	private DataKey _childKey; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000117")]
	private DataKey _parentKey; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000118")]
	private UniqueConstraint _parentKeyConstraint; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000119")]
	private ForeignKeyConstraint _childKeyConstraint; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400011A")]
	internal String[] _parentColumnNames; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400011B")]
	internal String[] _childColumnNames; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400011C")]
	internal string _parentTableName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400011D")]
	internal string _childTableName; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400011E")]
	internal string _parentTableNamespace; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400011F")]
	internal string _childTableNamespace; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000120")]
	internal bool _nested; //Field offset: 0x78
	[FieldOffset(Offset = "0x79")]
	[Token(Token = "0x4000121")]
	internal bool _createConstraints; //Field offset: 0x79
	[FieldOffset(Offset = "0x7A")]
	[Token(Token = "0x4000122")]
	private bool _checkMultipleNested; //Field offset: 0x7A
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000124")]
	private readonly int _objectID; //Field offset: 0x7C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000125")]
	private PropertyChangedEventHandler PropertyChanging; //Field offset: 0x80

	[Token(Token = "0x170000A2")]
	internal bool CheckMultipleNested
	{
		[Address(RVA = "0x1478DFC", Offset = "0x1478DFC", Length = "0x8")]
		[Token(Token = "0x60003EB")]
		internal get { } //Length: 8
		[Address(RVA = "0x1478E04", Offset = "0x1478E04", Length = "0x8")]
		[Token(Token = "0x60003EC")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000098")]
	internal String[] ChildColumnNames
	{
		[Address(RVA = "0x1476C54", Offset = "0x1476C54", Length = "0x8")]
		[Token(Token = "0x60003D8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000092")]
	public override DataColumn[] ChildColumns
	{
		[Address(RVA = "0x1476AB8", Offset = "0x1476AB8", Length = "0x18")]
		[Token(Token = "0x60003D2")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000093")]
	internal DataColumn[] ChildColumnsReference
	{
		[Address(RVA = "0x1476C04", Offset = "0x1476C04", Length = "0x18")]
		[Token(Token = "0x60003D3")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000094")]
	internal DataKey ChildKey
	{
		[Address(RVA = "0x1474574", Offset = "0x1474574", Length = "0x18")]
		[Token(Token = "0x60003D4")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170000A0")]
	public override ForeignKeyConstraint ChildKeyConstraint
	{
		[Address(RVA = "0x1478D80", Offset = "0x1478D80", Length = "0x18")]
		[Token(Token = "0x60003E9")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000095")]
	public override DataTable ChildTable
	{
		[Address(RVA = "0x1476C1C", Offset = "0x1476C1C", Length = "0x18")]
		[Token(Token = "0x60003D5")]
		 get { } //Length: 24
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000096")]
	public override DataSet DataSet
	{
		[Address(RVA = "0x1476C34", Offset = "0x1476C34", Length = "0x18")]
		[Token(Token = "0x60003D6")]
		 get { } //Length: 24
	}

	[Browsable(False)]
	[Token(Token = "0x170000A1")]
	public PropertyCollection ExtendedProperties
	{
		[Address(RVA = "0x1478D98", Offset = "0x1478D98", Length = "0x64")]
		[Token(Token = "0x60003EA")]
		 get { } //Length: 100
	}

	[DefaultValue(False)]
	[Token(Token = "0x1700009E")]
	public override bool Nested
	{
		[Address(RVA = "0x14777A4", Offset = "0x14777A4", Length = "0x18")]
		[Token(Token = "0x60003E5")]
		 get { } //Length: 24
		[Address(RVA = "0x14777BC", Offset = "0x14777BC", Length = "0xFB0")]
		[Token(Token = "0x60003E6")]
		 set { } //Length: 4016
	}

	[Token(Token = "0x170000A3")]
	internal int ObjectID
	{
		[Address(RVA = "0x14799F4", Offset = "0x14799F4", Length = "0x8")]
		[Token(Token = "0x60003F7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000097")]
	internal String[] ParentColumnNames
	{
		[Address(RVA = "0x1476C4C", Offset = "0x1476C4C", Length = "0x8")]
		[Token(Token = "0x60003D7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000099")]
	public override DataColumn[] ParentColumns
	{
		[Address(RVA = "0x1477054", Offset = "0x1477054", Length = "0x18")]
		[Token(Token = "0x60003DE")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700009A")]
	internal DataColumn[] ParentColumnsReference
	{
		[Address(RVA = "0x147706C", Offset = "0x147706C", Length = "0x8")]
		[Token(Token = "0x60003DF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	internal DataKey ParentKey
	{
		[Address(RVA = "0x147458C", Offset = "0x147458C", Length = "0x18")]
		[Token(Token = "0x60003E0")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x1700009F")]
	public override UniqueConstraint ParentKeyConstraint
	{
		[Address(RVA = "0x1478D60", Offset = "0x1478D60", Length = "0x18")]
		[Token(Token = "0x60003E7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700009C")]
	public override DataTable ParentTable
	{
		[Address(RVA = "0x1477074", Offset = "0x1477074", Length = "0x18")]
		[Token(Token = "0x60003E1")]
		 get { } //Length: 24
	}

	[DefaultValue(null)]
	[Token(Token = "0x1700009D")]
	public override string RelationName
	{
		[Address(RVA = "0x147708C", Offset = "0x147708C", Length = "0x18")]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1476380", Offset = "0x1476380", Length = "0x214")]
	[Token(Token = "0x60003CD")]
	public DataRelation(string relationName, DataColumn parentColumn, DataColumn childColumn, bool createConstraints) { }

	[Address(RVA = "0x1476860", Offset = "0x1476860", Length = "0x8")]
	[Token(Token = "0x60003CE")]
	public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	[Address(RVA = "0x1476868", Offset = "0x1476868", Length = "0xB4")]
	[Token(Token = "0x60003CF")]
	public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	[Address(RVA = "0x147691C", Offset = "0x147691C", Length = "0xC4")]
	[Browsable(False)]
	[Token(Token = "0x60003D0")]
	public DataRelation(string relationName, string parentTableName, string childTableName, String[] parentColumnNames, String[] childColumnNames, bool nested) { }

	[Address(RVA = "0x14769E0", Offset = "0x14769E0", Length = "0xD8")]
	[Browsable(False)]
	[Token(Token = "0x60003D1")]
	public DataRelation(string relationName, string parentTableName, string parentTableNamespace, string childTableName, string childTableNamespace, String[] parentColumnNames, String[] childColumnNames, bool nested) { }

	[Address(RVA = "0x14770A4", Offset = "0x14770A4", Length = "0x35C")]
	[Token(Token = "0x60003E3")]
	internal void CheckNamespaceValidityForNestedRelations(string ns) { }

	[Address(RVA = "0x1477400", Offset = "0x1477400", Length = "0x3A4")]
	[Token(Token = "0x60003E4")]
	internal void CheckNestedRelations() { }

	[Address(RVA = "0x1478E14", Offset = "0x1478E14", Length = "0x220")]
	[Token(Token = "0x60003EE")]
	internal void CheckState() { }

	[Address(RVA = "0x1476AD0", Offset = "0x1476AD0", Length = "0x134")]
	[Token(Token = "0x60003EF")]
	protected void CheckStateForProperty() { }

	[Address(RVA = "0x1479034", Offset = "0x1479034", Length = "0x620")]
	[Token(Token = "0x60003F1")]
	internal DataRelation Clone(DataSet destination) { }

	[Address(RVA = "0x1476594", Offset = "0x1476594", Length = "0x2CC")]
	[Token(Token = "0x60003F0")]
	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	[Address(RVA = "0x1478DFC", Offset = "0x1478DFC", Length = "0x8")]
	[Token(Token = "0x60003EB")]
	internal bool get_CheckMultipleNested() { }

	[Address(RVA = "0x1476C54", Offset = "0x1476C54", Length = "0x8")]
	[Token(Token = "0x60003D8")]
	internal String[] get_ChildColumnNames() { }

	[Address(RVA = "0x1476AB8", Offset = "0x1476AB8", Length = "0x18")]
	[Token(Token = "0x60003D2")]
	public override DataColumn[] get_ChildColumns() { }

	[Address(RVA = "0x1476C04", Offset = "0x1476C04", Length = "0x18")]
	[Token(Token = "0x60003D3")]
	internal DataColumn[] get_ChildColumnsReference() { }

	[Address(RVA = "0x1474574", Offset = "0x1474574", Length = "0x18")]
	[Token(Token = "0x60003D4")]
	internal DataKey get_ChildKey() { }

	[Address(RVA = "0x1478D80", Offset = "0x1478D80", Length = "0x18")]
	[Token(Token = "0x60003E9")]
	public override ForeignKeyConstraint get_ChildKeyConstraint() { }

	[Address(RVA = "0x1476C1C", Offset = "0x1476C1C", Length = "0x18")]
	[Token(Token = "0x60003D5")]
	public override DataTable get_ChildTable() { }

	[Address(RVA = "0x1476C34", Offset = "0x1476C34", Length = "0x18")]
	[Token(Token = "0x60003D6")]
	public override DataSet get_DataSet() { }

	[Address(RVA = "0x1478D98", Offset = "0x1478D98", Length = "0x64")]
	[Token(Token = "0x60003EA")]
	public PropertyCollection get_ExtendedProperties() { }

	[Address(RVA = "0x14777A4", Offset = "0x14777A4", Length = "0x18")]
	[Token(Token = "0x60003E5")]
	public override bool get_Nested() { }

	[Address(RVA = "0x14799F4", Offset = "0x14799F4", Length = "0x8")]
	[Token(Token = "0x60003F7")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x1476C4C", Offset = "0x1476C4C", Length = "0x8")]
	[Token(Token = "0x60003D7")]
	internal String[] get_ParentColumnNames() { }

	[Address(RVA = "0x1477054", Offset = "0x1477054", Length = "0x18")]
	[Token(Token = "0x60003DE")]
	public override DataColumn[] get_ParentColumns() { }

	[Address(RVA = "0x147706C", Offset = "0x147706C", Length = "0x8")]
	[Token(Token = "0x60003DF")]
	internal DataColumn[] get_ParentColumnsReference() { }

	[Address(RVA = "0x147458C", Offset = "0x147458C", Length = "0x18")]
	[Token(Token = "0x60003E0")]
	internal DataKey get_ParentKey() { }

	[Address(RVA = "0x1478D60", Offset = "0x1478D60", Length = "0x18")]
	[Token(Token = "0x60003E7")]
	public override UniqueConstraint get_ParentKeyConstraint() { }

	[Address(RVA = "0x1477074", Offset = "0x1477074", Length = "0x18")]
	[Token(Token = "0x60003E1")]
	public override DataTable get_ParentTable() { }

	[Address(RVA = "0x147708C", Offset = "0x147708C", Length = "0x18")]
	[Token(Token = "0x60003E2")]
	public override string get_RelationName() { }

	[Address(RVA = "0x1476D18", Offset = "0x1476D18", Length = "0x98")]
	[Token(Token = "0x60003DA")]
	internal static DataRow[] GetChildRows(DataKey parentKey, DataKey childKey, DataRow parentRow, DataRowVersion version) { }

	[Address(RVA = "0x1476E68", Offset = "0x1476E68", Length = "0x154")]
	[Token(Token = "0x60003DC")]
	internal static DataRow GetParentRow(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	[Address(RVA = "0x1476DD0", Offset = "0x1476DD0", Length = "0x98")]
	[Token(Token = "0x60003DB")]
	internal static DataRow[] GetParentRows(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	[Address(RVA = "0x1479840", Offset = "0x1479840", Length = "0x1B4")]
	[Token(Token = "0x60003F6")]
	private bool IsAutoGenerated(DataColumn col) { }

	[Address(RVA = "0x1476C5C", Offset = "0x1476C5C", Length = "0xBC")]
	[Token(Token = "0x60003D9")]
	private static bool IsKeyNull(Object[] values) { }

	[Address(RVA = "0x147975C", Offset = "0x147975C", Length = "0xD8")]
	[Token(Token = "0x60003F2")]
	protected private void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	[Address(RVA = "0x1478C18", Offset = "0x1478C18", Length = "0x6C")]
	[Token(Token = "0x60003F3")]
	protected private void RaisePropertyChanging(string name) { }

	[Address(RVA = "0x1478E04", Offset = "0x1478E04", Length = "0x8")]
	[Token(Token = "0x60003EC")]
	internal void set_CheckMultipleNested(bool value) { }

	[Address(RVA = "0x14777BC", Offset = "0x14777BC", Length = "0xFB0")]
	[Token(Token = "0x60003E6")]
	public override void set_Nested(bool value) { }

	[Address(RVA = "0x1478E0C", Offset = "0x1478E0C", Length = "0x8")]
	[Token(Token = "0x60003ED")]
	internal void SetChildKeyConstraint(ForeignKeyConstraint value) { }

	[Address(RVA = "0x1477040", Offset = "0x1477040", Length = "0x14")]
	[Token(Token = "0x60003DD")]
	internal void SetDataSet(DataSet dataSet) { }

	[Address(RVA = "0x1478D78", Offset = "0x1478D78", Length = "0x8")]
	[Token(Token = "0x60003E8")]
	internal void SetParentKeyConstraint(UniqueConstraint value) { }

	[Address(RVA = "0x1479834", Offset = "0x1479834", Length = "0xC")]
	[Token(Token = "0x60003F4")]
	public virtual string ToString() { }

	[Address(RVA = "0x147876C", Offset = "0x147876C", Length = "0x4AC")]
	[Token(Token = "0x60003F5")]
	internal void ValidateMultipleNestedRelations() { }

}

