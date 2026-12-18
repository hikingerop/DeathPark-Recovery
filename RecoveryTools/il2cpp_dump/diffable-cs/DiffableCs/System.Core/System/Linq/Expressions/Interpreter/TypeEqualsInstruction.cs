namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000230")]
internal sealed class TypeEqualsInstruction : Instruction
{
	[Token(Token = "0x40003F3")]
	public static readonly TypeEqualsInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000237")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1412F88", Offset = "0x1412F88", Length = "0x8")]
		[Token(Token = "0x6000ACD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000239")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1412F98", Offset = "0x1412F98", Length = "0x40")]
		[Token(Token = "0x6000ACF")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000238")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1412F90", Offset = "0x1412F90", Length = "0x8")]
		[Token(Token = "0x6000ACE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1413040", Offset = "0x1413040", Length = "0x5C")]
	[Token(Token = "0x6000AD2")]
	private static TypeEqualsInstruction() { }

	[Address(RVA = "0x1412FD8", Offset = "0x1412FD8", Length = "0x8")]
	[Token(Token = "0x6000AD0")]
	private TypeEqualsInstruction() { }

	[Address(RVA = "0x1412F88", Offset = "0x1412F88", Length = "0x8")]
	[Token(Token = "0x6000ACD")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1412F98", Offset = "0x1412F98", Length = "0x40")]
	[Token(Token = "0x6000ACF")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1412F90", Offset = "0x1412F90", Length = "0x8")]
	[Token(Token = "0x6000ACE")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1412FE0", Offset = "0x1412FE0", Length = "0x60")]
	[Token(Token = "0x6000AD1")]
	public virtual int Run(InterpretedFrame frame) { }

}

