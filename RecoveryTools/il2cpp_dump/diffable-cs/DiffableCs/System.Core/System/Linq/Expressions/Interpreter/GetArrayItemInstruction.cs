namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000E1")]
internal sealed class GetArrayItemInstruction : Instruction
{
	[Token(Token = "0x400020F")]
	internal static readonly GetArrayItemInstruction Instance; //Field offset: 0x0

	[Token(Token = "0x17000146")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DDB98", Offset = "0x13DDB98", Length = "0x8")]
		[Token(Token = "0x60005AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000148")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DDBA8", Offset = "0x13DDBA8", Length = "0x40")]
		[Token(Token = "0x60005AC")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000147")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DDBA0", Offset = "0x13DDBA0", Length = "0x8")]
		[Token(Token = "0x60005AB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DDC84", Offset = "0x13DDC84", Length = "0x5C")]
	[Token(Token = "0x60005AE")]
	private static GetArrayItemInstruction() { }

	[Address(RVA = "0x13DDB90", Offset = "0x13DDB90", Length = "0x8")]
	[Token(Token = "0x60005A9")]
	private GetArrayItemInstruction() { }

	[Address(RVA = "0x13DDB98", Offset = "0x13DDB98", Length = "0x8")]
	[Token(Token = "0x60005AA")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DDBA8", Offset = "0x13DDBA8", Length = "0x40")]
	[Token(Token = "0x60005AC")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DDBA0", Offset = "0x13DDBA0", Length = "0x8")]
	[Token(Token = "0x60005AB")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13DDBE8", Offset = "0x13DDBE8", Length = "0x9C")]
	[Token(Token = "0x60005AD")]
	public virtual int Run(InterpretedFrame frame) { }

}

