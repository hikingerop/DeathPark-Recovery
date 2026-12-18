namespace System.Data;

[Token(Token = "0x200005B")]
internal sealed class LikeNode : BinaryNode
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E0")]
	private int _kind; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001E1")]
	private string _pattern; //Field offset: 0x38

	[Address(RVA = "0x148F8AC", Offset = "0x148F8AC", Length = "0x44")]
	[Token(Token = "0x6000546")]
	internal LikeNode(DataTable table, int op, ExpressionNode left, ExpressionNode right) { }

	[Address(RVA = "0x148FDF4", Offset = "0x148FDF4", Length = "0x2BC")]
	[Token(Token = "0x6000548")]
	internal string AnalyzePattern(string pat) { }

	[Address(RVA = "0x148F8F0", Offset = "0x148F8F0", Length = "0x504")]
	[Token(Token = "0x6000547")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

}

