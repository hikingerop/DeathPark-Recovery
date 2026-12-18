namespace System.Data;

[Token(Token = "0x200002B")]
internal class ConstraintEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F8")]
	private IEnumerator _tables; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F9")]
	private IEnumerator _constraints; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000FA")]
	private Constraint _currentObject; //Field offset: 0x20

	[Token(Token = "0x1700007F")]
	protected Constraint CurrentObject
	{
		[Address(RVA = "0x147214C", Offset = "0x147214C", Length = "0x8")]
		[Token(Token = "0x600036D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1471E08", Offset = "0x1471E08", Length = "0x54")]
	[Token(Token = "0x6000369")]
	public ConstraintEnumerator(DataSet dataSet) { }

	[Address(RVA = "0x147214C", Offset = "0x147214C", Length = "0x8")]
	[Token(Token = "0x600036D")]
	protected Constraint get_CurrentObject() { }

	[Address(RVA = "0x147213C", Offset = "0x147213C", Length = "0x8")]
	[Token(Token = "0x600036B")]
	public Constraint GetConstraint() { }

	[Address(RVA = "0x1471E5C", Offset = "0x1471E5C", Length = "0x2E0")]
	[Token(Token = "0x600036A")]
	public bool GetNext() { }

	[Address(RVA = "0x1472144", Offset = "0x1472144", Length = "0x8")]
	[Token(Token = "0x600036C")]
	protected override bool IsValidCandidate(Constraint constraint) { }

}

