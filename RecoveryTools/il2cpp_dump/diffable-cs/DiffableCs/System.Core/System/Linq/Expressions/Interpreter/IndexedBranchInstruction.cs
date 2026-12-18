namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000EF")]
internal abstract class IndexedBranchInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000224")]
	internal readonly int _labelIndex; //Field offset: 0x10

	[Address(RVA = "0x13DFF88", Offset = "0x13DFF88", Length = "0x28")]
	[Token(Token = "0x60005F7")]
	public IndexedBranchInstruction(int labelIndex) { }

	[Address(RVA = "0x13DFFB0", Offset = "0x13DFFB0", Length = "0x48")]
	[Token(Token = "0x60005F8")]
	public RuntimeLabel GetLabel(InterpretedFrame frame) { }

	[Address(RVA = "0x13DFFF8", Offset = "0x13DFFF8", Length = "0xEC")]
	[Token(Token = "0x60005F9")]
	public virtual string ToDebugString(int instructionIndex, object cookie, Func<Int32, Int32> labelIndexer, IReadOnlyList<Object> objects) { }

	[Address(RVA = "0x13E00E4", Offset = "0x13E00E4", Length = "0x94")]
	[Token(Token = "0x60005FA")]
	public virtual string ToString() { }

}

