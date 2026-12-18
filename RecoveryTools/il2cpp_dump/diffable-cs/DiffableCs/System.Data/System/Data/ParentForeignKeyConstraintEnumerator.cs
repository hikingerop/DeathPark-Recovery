namespace System.Data;

[Token(Token = "0x200002E")]
internal sealed class ParentForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000FC")]
	private readonly DataTable _table; //Field offset: 0x28

	[Address(RVA = "0x1472300", Offset = "0x1472300", Length = "0x24")]
	[Token(Token = "0x6000373")]
	public ParentForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable) { }

	[Address(RVA = "0x1472324", Offset = "0x1472324", Length = "0x98")]
	[Token(Token = "0x6000374")]
	protected virtual bool IsValidCandidate(Constraint constraint) { }

}

