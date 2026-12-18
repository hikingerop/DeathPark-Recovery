namespace System.Data;

[Token(Token = "0x200006B")]
internal sealed class NameNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000232")]
	internal string _name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000233")]
	internal bool _found; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000234")]
	internal DataColumn _column; //Field offset: 0x28

	[Token(Token = "0x170000E4")]
	internal virtual bool IsSqlColumn
	{
		[Address(RVA = "0x1494C1C", Offset = "0x1494C1C", Length = "0x18")]
		[Token(Token = "0x60005E5")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x1492C84", Offset = "0x1492C84", Length = "0x50")]
	[Token(Token = "0x60005E3")]
	internal NameNode(DataTable table, Char[] text, int start, int pos) { }

	[Address(RVA = "0x1493344", Offset = "0x1493344", Length = "0x2C")]
	[Token(Token = "0x60005E4")]
	internal NameNode(DataTable table, string name) { }

	[Address(RVA = "0x1494C34", Offset = "0x1494C34", Length = "0x1EC")]
	[Token(Token = "0x60005E6")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1495014", Offset = "0x1495014", Length = "0x7C")]
	[Token(Token = "0x60005EE")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x1494E20", Offset = "0x1494E20", Length = "0x24")]
	[Token(Token = "0x60005E7")]
	internal virtual object Eval() { }

	[Address(RVA = "0x1494E44", Offset = "0x1494E44", Length = "0x9C")]
	[Token(Token = "0x60005E8")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1494EE0", Offset = "0x1494EE0", Length = "0x30")]
	[Token(Token = "0x60005E9")]
	internal virtual object Eval(Int32[] records) { }

	[Address(RVA = "0x1494C1C", Offset = "0x1494C1C", Length = "0x18")]
	[Token(Token = "0x60005E5")]
	internal virtual bool get_IsSqlColumn() { }

	[Address(RVA = "0x1494F6C", Offset = "0x1494F6C", Length = "0x54")]
	[Token(Token = "0x60005EC")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x1494FC0", Offset = "0x1494FC0", Length = "0x54")]
	[Token(Token = "0x60005ED")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x1494F10", Offset = "0x1494F10", Length = "0x8")]
	[Token(Token = "0x60005EA")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x1494F18", Offset = "0x1494F18", Length = "0x54")]
	[Token(Token = "0x60005EB")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x1495090", Offset = "0x1495090", Length = "0x4")]
	[Token(Token = "0x60005EF")]
	internal virtual ExpressionNode Optimize() { }

	[Address(RVA = "0x14929E0", Offset = "0x14929E0", Length = "0x1E8")]
	[Token(Token = "0x60005F0")]
	internal static string ParseName(Char[] text, int start, int pos) { }

}

