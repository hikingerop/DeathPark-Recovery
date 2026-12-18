namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000194")]
internal abstract class ByRefUpdater
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400035A")]
	public readonly int ArgumentIndex; //Field offset: 0x10

	[Address(RVA = "0x1400A14", Offset = "0x1400A14", Length = "0x28")]
	[Token(Token = "0x60008B8")]
	public ByRefUpdater(int argumentIndex) { }

	[Address(RVA = "0x1400A3C", Offset = "0x1400A3C", Length = "0x4")]
	[Token(Token = "0x60008BA")]
	public override void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	[Token(Token = "0x60008B9")]
	public abstract void Update(InterpretedFrame frame, object value) { }

}

