namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000FE")]
internal abstract class DecrementInstruction : Instruction
{
	[Token(Token = "0x2000106")]
	private sealed class DecrementDouble : DecrementInstruction
	{

		[Address(RVA = "0x13E20E4", Offset = "0x13E20E4", Length = "0x8")]
		[Token(Token = "0x6000663")]
		public DecrementDouble() { }

		[Address(RVA = "0x13E24B0", Offset = "0x13E24B0", Length = "0x94")]
		[Token(Token = "0x6000662")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000FF")]
	private sealed class DecrementInt16 : DecrementInstruction
	{

		[Address(RVA = "0x13E20AC", Offset = "0x13E20AC", Length = "0x8")]
		[Token(Token = "0x6000655")]
		public DecrementInt16() { }

		[Address(RVA = "0x13E20EC", Offset = "0x13E20EC", Length = "0x7C")]
		[Token(Token = "0x6000654")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000100")]
	private sealed class DecrementInt32 : DecrementInstruction
	{

		[Address(RVA = "0x13E20B4", Offset = "0x13E20B4", Length = "0x8")]
		[Token(Token = "0x6000657")]
		public DecrementInt32() { }

		[Address(RVA = "0x13E2168", Offset = "0x13E2168", Length = "0x7C")]
		[Token(Token = "0x6000656")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000101")]
	private sealed class DecrementInt64 : DecrementInstruction
	{

		[Address(RVA = "0x13E20BC", Offset = "0x13E20BC", Length = "0x8")]
		[Token(Token = "0x6000659")]
		public DecrementInt64() { }

		[Address(RVA = "0x13E21E4", Offset = "0x13E21E4", Length = "0x94")]
		[Token(Token = "0x6000658")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000105")]
	private sealed class DecrementSingle : DecrementInstruction
	{

		[Address(RVA = "0x13E20DC", Offset = "0x13E20DC", Length = "0x8")]
		[Token(Token = "0x6000661")]
		public DecrementSingle() { }

		[Address(RVA = "0x13E241C", Offset = "0x13E241C", Length = "0x94")]
		[Token(Token = "0x6000660")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000102")]
	private sealed class DecrementUInt16 : DecrementInstruction
	{

		[Address(RVA = "0x13E20C4", Offset = "0x13E20C4", Length = "0x8")]
		[Token(Token = "0x600065B")]
		public DecrementUInt16() { }

		[Address(RVA = "0x13E2278", Offset = "0x13E2278", Length = "0x7C")]
		[Token(Token = "0x600065A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000103")]
	private sealed class DecrementUInt32 : DecrementInstruction
	{

		[Address(RVA = "0x13E20CC", Offset = "0x13E20CC", Length = "0x8")]
		[Token(Token = "0x600065D")]
		public DecrementUInt32() { }

		[Address(RVA = "0x13E22F4", Offset = "0x13E22F4", Length = "0x94")]
		[Token(Token = "0x600065C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000104")]
	private sealed class DecrementUInt64 : DecrementInstruction
	{

		[Address(RVA = "0x13E20D4", Offset = "0x13E20D4", Length = "0x8")]
		[Token(Token = "0x600065F")]
		public DecrementUInt64() { }

		[Address(RVA = "0x13E2388", Offset = "0x13E2388", Length = "0x94")]
		[Token(Token = "0x600065E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000240")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x4000241")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x4000242")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x4000243")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x4000244")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x4000245")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x4000246")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x4000247")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x1700018A")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E1CB8", Offset = "0x13E1CB8", Length = "0x8")]
		[Token(Token = "0x600064F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E1CC8", Offset = "0x13E1CC8", Length = "0x40")]
		[Token(Token = "0x6000651")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700018B")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E1CC0", Offset = "0x13E1CC0", Length = "0x8")]
		[Token(Token = "0x6000650")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E1D08", Offset = "0x13E1D08", Length = "0x8")]
	[Token(Token = "0x6000652")]
	private DecrementInstruction() { }

	[Address(RVA = "0x13E1D10", Offset = "0x13E1D10", Length = "0x39C")]
	[Token(Token = "0x6000653")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13E1CB8", Offset = "0x13E1CB8", Length = "0x8")]
	[Token(Token = "0x600064F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E1CC8", Offset = "0x13E1CC8", Length = "0x40")]
	[Token(Token = "0x6000651")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E1CC0", Offset = "0x13E1CC0", Length = "0x8")]
	[Token(Token = "0x6000650")]
	public virtual int get_ProducedStack() { }

}

