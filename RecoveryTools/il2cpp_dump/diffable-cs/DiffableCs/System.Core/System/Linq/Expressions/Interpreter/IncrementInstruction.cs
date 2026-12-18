namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000152")]
internal abstract class IncrementInstruction : Instruction
{
	[Token(Token = "0x200015A")]
	private sealed class IncrementDouble : IncrementInstruction
	{

		[Address(RVA = "0x13E8F90", Offset = "0x13E8F90", Length = "0x8")]
		[Token(Token = "0x6000729")]
		public IncrementDouble() { }

		[Address(RVA = "0x13E9420", Offset = "0x13E9420", Length = "0x8C")]
		[Token(Token = "0x6000728")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000153")]
	private sealed class IncrementInt16 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F58", Offset = "0x13E8F58", Length = "0x8")]
		[Token(Token = "0x600071B")]
		public IncrementInt16() { }

		[Address(RVA = "0x13E8F98", Offset = "0x13E8F98", Length = "0x70")]
		[Token(Token = "0x600071A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000154")]
	private sealed class IncrementInt32 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F60", Offset = "0x13E8F60", Length = "0x8")]
		[Token(Token = "0x600071D")]
		public IncrementInt32() { }

		[Address(RVA = "0x13E9098", Offset = "0x13E9098", Length = "0x70")]
		[Token(Token = "0x600071C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000155")]
	private sealed class IncrementInt64 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F68", Offset = "0x13E8F68", Length = "0x8")]
		[Token(Token = "0x600071F")]
		public IncrementInt64() { }

		[Address(RVA = "0x13E9180", Offset = "0x13E9180", Length = "0x8C")]
		[Token(Token = "0x600071E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000159")]
	private sealed class IncrementSingle : IncrementInstruction
	{

		[Address(RVA = "0x13E8F88", Offset = "0x13E8F88", Length = "0x8")]
		[Token(Token = "0x6000727")]
		public IncrementSingle() { }

		[Address(RVA = "0x13E9394", Offset = "0x13E9394", Length = "0x8C")]
		[Token(Token = "0x6000726")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000156")]
	private sealed class IncrementUInt16 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F70", Offset = "0x13E8F70", Length = "0x8")]
		[Token(Token = "0x6000721")]
		public IncrementUInt16() { }

		[Address(RVA = "0x13E920C", Offset = "0x13E920C", Length = "0x70")]
		[Token(Token = "0x6000720")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000157")]
	private sealed class IncrementUInt32 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F78", Offset = "0x13E8F78", Length = "0x8")]
		[Token(Token = "0x6000723")]
		public IncrementUInt32() { }

		[Address(RVA = "0x13E927C", Offset = "0x13E927C", Length = "0x8C")]
		[Token(Token = "0x6000722")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000158")]
	private sealed class IncrementUInt64 : IncrementInstruction
	{

		[Address(RVA = "0x13E8F80", Offset = "0x13E8F80", Length = "0x8")]
		[Token(Token = "0x6000725")]
		public IncrementUInt64() { }

		[Address(RVA = "0x13E9308", Offset = "0x13E9308", Length = "0x8C")]
		[Token(Token = "0x6000724")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40002A2")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40002A3")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40002A4")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x40002A5")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x40002A6")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x40002A7")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x40002A8")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x40002A9")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x170001A7")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E8B64", Offset = "0x13E8B64", Length = "0x8")]
		[Token(Token = "0x6000715")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A9")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E8B74", Offset = "0x13E8B74", Length = "0x40")]
		[Token(Token = "0x6000717")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001A8")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E8B6C", Offset = "0x13E8B6C", Length = "0x8")]
		[Token(Token = "0x6000716")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E8BB4", Offset = "0x13E8BB4", Length = "0x8")]
	[Token(Token = "0x6000718")]
	private IncrementInstruction() { }

	[Address(RVA = "0x13E8BBC", Offset = "0x13E8BBC", Length = "0x39C")]
	[Token(Token = "0x6000719")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13E8B64", Offset = "0x13E8B64", Length = "0x8")]
	[Token(Token = "0x6000715")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E8B74", Offset = "0x13E8B74", Length = "0x40")]
	[Token(Token = "0x6000717")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E8B6C", Offset = "0x13E8B6C", Length = "0x8")]
	[Token(Token = "0x6000716")]
	public virtual int get_ProducedStack() { }

}

