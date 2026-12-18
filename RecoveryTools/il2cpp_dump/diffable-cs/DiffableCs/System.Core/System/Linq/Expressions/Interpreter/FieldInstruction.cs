namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000135")]
internal abstract class FieldInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000273")]
	protected readonly FieldInfo _field; //Field offset: 0x10

	[Address(RVA = "0x13E5E6C", Offset = "0x13E5E6C", Length = "0x28")]
	[Token(Token = "0x60006CC")]
	public FieldInstruction(FieldInfo field) { }

	[Address(RVA = "0x13E5E9C", Offset = "0x13E5E9C", Length = "0xA0")]
	[Token(Token = "0x60006CD")]
	public virtual string ToString() { }

}

