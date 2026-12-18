namespace System.Data;

[Token(Token = "0x200002D")]
internal sealed class ChildForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000FB")]
	private readonly DataTable _table; //Field offset: 0x28

	[Address(RVA = "0x1472248", Offset = "0x1472248", Length = "0x24")]
	[Token(Token = "0x6000371")]
	public ChildForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable) { }

	[Address(RVA = "0x147226C", Offset = "0x147226C", Length = "0x94")]
	[Token(Token = "0x6000372")]
	protected virtual bool IsValidCandidate(Constraint constraint) { }

}

