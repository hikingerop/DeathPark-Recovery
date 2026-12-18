namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200023F")]
internal sealed class CastReferenceToEnumInstruction : CastInstruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400040C")]
	private readonly Type _t; //Field offset: 0x10

	[Address(RVA = "0x14142A0", Offset = "0x14142A0", Length = "0x28")]
	[Token(Token = "0x6000AFA")]
	public CastReferenceToEnumInstruction(Type t) { }

	[Address(RVA = "0x14142C8", Offset = "0x14142C8", Length = "0x414")]
	[Token(Token = "0x6000AFB")]
	public virtual int Run(InterpretedFrame frame) { }

}

