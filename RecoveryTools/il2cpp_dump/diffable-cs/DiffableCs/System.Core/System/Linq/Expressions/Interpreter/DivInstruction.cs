namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000108")]
internal abstract class DivInstruction : Instruction
{
	[Token(Token = "0x2000110")]
	private sealed class DivDouble : DivInstruction
	{

		[Address(RVA = "0x13E2A84", Offset = "0x13E2A84", Length = "0x8")]
		[Token(Token = "0x600067D")]
		public DivDouble() { }

		[Address(RVA = "0x13E3294", Offset = "0x13E3294", Length = "0x128")]
		[Token(Token = "0x600067C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000109")]
	private sealed class DivInt16 : DivInstruction
	{

		[Address(RVA = "0x13E2A4C", Offset = "0x13E2A4C", Length = "0x8")]
		[Token(Token = "0x600066F")]
		public DivInt16() { }

		[Address(RVA = "0x13E2A8C", Offset = "0x13E2A8C", Length = "0x128")]
		[Token(Token = "0x600066E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010A")]
	private sealed class DivInt32 : DivInstruction
	{

		[Address(RVA = "0x13E2A54", Offset = "0x13E2A54", Length = "0x8")]
		[Token(Token = "0x6000671")]
		public DivInt32() { }

		[Address(RVA = "0x13E2BB4", Offset = "0x13E2BB4", Length = "0x118")]
		[Token(Token = "0x6000670")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010B")]
	private sealed class DivInt64 : DivInstruction
	{

		[Address(RVA = "0x13E2A5C", Offset = "0x13E2A5C", Length = "0x8")]
		[Token(Token = "0x6000673")]
		public DivInt64() { }

		[Address(RVA = "0x13E2CCC", Offset = "0x13E2CCC", Length = "0x128")]
		[Token(Token = "0x6000672")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010F")]
	private sealed class DivSingle : DivInstruction
	{

		[Address(RVA = "0x13E2A7C", Offset = "0x13E2A7C", Length = "0x8")]
		[Token(Token = "0x600067B")]
		public DivSingle() { }

		[Address(RVA = "0x13E316C", Offset = "0x13E316C", Length = "0x128")]
		[Token(Token = "0x600067A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010C")]
	private sealed class DivUInt16 : DivInstruction
	{

		[Address(RVA = "0x13E2A64", Offset = "0x13E2A64", Length = "0x8")]
		[Token(Token = "0x6000675")]
		public DivUInt16() { }

		[Address(RVA = "0x13E2DF4", Offset = "0x13E2DF4", Length = "0x128")]
		[Token(Token = "0x6000674")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010D")]
	private sealed class DivUInt32 : DivInstruction
	{

		[Address(RVA = "0x13E2A6C", Offset = "0x13E2A6C", Length = "0x8")]
		[Token(Token = "0x6000677")]
		public DivUInt32() { }

		[Address(RVA = "0x13E2F1C", Offset = "0x13E2F1C", Length = "0x128")]
		[Token(Token = "0x6000676")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200010E")]
	private sealed class DivUInt64 : DivInstruction
	{

		[Address(RVA = "0x13E2A74", Offset = "0x13E2A74", Length = "0x8")]
		[Token(Token = "0x6000679")]
		public DivUInt64() { }

		[Address(RVA = "0x13E3044", Offset = "0x13E3044", Length = "0x128")]
		[Token(Token = "0x6000678")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000249")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x400024A")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x400024B")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x400024C")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x400024D")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x400024E")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x400024F")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x4000250")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x1700018F")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E2658", Offset = "0x13E2658", Length = "0x8")]
		[Token(Token = "0x6000669")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000191")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E2668", Offset = "0x13E2668", Length = "0x40")]
		[Token(Token = "0x600066B")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000190")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E2660", Offset = "0x13E2660", Length = "0x8")]
		[Token(Token = "0x600066A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E26A8", Offset = "0x13E26A8", Length = "0x8")]
	[Token(Token = "0x600066C")]
	private DivInstruction() { }

	[Address(RVA = "0x13E26B0", Offset = "0x13E26B0", Length = "0x39C")]
	[Token(Token = "0x600066D")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13E2658", Offset = "0x13E2658", Length = "0x8")]
	[Token(Token = "0x6000669")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E2668", Offset = "0x13E2668", Length = "0x40")]
	[Token(Token = "0x600066B")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E2660", Offset = "0x13E2660", Length = "0x8")]
	[Token(Token = "0x600066A")]
	public virtual int get_ProducedStack() { }

}

