namespace System.Data;

[Token(Token = "0x2000059")]
internal class BinaryNode : ExpressionNode
{
	[Token(Token = "0x200005A")]
	private enum DataTypePrecedence
	{
		SqlDateTime = 25,
		DateTimeOffset = 24,
		DateTime = 23,
		TimeSpan = 20,
		SqlDouble = 19,
		Double = 18,
		SqlSingle = 17,
		Single = 16,
		SqlDecimal = 15,
		Decimal = 14,
		SqlMoney = 13,
		UInt64 = 12,
		SqlInt64 = 11,
		Int64 = 10,
		UInt32 = 9,
		SqlInt32 = 8,
		Int32 = 7,
		UInt16 = 6,
		SqlInt16 = 5,
		Int16 = 4,
		Byte = 3,
		SqlByte = 2,
		SByte = 1,
		Error = 0,
		SqlBoolean = -1,
		Boolean = -2,
		SqlGuid = -3,
		SqlString = -4,
		String = -5,
		SqlXml = -6,
		SqlChars = -7,
		Char = -8,
		SqlBytes = -9,
		SqlBinary = -10,
	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001BA")]
	internal int _op; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001BB")]
	internal ExpressionNode _left; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001BC")]
	internal ExpressionNode _right; //Field offset: 0x28

	[Address(RVA = "0x1487950", Offset = "0x1487950", Length = "0x44")]
	[Token(Token = "0x600052F")]
	internal BinaryNode(DataTable table, int op, ExpressionNode left, ExpressionNode right) { }

	[Address(RVA = "0x148D9F0", Offset = "0x148D9F0", Length = "0xFE4")]
	[Token(Token = "0x600053D")]
	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op, CompareInfo comparer) { }

	[Address(RVA = "0x148D9E8", Offset = "0x148D9E8", Length = "0x8")]
	[Token(Token = "0x600053C")]
	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op) { }

	[Address(RVA = "0x1487994", Offset = "0x1487994", Length = "0x54")]
	[Token(Token = "0x6000530")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x148D300", Offset = "0x148D300", Length = "0x64")]
	[Token(Token = "0x6000538")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x14879E8", Offset = "0x14879E8", Length = "0x14")]
	[Token(Token = "0x6000531")]
	internal virtual object Eval() { }

	[Address(RVA = "0x14879FC", Offset = "0x14879FC", Length = "0x1C")]
	[Token(Token = "0x6000532")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x148D1C4", Offset = "0x148D1C4", Length = "0x1C")]
	[Token(Token = "0x6000533")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x148D9B0", Offset = "0x148D9B0", Length = "0x38")]
	[Token(Token = "0x600053B")]
	private static object Eval(ExpressionNode expr, DataRow row, DataRowVersion version, Int32[] recordNos) { }

	[Address(RVA = "0x1487A18", Offset = "0x1487A18", Length = "0x57AC")]
	[Token(Token = "0x600053E")]
	private object EvalBinaryOp(int op, ExpressionNode left, ExpressionNode right, DataRow row, DataRowVersion version, Int32[] recordNos) { }

	[Address(RVA = "0x148F560", Offset = "0x148F560", Length = "0x24")]
	[Token(Token = "0x600053F")]
	private DataTypePrecedence GetPrecedence(StorageType storageType) { }

	[Address(RVA = "0x148F584", Offset = "0x148F584", Length = "0x24")]
	[Token(Token = "0x6000540")]
	private static StorageType GetPrecedenceType(DataTypePrecedence code) { }

	[Address(RVA = "0x148D270", Offset = "0x148D270", Length = "0x48")]
	[Token(Token = "0x6000536")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x148D2B8", Offset = "0x148D2B8", Length = "0x48")]
	[Token(Token = "0x6000537")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x148D1E0", Offset = "0x148D1E0", Length = "0x48")]
	[Token(Token = "0x6000534")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x148F5A8", Offset = "0x148F5A8", Length = "0x7C")]
	[Token(Token = "0x6000541")]
	private bool IsMixed(StorageType left, StorageType right) { }

	[Address(RVA = "0x148F664", Offset = "0x148F664", Length = "0x84")]
	[Token(Token = "0x6000542")]
	private bool IsMixedSql(StorageType left, StorageType right) { }

	[Address(RVA = "0x148D228", Offset = "0x148D228", Length = "0x48")]
	[Token(Token = "0x6000535")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x148D364", Offset = "0x148D364", Length = "0x224")]
	[Token(Token = "0x6000539")]
	internal virtual ExpressionNode Optimize() { }

	[Address(RVA = "0x148ECC0", Offset = "0x148ECC0", Length = "0x3E8")]
	[Token(Token = "0x6000544")]
	internal StorageType ResultSqlType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	[Address(RVA = "0x148F0A8", Offset = "0x148F0A8", Length = "0x36C")]
	[Token(Token = "0x6000543")]
	internal StorageType ResultType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	[Address(RVA = "0x148D8B4", Offset = "0x148D8B4", Length = "0x30")]
	[Token(Token = "0x600053A")]
	internal void SetTypeMismatchError(int op, Type left, Type right) { }

	[Address(RVA = "0x148F85C", Offset = "0x148F85C", Length = "0x30")]
	[Token(Token = "0x6000545")]
	private int SqlResultType(int typeCode) { }

}

