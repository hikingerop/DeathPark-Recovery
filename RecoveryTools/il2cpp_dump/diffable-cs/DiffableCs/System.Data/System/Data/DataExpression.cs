namespace System.Data;

[Token(Token = "0x200005D")]
internal sealed class DataExpression : IFilter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E3")]
	internal string _originalExpression; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E4")]
	private bool _parsed; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40001E5")]
	private bool _bound; //Field offset: 0x19
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001E6")]
	private ExpressionNode _expr; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001E7")]
	private DataTable _table; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E8")]
	private readonly StorageType _storageType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001E9")]
	private readonly Type _dataType; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001EA")]
	private DataColumn[] _dependency; //Field offset: 0x40

	[Token(Token = "0x170000DF")]
	internal string Expression
	{
		[Address(RVA = "0x1491C58", Offset = "0x1491C58", Length = "0x50")]
		[Token(Token = "0x6000558")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170000E0")]
	internal bool HasValue
	{
		[Address(RVA = "0x1491CA8", Offset = "0x1491CA8", Length = "0x10")]
		[Token(Token = "0x6000559")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x1485138", Offset = "0x1485138", Length = "0x8")]
	[Token(Token = "0x6000556")]
	internal DataExpression(DataTable table, string expression) { }

	[Address(RVA = "0x1490AA8", Offset = "0x1490AA8", Length = "0x1AC")]
	[Token(Token = "0x6000557")]
	internal DataExpression(DataTable table, string expression, Type type) { }

	[Address(RVA = "0x1491B70", Offset = "0x1491B70", Length = "0xE8")]
	[Token(Token = "0x600055A")]
	internal void Bind(DataTable table) { }

	[Address(RVA = "0x1487930", Offset = "0x1487930", Length = "0x1C")]
	[Token(Token = "0x600055B")]
	internal bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x1491CB8", Offset = "0x1491CB8", Length = "0xC")]
	[Token(Token = "0x600055C")]
	internal object Evaluate() { }

	[Address(RVA = "0x1491CC4", Offset = "0x1491CC4", Length = "0x22C")]
	[Token(Token = "0x600055D")]
	internal object Evaluate(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1491C58", Offset = "0x1491C58", Length = "0x50")]
	[Token(Token = "0x6000558")]
	internal string get_Expression() { }

	[Address(RVA = "0x1491CA8", Offset = "0x1491CA8", Length = "0x10")]
	[Token(Token = "0x6000559")]
	internal bool get_HasValue() { }

	[Address(RVA = "0x14920EC", Offset = "0x14920EC", Length = "0x8")]
	[Token(Token = "0x600055F")]
	internal DataColumn[] GetDependency() { }

	[Address(RVA = "0x1492164", Offset = "0x1492164", Length = "0x18")]
	[Token(Token = "0x6000562")]
	internal bool HasLocalAggregate() { }

	[Address(RVA = "0x149217C", Offset = "0x149217C", Length = "0x18")]
	[Token(Token = "0x6000563")]
	internal bool HasRemoteAggregate() { }

	[Address(RVA = "0x1491F7C", Offset = "0x1491F7C", Length = "0xDC")]
	[Token(Token = "0x600055E")]
	public override bool Invoke(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x14920F4", Offset = "0x14920F4", Length = "0x18")]
	[Token(Token = "0x6000560")]
	internal bool IsTableAggregate() { }

	[Address(RVA = "0x149210C", Offset = "0x149210C", Length = "0x58")]
	[Token(Token = "0x6000561")]
	internal static bool IsUnknown(object value) { }

	[Address(RVA = "0x148EA40", Offset = "0x148EA40", Length = "0x280")]
	[Token(Token = "0x6000564")]
	internal static bool ToBoolean(object value) { }

}

