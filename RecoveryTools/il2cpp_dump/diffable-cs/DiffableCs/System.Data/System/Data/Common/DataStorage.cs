namespace System.Data.Common;

[Token(Token = "0x20000C7")]
internal abstract class DataStorage
{
	[Token(Token = "0x4000461")]
	private static readonly Type[] s_storageClassType; //Field offset: 0x0
	[Token(Token = "0x400046D")]
	private static readonly Func<Type, Tuple`4<Boolean, Boolean, Boolean, Boolean>> s_inspectTypeForInterfaces; //Field offset: 0x8
	[Token(Token = "0x400046E")]
	private static readonly ConcurrentDictionary<Type, Tuple`4<Boolean, Boolean, Boolean, Boolean>> s_typeImplementsInterface; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000462")]
	internal readonly DataColumn _column; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000463")]
	internal readonly DataTable _table; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000464")]
	internal readonly Type _dataType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000465")]
	internal readonly StorageType _storageTypeCode; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000466")]
	private BitArray _dbNullBits; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000467")]
	private readonly object _defaultValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000468")]
	internal readonly object _nullValue; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000469")]
	internal readonly bool _isCloneable; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x400046A")]
	internal readonly bool _isCustomDefinedType; //Field offset: 0x49
	[FieldOffset(Offset = "0x4A")]
	[Token(Token = "0x400046B")]
	internal readonly bool _isStringType; //Field offset: 0x4A
	[FieldOffset(Offset = "0x4B")]
	[Token(Token = "0x400046C")]
	internal readonly bool _isValueType; //Field offset: 0x4B

