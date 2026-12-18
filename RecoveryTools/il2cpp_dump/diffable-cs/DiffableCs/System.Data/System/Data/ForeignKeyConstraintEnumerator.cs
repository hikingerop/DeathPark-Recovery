namespace System.Data;

[Token(Token = "0x200002C")]
internal class ForeignKeyConstraintEnumerator : ConstraintEnumerator
{

	[Address(RVA = "0x1472154", Offset = "0x1472154", Length = "0x4")]
	[Token(Token = "0x600036E")]
	public ForeignKeyConstraintEnumerator(DataSet dataSet) { }

	[Address(RVA = "0x14721D0", Offset = "0x14721D0", Length = "0x78")]
	[Token(Token = "0x6000370")]
	public ForeignKeyConstraint GetForeignKeyConstraint() { }

	[Address(RVA = "0x1472158", Offset = "0x1472158", Length = "0x78")]
	[Token(Token = "0x600036F")]
	protected virtual bool IsValidCandidate(Constraint constraint) { }

}

