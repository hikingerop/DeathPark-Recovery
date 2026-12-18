namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200023E")]
internal sealed class CastToEnumInstruction : CastInstruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400040B")]
	private readonly Type _t; //Field offset: 0x10

	[Address(RVA = "0x14141F8", Offset = "0x14141F8", Length = "0x28")]
	[Token(Token = "0x6000AF8")]
	public CastToEnumInstruction(Type t) { }

	[Address(RVA = "0x1414220", Offset = "0x1414220", Length = "0x80")]
	[Token(Token = "0x6000AF9")]
	public virtual int Run(InterpretedFrame frame) { }

}

