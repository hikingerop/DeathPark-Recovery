namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001C1")]
internal abstract class MulInstruction : Instruction
{
	[Token(Token = "0x20001C9")]
	private sealed class MulDouble : MulInstruction
	{

		[Address(RVA = "0x1407E50", Offset = "0x1407E50", Length = "0x8")]
		[Token(Token = "0x60009B3")]
		public MulDouble() { }

		[Address(RVA = "0x140865C", Offset = "0x140865C", Length = "0x128")]
		[Token(Token = "0x60009B2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C2")]
	private sealed class MulInt16 : MulInstruction
	{

		[Address(RVA = "0x1407E18", Offset = "0x1407E18", Length = "0x8")]
		[Token(Token = "0x60009A5")]
		public MulInt16() { }

		[Address(RVA = "0x1407E58", Offset = "0x1407E58", Length = "0x128")]
		[Token(Token = "0x60009A4")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C3")]
	private sealed class MulInt32 : MulInstruction
	{

		[Address(RVA = "0x1407E20", Offset = "0x1407E20", Length = "0x8")]
		[Token(Token = "0x60009A7")]
		public MulInt32() { }

		[Address(RVA = "0x1407F80", Offset = "0x1407F80", Length = "0x114")]
		[Token(Token = "0x60009A6")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C4")]
	private sealed class MulInt64 : MulInstruction
	{

		[Address(RVA = "0x1407E28", Offset = "0x1407E28", Length = "0x8")]
		[Token(Token = "0x60009A9")]
		public MulInt64() { }

		[Address(RVA = "0x1408094", Offset = "0x1408094", Length = "0x128")]
		[Token(Token = "0x60009A8")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C8")]
	private sealed class MulSingle : MulInstruction
	{

		[Address(RVA = "0x1407E48", Offset = "0x1407E48", Length = "0x8")]
		[Token(Token = "0x60009B1")]
		public MulSingle() { }

		[Address(RVA = "0x1408534", Offset = "0x1408534", Length = "0x128")]
		[Token(Token = "0x60009B0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C5")]
	private sealed class MulUInt16 : MulInstruction
	{

		[Address(RVA = "0x1407E30", Offset = "0x1407E30", Length = "0x8")]
		[Token(Token = "0x60009AB")]
		public MulUInt16() { }

		[Address(RVA = "0x14081BC", Offset = "0x14081BC", Length = "0x128")]
		[Token(Token = "0x60009AA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C6")]
	private sealed class MulUInt32 : MulInstruction
	{

		[Address(RVA = "0x1407E38", Offset = "0x1407E38", Length = "0x8")]
		[Token(Token = "0x60009AD")]
		public MulUInt32() { }

		[Address(RVA = "0x14082E4", Offset = "0x14082E4", Length = "0x128")]
		[Token(Token = "0x60009AC")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001C7")]
	private sealed class MulUInt64 : MulInstruction
	{

		[Address(RVA = "0x1407E40", Offset = "0x1407E40", Length = "0x8")]
		[Token(Token = "0x60009AF")]
		public MulUInt64() { }

		[Address(RVA = "0x140840C", Offset = "0x140840C", Length = "0x128")]
		[Token(Token = "0x60009AE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x400038E")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x400038F")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x4000390")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x4000391")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x4000392")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x4000393")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x4000394")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x4000395")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x170001FB")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1407A24", Offset = "0x1407A24", Length = "0x8")]
		[Token(Token = "0x600099F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FD")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1407A34", Offset = "0x1407A34", Length = "0x40")]
		[Token(Token = "0x60009A1")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001FC")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1407A2C", Offset = "0x1407A2C", Length = "0x8")]
		[Token(Token = "0x60009A0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1407A74", Offset = "0x1407A74", Length = "0x8")]
	[Token(Token = "0x60009A2")]
	private MulInstruction() { }

	[Address(RVA = "0x1407A7C", Offset = "0x1407A7C", Length = "0x39C")]
	[Token(Token = "0x60009A3")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1407A24", Offset = "0x1407A24", Length = "0x8")]
	[Token(Token = "0x600099F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1407A34", Offset = "0x1407A34", Length = "0x40")]
	[Token(Token = "0x60009A1")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1407A2C", Offset = "0x1407A2C", Length = "0x8")]
	[Token(Token = "0x60009A0")]
	public virtual int get_ProducedStack() { }

}

