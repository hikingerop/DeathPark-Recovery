namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000D4")]
internal abstract class AndInstruction : Instruction
{
	[Token(Token = "0x20000DD")]
	private sealed class AndBoolean : AndInstruction
	{

		[Address(RVA = "0x13DCEB0", Offset = "0x13DCEB0", Length = "0x8")]
		[Token(Token = "0x6000599")]
		public AndBoolean() { }

		[Address(RVA = "0x13DD588", Offset = "0x13DD588", Length = "0x150")]
		[Token(Token = "0x6000598")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D9")]
	private sealed class AndByte : AndInstruction
	{

		[Address(RVA = "0x13DCE90", Offset = "0x13DCE90", Length = "0x8")]
		[Token(Token = "0x6000591")]
		public AndByte() { }

		[Address(RVA = "0x13DD218", Offset = "0x13DD218", Length = "0xD4")]
		[Token(Token = "0x6000590")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D6")]
	private sealed class AndInt16 : AndInstruction
	{

		[Address(RVA = "0x13DCE78", Offset = "0x13DCE78", Length = "0x8")]
		[Token(Token = "0x600058B")]
		public AndInt16() { }

		[Address(RVA = "0x13DCF8C", Offset = "0x13DCF8C", Length = "0xD4")]
		[Token(Token = "0x600058A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D7")]
	private sealed class AndInt32 : AndInstruction
	{

		[Address(RVA = "0x13DCE80", Offset = "0x13DCE80", Length = "0x8")]
		[Token(Token = "0x600058D")]
		public AndInt32() { }

		[Address(RVA = "0x13DD060", Offset = "0x13DD060", Length = "0xD4")]
		[Token(Token = "0x600058C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D8")]
	private sealed class AndInt64 : AndInstruction
	{

		[Address(RVA = "0x13DCE88", Offset = "0x13DCE88", Length = "0x8")]
		[Token(Token = "0x600058F")]
		public AndInt64() { }

		[Address(RVA = "0x13DD134", Offset = "0x13DD134", Length = "0xE4")]
		[Token(Token = "0x600058E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D5")]
	private sealed class AndSByte : AndInstruction
	{

		[Address(RVA = "0x13DCE70", Offset = "0x13DCE70", Length = "0x8")]
		[Token(Token = "0x6000589")]
		public AndSByte() { }

		[Address(RVA = "0x13DCEB8", Offset = "0x13DCEB8", Length = "0xD4")]
		[Token(Token = "0x6000588")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000DA")]
	private sealed class AndUInt16 : AndInstruction
	{

		[Address(RVA = "0x13DCE98", Offset = "0x13DCE98", Length = "0x8")]
		[Token(Token = "0x6000593")]
		public AndUInt16() { }

		[Address(RVA = "0x13DD2EC", Offset = "0x13DD2EC", Length = "0xD4")]
		[Token(Token = "0x6000592")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000DB")]
	private sealed class AndUInt32 : AndInstruction
	{

		[Address(RVA = "0x13DCEA0", Offset = "0x13DCEA0", Length = "0x8")]
		[Token(Token = "0x6000595")]
		public AndUInt32() { }

		[Address(RVA = "0x13DD3C0", Offset = "0x13DD3C0", Length = "0xE4")]
		[Token(Token = "0x6000594")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000DC")]
	private sealed class AndUInt64 : AndInstruction
	{

		[Address(RVA = "0x13DCEA8", Offset = "0x13DCEA8", Length = "0x8")]
		[Token(Token = "0x6000597")]
		public AndUInt64() { }

		[Address(RVA = "0x13DD4A4", Offset = "0x13DD4A4", Length = "0xE4")]
		[Token(Token = "0x6000596")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000201")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x4000202")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x4000203")]
	private static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x4000204")]
	private static Instruction s_Int64; //Field offset: 0x18
	[Token(Token = "0x4000205")]
	private static Instruction s_Byte; //Field offset: 0x20
	[Token(Token = "0x4000206")]
	private static Instruction s_UInt16; //Field offset: 0x28
	[Token(Token = "0x4000207")]
	private static Instruction s_UInt32; //Field offset: 0x30
	[Token(Token = "0x4000208")]
	private static Instruction s_UInt64; //Field offset: 0x38
	[Token(Token = "0x4000209")]
	private static Instruction s_Boolean; //Field offset: 0x40

	[Token(Token = "0x1700013A")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DCA24", Offset = "0x13DCA24", Length = "0x8")]
		[Token(Token = "0x6000583")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700013C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DCA34", Offset = "0x13DCA34", Length = "0x40")]
		[Token(Token = "0x6000585")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700013B")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DCA2C", Offset = "0x13DCA2C", Length = "0x8")]
		[Token(Token = "0x6000584")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DCA74", Offset = "0x13DCA74", Length = "0x8")]
	[Token(Token = "0x6000586")]
	private AndInstruction() { }

	[Address(RVA = "0x13DCA7C", Offset = "0x13DCA7C", Length = "0x3F4")]
	[Token(Token = "0x6000587")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13DCA24", Offset = "0x13DCA24", Length = "0x8")]
	[Token(Token = "0x6000583")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DCA34", Offset = "0x13DCA34", Length = "0x40")]
	[Token(Token = "0x6000585")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DCA2C", Offset = "0x13DCA2C", Length = "0x8")]
	[Token(Token = "0x6000584")]
	public virtual int get_ProducedStack() { }

}

