namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001D7")]
internal abstract class NegateCheckedInstruction : Instruction
{
	[Token(Token = "0x20001D9")]
	private sealed class NegateCheckedInt16 : NegateCheckedInstruction
	{

		[Address(RVA = "0x1409EA0", Offset = "0x1409EA0", Length = "0x8")]
		[Token(Token = "0x60009DC")]
		public NegateCheckedInt16() { }

		[Address(RVA = "0x1409FCC", Offset = "0x1409FCC", Length = "0x130")]
		[Token(Token = "0x60009DB")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D8")]
	private sealed class NegateCheckedInt32 : NegateCheckedInstruction
	{

		[Address(RVA = "0x1409EA8", Offset = "0x1409EA8", Length = "0x8")]
		[Token(Token = "0x60009DA")]
		public NegateCheckedInt32() { }

		[Address(RVA = "0x1409EB8", Offset = "0x1409EB8", Length = "0x114")]
		[Token(Token = "0x60009D9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001DA")]
	private sealed class NegateCheckedInt64 : NegateCheckedInstruction
	{

		[Address(RVA = "0x1409EB0", Offset = "0x1409EB0", Length = "0x8")]
		[Token(Token = "0x60009DE")]
		public NegateCheckedInt64() { }

		[Address(RVA = "0x140A0FC", Offset = "0x140A0FC", Length = "0x110")]
		[Token(Token = "0x60009DD")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003A1")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40003A2")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40003A3")]
	private static Instruction s_Int64; //Field offset: 0x10

	[Token(Token = "0x17000204")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1409C90", Offset = "0x1409C90", Length = "0x8")]
		[Token(Token = "0x60009D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000206")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1409CA0", Offset = "0x1409CA0", Length = "0x40")]
		[Token(Token = "0x60009D6")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000205")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1409C98", Offset = "0x1409C98", Length = "0x8")]
		[Token(Token = "0x60009D5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1409CE0", Offset = "0x1409CE0", Length = "0x8")]
	[Token(Token = "0x60009D7")]
	private NegateCheckedInstruction() { }

	[Address(RVA = "0x1409CE8", Offset = "0x1409CE8", Length = "0x1B8")]
	[Token(Token = "0x60009D8")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1409C90", Offset = "0x1409C90", Length = "0x8")]
	[Token(Token = "0x60009D4")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1409CA0", Offset = "0x1409CA0", Length = "0x40")]
	[Token(Token = "0x60009D6")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1409C98", Offset = "0x1409C98", Length = "0x8")]
	[Token(Token = "0x60009D5")]
	public virtual int get_ProducedStack() { }

}

