namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200019F")]
internal abstract class LocalAccessInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000372")]
	internal readonly int _index; //Field offset: 0x10

	[Address(RVA = "0x14045DC", Offset = "0x14045DC", Length = "0x28")]
	[Token(Token = "0x6000923")]
	protected LocalAccessInstruction(int index) { }

	[Address(RVA = "0x1404604", Offset = "0x1404604", Length = "0x180")]
	[Token(Token = "0x6000924")]
	public virtual string ToDebugString(int instructionIndex, object cookie, Func<Int32, Int32> labelIndexer, IReadOnlyList<Object> objects) { }

}

