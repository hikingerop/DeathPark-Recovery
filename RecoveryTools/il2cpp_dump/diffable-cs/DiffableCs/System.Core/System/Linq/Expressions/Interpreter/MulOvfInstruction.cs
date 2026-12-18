namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001CA")]
internal abstract class MulOvfInstruction : Instruction
{
	[Token(Token = "0x20001CB")]
	private sealed class MulOvfInt16 : MulOvfInstruction
	{

		[Address(RVA = "0x1408AA4", Offset = "0x1408AA4", Length = "0x8")]
		[Token(Token = "0x60009BA")]
		public MulOvfInt16() { }

		[Address(RVA = "0x1408AD4", Offset = "0x1408AD4", Length = "0x240")]
		[Token(Token = "0x60009B9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001CC")]
	private sealed class MulOvfInt32 : MulOvfInstruction
	{

		[Address(RVA = "0x1408AAC", Offset = "0x1408AAC", Length = "0x8")]
		[Token(Token = "0x60009BC")]
		public MulOvfInt32() { }

		[Address(RVA = "0x1408D14", Offset = "0x1408D14", Length = "0x208")]
		[Token(Token = "0x60009BB")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001CD")]
	private sealed class MulOvfInt64 : MulOvfInstruction
	{

		[Address(RVA = "0x1408AB4", Offset = "0x1408AB4", Length = "0x8")]
		[Token(Token = "0x60009BE")]
		public MulOvfInt64() { }

		[Address(RVA = "0x1408F1C", Offset = "0x1408F1C", Length = "0x1F4")]
		[Token(Token = "0x60009BD")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001CE")]
	private sealed class MulOvfUInt16 : MulOvfInstruction
	{

		[Address(RVA = "0x1408ABC", Offset = "0x1408ABC", Length = "0x8")]
		[Token(Token = "0x60009C0")]
		public MulOvfUInt16() { }

		[Address(RVA = "0x1409110", Offset = "0x1409110", Length = "0x254")]
		[Token(Token = "0x60009BF")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001CF")]
	private sealed class MulOvfUInt32 : MulOvfInstruction
	{

		[Address(RVA = "0x1408AC4", Offset = "0x1408AC4", Length = "0x8")]
		[Token(Token = "0x60009C2")]
		public MulOvfUInt32() { }

		[Address(RVA = "0x1409364", Offset = "0x1409364", Length = "0x1C0")]
		[Token(Token = "0x60009C1")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001D0")]
	private sealed class MulOvfUInt64 : MulOvfInstruction
	{

		[Address(RVA = "0x1408ACC", Offset = "0x1408ACC", Length = "0x8")]
		[Token(Token = "0x60009C4")]
		public MulOvfUInt64() { }

		[Address(RVA = "0x1409524", Offset = "0x1409524", Length = "0x1BC")]
		[Token(Token = "0x60009C3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000396")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x4000397")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x4000398")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x4000399")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x400039A")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x400039B")]
	private static Instruction s_UInt64; //Field offset: 0x28

	[Token(Token = "0x170001FE")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1408784", Offset = "0x1408784", Length = "0x8")]
		[Token(Token = "0x60009B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000200")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1408794", Offset = "0x1408794", Length = "0x40")]
		[Token(Token = "0x60009B6")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001FF")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140878C", Offset = "0x140878C", Length = "0x8")]
		[Token(Token = "0x60009B5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14087D4", Offset = "0x14087D4", Length = "0x8")]
	[Token(Token = "0x60009B7")]
	private MulOvfInstruction() { }

	[Address(RVA = "0x14087DC", Offset = "0x14087DC", Length = "0x2C8")]
	[Token(Token = "0x60009B8")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1408784", Offset = "0x1408784", Length = "0x8")]
	[Token(Token = "0x60009B4")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1408794", Offset = "0x1408794", Length = "0x40")]
	[Token(Token = "0x60009B6")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140878C", Offset = "0x140878C", Length = "0x8")]
	[Token(Token = "0x60009B5")]
	public virtual int get_ProducedStack() { }

}

