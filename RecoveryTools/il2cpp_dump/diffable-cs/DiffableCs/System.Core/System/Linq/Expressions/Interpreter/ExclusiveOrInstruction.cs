namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200012B")]
internal abstract class ExclusiveOrInstruction : Instruction
{
	[Token(Token = "0x2000134")]
	private sealed class ExclusiveOrBoolean : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5E64", Offset = "0x13E5E64", Length = "0x8")]
		[Token(Token = "0x60006CB")]
		public ExclusiveOrBoolean() { }

		[Address(RVA = "0x13E5CC4", Offset = "0x13E5CC4", Length = "0xC8")]
		[Token(Token = "0x60006CA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000130")]
	private sealed class ExclusiveOrByte : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E59A0", Offset = "0x13E59A0", Length = "0x8")]
		[Token(Token = "0x60006C3")]
		public ExclusiveOrByte() { }

		[Address(RVA = "0x13E57A4", Offset = "0x13E57A4", Length = "0xC4")]
		[Token(Token = "0x60006C2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200012D")]
	private sealed class ExclusiveOrInt16 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E542C", Offset = "0x13E542C", Length = "0x8")]
		[Token(Token = "0x60006BD")]
		public ExclusiveOrInt16() { }

		[Address(RVA = "0x13E5518", Offset = "0x13E5518", Length = "0xD4")]
		[Token(Token = "0x60006BC")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200012E")]
	private sealed class ExclusiveOrInt32 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5434", Offset = "0x13E5434", Length = "0x8")]
		[Token(Token = "0x60006BF")]
		public ExclusiveOrInt32() { }

		[Address(RVA = "0x13E55EC", Offset = "0x13E55EC", Length = "0xD4")]
		[Token(Token = "0x60006BE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200012F")]
	private sealed class ExclusiveOrInt64 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E543C", Offset = "0x13E543C", Length = "0x8")]
		[Token(Token = "0x60006C1")]
		public ExclusiveOrInt64() { }

		[Address(RVA = "0x13E56C0", Offset = "0x13E56C0", Length = "0xE4")]
		[Token(Token = "0x60006C0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200012C")]
	private sealed class ExclusiveOrSByte : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5424", Offset = "0x13E5424", Length = "0x8")]
		[Token(Token = "0x60006BB")]
		public ExclusiveOrSByte() { }

		[Address(RVA = "0x13E5444", Offset = "0x13E5444", Length = "0xD4")]
		[Token(Token = "0x60006BA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000131")]
	private sealed class ExclusiveOrUInt16 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5AFC", Offset = "0x13E5AFC", Length = "0x8")]
		[Token(Token = "0x60006C5")]
		public ExclusiveOrUInt16() { }

		[Address(RVA = "0x13E59A8", Offset = "0x13E59A8", Length = "0xC4")]
		[Token(Token = "0x60006C4")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000132")]
	private sealed class ExclusiveOrUInt32 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5BDC", Offset = "0x13E5BDC", Length = "0x8")]
		[Token(Token = "0x60006C7")]
		public ExclusiveOrUInt32() { }

		[Address(RVA = "0x13E5B04", Offset = "0x13E5B04", Length = "0xD8")]
		[Token(Token = "0x60006C6")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000133")]
	private sealed class ExclusiveOrUInt64 : ExclusiveOrInstruction
	{

		[Address(RVA = "0x13E5CBC", Offset = "0x13E5CBC", Length = "0x8")]
		[Token(Token = "0x60006C9")]
		public ExclusiveOrUInt64() { }

		[Address(RVA = "0x13E5BE4", Offset = "0x13E5BE4", Length = "0xD8")]
		[Token(Token = "0x60006C8")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x400026A")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x400026B")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x400026C")]
	private static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x400026D")]
	private static Instruction s_Int64; //Field offset: 0x18
	[Token(Token = "0x400026E")]
	private static Instruction s_Byte; //Field offset: 0x20
	[Token(Token = "0x400026F")]
	private static Instruction s_UInt16; //Field offset: 0x28
	[Token(Token = "0x4000270")]
	private static Instruction s_UInt32; //Field offset: 0x30
	[Token(Token = "0x4000271")]
	private static Instruction s_UInt64; //Field offset: 0x38
	[Token(Token = "0x4000272")]
	private static Instruction s_Boolean; //Field offset: 0x40

	[Token(Token = "0x17000195")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E4FD8", Offset = "0x13E4FD8", Length = "0x8")]
		[Token(Token = "0x60006B5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000197")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E4FE8", Offset = "0x13E4FE8", Length = "0x40")]
		[Token(Token = "0x60006B7")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000196")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E4FE0", Offset = "0x13E4FE0", Length = "0x8")]
		[Token(Token = "0x60006B6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E5028", Offset = "0x13E5028", Length = "0x8")]
	[Token(Token = "0x60006B8")]
	private ExclusiveOrInstruction() { }

	[Address(RVA = "0x13E5030", Offset = "0x13E5030", Length = "0x3F4")]
	[Token(Token = "0x60006B9")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13E4FD8", Offset = "0x13E4FD8", Length = "0x8")]
	[Token(Token = "0x60006B5")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E4FE8", Offset = "0x13E4FE8", Length = "0x40")]
	[Token(Token = "0x60006B7")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E4FE0", Offset = "0x13E4FE0", Length = "0x8")]
	[Token(Token = "0x60006B6")]
	public virtual int get_ProducedStack() { }

}

