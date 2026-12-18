namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001D1")]
internal abstract class NegateInstruction : Instruction
{
	[Token(Token = "0x20001D6")]
	private sealed class NegateDouble : NegateInstruction
	{

		[Address(RVA = "0x14099DC", Offset = "0x14099DC", Length = "0x8")]
		[Token(Token = "0x60009D3")]
		public NegateDouble() { }

		[Address(RVA = "0x1409C00", Offset = "0x1409C00", Length = "0x90")]
		[Token(Token = "0x60009D2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D2")]
	private sealed class NegateInt16 : NegateInstruction
	{

		[Address(RVA = "0x14099BC", Offset = "0x14099BC", Length = "0x8")]
		[Token(Token = "0x60009CB")]
		public NegateInt16() { }

		[Address(RVA = "0x14099E4", Offset = "0x14099E4", Length = "0x7C")]
		[Token(Token = "0x60009CA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D3")]
	private sealed class NegateInt32 : NegateInstruction
	{

		[Address(RVA = "0x14099C4", Offset = "0x14099C4", Length = "0x8")]
		[Token(Token = "0x60009CD")]
		public NegateInt32() { }

		[Address(RVA = "0x1409A60", Offset = "0x1409A60", Length = "0x7C")]
		[Token(Token = "0x60009CC")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D4")]
	private sealed class NegateInt64 : NegateInstruction
	{

		[Address(RVA = "0x14099CC", Offset = "0x14099CC", Length = "0x8")]
		[Token(Token = "0x60009CF")]
		public NegateInt64() { }

		[Address(RVA = "0x1409ADC", Offset = "0x1409ADC", Length = "0x94")]
		[Token(Token = "0x60009CE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D5")]
	private sealed class NegateSingle : NegateInstruction
	{

		[Address(RVA = "0x14099D4", Offset = "0x14099D4", Length = "0x8")]
		[Token(Token = "0x60009D1")]
		public NegateSingle() { }

		[Address(RVA = "0x1409B70", Offset = "0x1409B70", Length = "0x90")]
		[Token(Token = "0x60009D0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x400039C")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x400039D")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x400039E")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x400039F")]
	private static Instruction s_Single; //Field offset: 0x18
	[Token(Token = "0x40003A0")]
	private static Instruction s_Double; //Field offset: 0x20

	[Token(Token = "0x17000201")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x14096E0", Offset = "0x14096E0", Length = "0x8")]
		[Token(Token = "0x60009C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000203")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14096F0", Offset = "0x14096F0", Length = "0x40")]
		[Token(Token = "0x60009C7")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000202")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14096E8", Offset = "0x14096E8", Length = "0x8")]
		[Token(Token = "0x60009C6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1409730", Offset = "0x1409730", Length = "0x8")]
	[Token(Token = "0x60009C8")]
	private NegateInstruction() { }

	[Address(RVA = "0x1409738", Offset = "0x1409738", Length = "0x284")]
	[Token(Token = "0x60009C9")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x14096E0", Offset = "0x14096E0", Length = "0x8")]
	[Token(Token = "0x60009C5")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x14096F0", Offset = "0x14096F0", Length = "0x40")]
	[Token(Token = "0x60009C7")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14096E8", Offset = "0x14096E8", Length = "0x8")]
	[Token(Token = "0x60009C6")]
	public virtual int get_ProducedStack() { }

}