	[Token(Token = "0x17000178")]
	internal DataSetDateTime DateTimeMode
	{
		[Address(RVA = "0x14F7E3C", Offset = "0x14F7E3C", Length = "0x18")]
		[Token(Token = "0x6000AD6")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000179")]
	internal IFormatProvider FormatProvider
	{
		[Address(RVA = "0x14EDD98", Offset = "0x14EDD98", Length = "0x18")]
		[Token(Token = "0x6000AD7")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x14F96B4", Offset = "0x14F96B4", Length = "0xC30")]
	[Token(Token = "0x6000B02")]
	private static DataStorage() { }

	[Address(RVA = "0x14ED1E0", Offset = "0x14ED1E0", Length = "0x108")]
	[Token(Token = "0x6000AD5")]
	protected DataStorage(DataColumn column, Type type, object defaultValue, object nullValue, bool isICloneable, StorageType storageType) { }

	[Address(RVA = "0x14F3B20", Offset = "0x14F3B20", Length = "0x94")]
	[Token(Token = "0x6000AD3")]
	protected DataStorage(DataColumn column, Type type, object defaultValue, StorageType storageType) { }

	[Address(RVA = "0x14F7DD8", Offset = "0x14F7DD8", Length = "0xC")]
	[Token(Token = "0x6000AD4")]
	protected DataStorage(DataColumn column, Type type, object defaultValue, object nullValue, StorageType storageType) { }

	[Address(RVA = "0x14F5730", Offset = "0x14F5730", Length = "0x14")]
	[Token(Token = "0x6000AD8")]
	public override object Aggregate(Int32[] recordNos, AggregateType kind) { }

	[Address(RVA = "0x14F7E54", Offset = "0x14F7E54", Length = "0xAC")]
	[Token(Token = "0x6000AD9")]
	public object AggregateCount(Int32[] recordNos) { }

	[Token(Token = "0x6000ADB")]
	public abstract int Compare(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F3CFC", Offset = "0x14F3CFC", Length = "0x64")]
	[Token(Token = "0x6000ADA")]
	protected int CompareBits(int recordNo1, int recordNo2) { }

	[Token(Token = "0x6000ADC")]
	public abstract int CompareValueTo(int recordNo1, object value) { }

	[Token(Token = "0x6000AEA")]
	public abstract string ConvertObjectToXml(object value) { }

	[Address(RVA = "0x14F7F68", Offset = "0x14F7F68", Length = "0x3C")]
	[Token(Token = "0x6000AEB")]
	public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	[Address(RVA = "0x14F7F00", Offset = "0x14F7F00", Length = "0x8")]
	[Token(Token = "0x6000ADD")]
	public override object ConvertValue(object value) { }

	[Address(RVA = "0x14F7F28", Offset = "0x14F7F28", Length = "0x40")]
	[Token(Token = "0x6000AE9")]
	public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	[Token(Token = "0x6000AE8")]
	public abstract object ConvertXmlToObject(string s) { }

	[Token(Token = "0x6000ADF")]
	public abstract void Copy(int recordNo1, int recordNo2) { }

	[Address(RVA = "0x14F4BA0", Offset = "0x14F4BA0", Length = "0x44")]
	[Token(Token = "0x6000ADE")]
	protected void CopyBits(int srcRecordNo, int dstRecordNo) { }

	[Token(Token = "0x6000AFD")]
	protected abstract void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F961C", Offset = "0x14F961C", Length = "0x10")]
	[Token(Token = "0x6000AFA")]
	internal void CopyValueInternal(int record, object store, BitArray nullbits, int storeIndex) { }

	[Address(RVA = "0x14F7FA4", Offset = "0x14F7FA4", Length = "0x774")]
	[Token(Token = "0x6000AEC")]
	public static DataStorage CreateStorage(DataColumn column, Type dataType, StorageType typeCode) { }

	[Address(RVA = "0x14F7E00", Offset = "0x14F7E00", Length = "0x3C")]
	[Token(Token = "0x6000AF3")]
	private static bool DetermineIfValueType(StorageType typeCode, Type dataType) { }

	[Token(Token = "0x6000AE0")]
	public abstract object Get(int recordNo) { }

	[Address(RVA = "0x14F7E3C", Offset = "0x14F7E3C", Length = "0x18")]
	[Token(Token = "0x6000AD6")]
	internal DataSetDateTime get_DateTimeMode() { }

	[Address(RVA = "0x14EDD98", Offset = "0x14EDD98", Length = "0x18")]
	[Token(Token = "0x6000AD7")]
	internal IFormatProvider get_FormatProvider() { }

	[Address(RVA = "0x14F4CA0", Offset = "0x14F4CA0", Length = "0x38")]
	[Token(Token = "0x6000AE1")]
	protected object GetBits(int recordNo) { }

	[Token(Token = "0x6000AFC")]
	protected abstract object GetEmptyStorage(int recordCount) { }

	[Address(RVA = "0x14F960C", Offset = "0x14F960C", Length = "0x10")]
	[Token(Token = "0x6000AF9")]
	internal object GetEmptyStorageInternal(int recordCount) { }

	[Address(RVA = "0x14F9644", Offset = "0x14F9644", Length = "0x70")]
	[Token(Token = "0x6000B01")]
	internal static string GetQualifiedName(Type type) { }

	[Address(RVA = "0x14ED0D4", Offset = "0x14ED0D4", Length = "0x10C")]
	[Token(Token = "0x6000AED")]
	internal static StorageType GetStorageType(Type dataType) { }

	[Address(RVA = "0x14F7F08", Offset = "0x14F7F08", Length = "0x8")]
	[Token(Token = "0x6000AE2")]
	public override int GetStringLength(int record) { }

	[Address(RVA = "0x14EF158", Offset = "0x14EF158", Length = "0x12C")]
	[Token(Token = "0x6000B00")]
	internal static Type GetType(string value) { }

	[Address(RVA = "0x14F8E48", Offset = "0x14F8E48", Length = "0x7C")]
	[Token(Token = "0x6000AEE")]
	internal static Type GetTypeStorage(StorageType storageType) { }

	[Address(RVA = "0x14F3E88", Offset = "0x14F3E88", Length = "0x28")]
	[Token(Token = "0x6000AE3")]
	protected bool HasValue(int recordNo) { }

	[Address(RVA = "0x14F8FC0", Offset = "0x14F8FC0", Length = "0x25C")]
	[Token(Token = "0x6000AF4")]
	internal static void ImplementsInterfaces(StorageType typeCode, Type dataType, out bool sqlType, out bool nullable, out bool xmlSerializable, out bool changeTracking, out bool revertibleChangeTracking) { }

	[Address(RVA = "0x14F93F0", Offset = "0x14F93F0", Length = "0xC8")]
	[Token(Token = "0x6000AF6")]
	internal static bool ImplementsINullableValue(StorageType typeCode, Type dataType) { }

	[Address(RVA = "0x14F921C", Offset = "0x14F921C", Length = "0x1D4")]
	[Token(Token = "0x6000AF5")]
	private static Tuple<Boolean, Boolean, Boolean, Boolean> InspectTypeForInterfaces(Type dataType) { }

	[Address(RVA = "0x14F7F10", Offset = "0x14F7F10", Length = "0x18")]
	[Token(Token = "0x6000AE4")]
	public override bool IsNull(int recordNo) { }

	[Address(RVA = "0x14F94B8", Offset = "0x14F94B8", Length = "0xA0")]
	[Token(Token = "0x6000AF7")]
	public static bool IsObjectNull(object value) { }

	[Address(RVA = "0x14F9558", Offset = "0x14F9558", Length = "0xB4")]
	[Token(Token = "0x6000AF8")]
	public static bool IsObjectSqlNull(object value) { }

	[Address(RVA = "0x14F8EC4", Offset = "0x14F8EC4", Length = "0xC")]
	[Token(Token = "0x6000AF1")]
	internal static bool IsSqlType(StorageType storageType) { }

	[Address(RVA = "0x14F8ED0", Offset = "0x14F8ED0", Length = "0xF0")]
	[Token(Token = "0x6000AF2")]
	public static bool IsSqlType(Type dataType) { }

	[Address(RVA = "0x14F7DE4", Offset = "0x14F7DE4", Length = "0x1C")]
	[Token(Token = "0x6000AF0")]
	internal static bool IsTypeCustomType(StorageType typeCode) { }

	[Address(RVA = "0x14F1D3C", Offset = "0x14F1D3C", Length = "0x70")]
	[Token(Token = "0x6000AEF")]
	internal static bool IsTypeCustomType(Type type) { }

	[Token(Token = "0x6000AE5")]
	public abstract void Set(int recordNo, object value) { }

	[Address(RVA = "0x14F4EDC", Offset = "0x14F4EDC", Length = "0x7C")]
	[Token(Token = "0x6000AE7")]
	public override void SetCapacity(int capacity) { }

	[Address(RVA = "0x14F4E00", Offset = "0x14F4E00", Length = "0x1C")]
	[Token(Token = "0x6000AE6")]
	protected void SetNullBit(int recordNo, bool flag) { }

	[Address(RVA = "0x14F963C", Offset = "0x14F963C", Length = "0x8")]
	[Token(Token = "0x6000AFF")]
	protected void SetNullStorage(BitArray nullbits) { }

	[Token(Token = "0x6000AFE")]
	protected abstract void SetStorage(object store, BitArray nullbits) { }

	[Address(RVA = "0x14F962C", Offset = "0x14F962C", Length = "0x10")]
	[Token(Token = "0x6000AFB")]
	internal void SetStorageInternal(object store, BitArray nullbits) { }

}

