namespace System.Linq.Expressions.Interpreter;

[IsReadOnly]
[Token(Token = "0x20000E5")]
internal struct RuntimeLabel
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000212")]
	public readonly int Index; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000213")]
	public readonly int StackDepth; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000214")]
	public readonly int ContinuationStackDepth; //Field offset: 0x8

	[Address(RVA = "0x13DDF5C", Offset = "0x13DDF5C", Length = "0xC")]
	[Token(Token = "0x60005BB")]
	public RuntimeLabel(int index, int continuationStackDepth, int stackDepth) { }

	[Address(RVA = "0x13DDF68", Offset = "0x13DDF68", Length = "0xF0")]
	[Token(Token = "0x60005BC")]
	public virtual string ToString() { }

}

