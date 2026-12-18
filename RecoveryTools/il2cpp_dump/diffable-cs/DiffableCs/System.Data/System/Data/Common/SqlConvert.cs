namespace System.Data.Common;

[Token(Token = "0x20000D0")]
internal static class SqlConvert
{

	[Address(RVA = "0x15062B4", Offset = "0x15062B4", Length = "0xFCC")]
	[Token(Token = "0x6000B86")]
	public static object ChangeType2(object value, StorageType stype, Type type, IFormatProvider formatProvider) { }

	[Address(RVA = "0x15060F4", Offset = "0x15060F4", Length = "0x1C0")]
	[Token(Token = "0x6000B85")]
	public static object ChangeTypeForDefaultValue(object value, Type type, IFormatProvider formatProvider) { }

	[Address(RVA = "0x14EF284", Offset = "0x14EF284", Length = "0x1CD8")]
	[Token(Token = "0x6000B87")]
	public static object ChangeTypeForXML(object value, Type type) { }

	[Address(RVA = "0x150608C", Offset = "0x150608C", Length = "0x68")]
	[Token(Token = "0x6000B84")]
	public static DateTimeOffset ConvertStringToDateTimeOffset(string value, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1505A50", Offset = "0x1505A50", Length = "0x1D4")]
	[Token(Token = "0x6000B80")]
	public static SqlBinary ConvertToSqlBinary(object value) { }

	[Address(RVA = "0x15056B0", Offset = "0x15056B0", Length = "0x1C0")]
	[Token(Token = "0x6000B7E")]
	public static SqlBoolean ConvertToSqlBoolean(object value) { }

	[Address(RVA = "0x15030A0", Offset = "0x15030A0", Length = "0x1D4")]
	[Token(Token = "0x6000B75")]
	public static SqlByte ConvertToSqlByte(object value) { }

	[Address(RVA = "0x1505F40", Offset = "0x1505F40", Length = "0x14C")]
	[Token(Token = "0x6000B83")]
	public static SqlBytes ConvertToSqlBytes(object value) { }

	[Address(RVA = "0x1505DF4", Offset = "0x1505DF4", Length = "0x14C")]
	[Token(Token = "0x6000B82")]
	public static SqlChars ConvertToSqlChars(object value) { }

	[Address(RVA = "0x15054C4", Offset = "0x15054C4", Length = "0x1EC")]
	[Token(Token = "0x6000B7D")]
	public static SqlDateTime ConvertToSqlDateTime(object value) { }

	[Address(RVA = "0x150437C", Offset = "0x150437C", Length = "0x5CC")]
	[Token(Token = "0x6000B7A")]
	public static SqlDecimal ConvertToSqlDecimal(object value) { }

	[Address(RVA = "0x1503D3C", Offset = "0x1503D3C", Length = "0x640")]
	[Token(Token = "0x6000B79")]
	public static SqlDouble ConvertToSqlDouble(object value) { }

	[Address(RVA = "0x1505870", Offset = "0x1505870", Length = "0x1E0")]
	[Token(Token = "0x6000B7F")]
	public static SqlGuid ConvertToSqlGuid(object value) { }

	[Address(RVA = "0x1503274", Offset = "0x1503274", Length = "0x294")]
	[Token(Token = "0x6000B76")]
	public static SqlInt16 ConvertToSqlInt16(object value) { }

	[Address(RVA = "0x1503508", Offset = "0x1503508", Length = "0x3A4")]
	[Token(Token = "0x6000B77")]
	public static SqlInt32 ConvertToSqlInt32(object value) { }

	[Address(RVA = "0x15038AC", Offset = "0x15038AC", Length = "0x490")]
	[Token(Token = "0x6000B78")]
	public static SqlInt64 ConvertToSqlInt64(object value) { }

	[Address(RVA = "0x1504F10", Offset = "0x1504F10", Length = "0x5B4")]
	[Token(Token = "0x6000B7C")]
	public static SqlMoney ConvertToSqlMoney(object value) { }

	[Address(RVA = "0x1504948", Offset = "0x1504948", Length = "0x5C8")]
	[Token(Token = "0x6000B7B")]
	public static SqlSingle ConvertToSqlSingle(object value) { }

	[Address(RVA = "0x1505C24", Offset = "0x1505C24", Length = "0x1D0")]
	[Token(Token = "0x6000B81")]
	public static SqlString ConvertToSqlString(object value) { }

}

