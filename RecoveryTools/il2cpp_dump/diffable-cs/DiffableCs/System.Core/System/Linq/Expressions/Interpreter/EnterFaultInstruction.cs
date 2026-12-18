namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000F5")]
internal sealed class EnterFaultInstruction : IndexedBranchInstruction
{
	[Token(Token = "0x400022E")]
	private static readonly EnterFaultInstruction[] s_cache; //Field offset: 0x0

	[Token(Token = "0x17000174")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E11AC", Offset = "0x13E11AC", Length = "0x40")]
		[Token(Token = "0x600061E")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000175")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E11EC", Offset = "0x13E11EC", Length = "0x8")]
		[Token(Token = "0x600061F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E1330", Offset = "0x13E1330", Length = "0x68")]
	[Token(Token = "0x6000622")]
	private static EnterFaultInstruction() { }

	[Address(RVA = "0x13E1184", Offset = "0x13E1184", Length = "0x28")]
	[Token(Token = "0x600061D")]
	private EnterFaultInstruction(int labelIndex) { }

	[Address(RVA = "0x13E11F4", Offset = "0x13E11F4", Length = "0xF4")]
	[Token(Token = "0x6000620")]
	internal static EnterFaultInstruction Create(int labelIndex) { }

	[Address(RVA = "0x13E11AC", Offset = "0x13E11AC", Length = "0x40")]
	[Token(Token = "0x600061E")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E11EC", Offset = "0x13E11EC", Length = "0x8")]
	[Token(Token = "0x600061F")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E12E8", Offset = "0x13E12E8", Length = "0x48")]
	[Token(Token = "0x6000621")]
	public virtual int Run(InterpretedFrame frame) { }

}

