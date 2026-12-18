namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E9")]
internal class ByRefMethodInfoCallInstruction : MethodInfoCallInstruction
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400021C")]
	private readonly ByRefUpdater[] _byrefArgs; //Field offset: 0x20

	[Token(Token = "0x17000156")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DF1D4", Offset = "0x13DF1D4", Length = "0x78")]
		[Token(Token = "0x60005D9")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x13DF194", Offset = "0x13DF194", Length = "0x40")]
	[Token(Token = "0x60005D8")]
	internal ByRefMethodInfoCallInstruction(MethodInfo target, int argumentCount, ByRefUpdater[] byrefArgs) { }

	[Address(RVA = "0x13DF1D4", Offset = "0x13DF1D4", Length = "0x78")]
	[Token(Token = "0x60005D9")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DF24C", Offset = "0x13DF24C", Length = "0x4A8")]
	[Token(Token = "0x60005DA")]
	public virtual int Run(InterpretedFrame frame) { }

}

