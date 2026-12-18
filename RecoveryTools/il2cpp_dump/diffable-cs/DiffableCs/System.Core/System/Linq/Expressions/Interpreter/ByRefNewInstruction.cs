namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001DC")]
internal class ByRefNewInstruction : NewInstruction
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003A6")]
	private readonly ByRefUpdater[] _byrefArgs; //Field offset: 0x20

	[Token(Token = "0x1700020A")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140A6C0", Offset = "0x140A6C0", Length = "0x40")]
		[Token(Token = "0x60009E7")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x140A680", Offset = "0x140A680", Length = "0x40")]
	[Token(Token = "0x60009E6")]
	internal ByRefNewInstruction(ConstructorInfo target, int argumentCount, ByRefUpdater[] byrefArgs) { }

	[Address(RVA = "0x140A6C0", Offset = "0x140A6C0", Length = "0x40")]
	[Token(Token = "0x60009E7")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140A700", Offset = "0x140A700", Length = "0x21C")]
	[Token(Token = "0x60009E8")]
	public virtual int Run(InterpretedFrame frame) { }

}

