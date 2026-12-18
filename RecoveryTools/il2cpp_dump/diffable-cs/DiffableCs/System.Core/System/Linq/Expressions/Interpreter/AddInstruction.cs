namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000C4")]
internal abstract class AddInstruction : Instruction
{
	[Token(Token = "0x20000CC")]
	private sealed class AddDouble : AddInstruction
	{

		[Address(RVA = "0x13DB194", Offset = "0x13DB194", Length = "0x8")]
		[Token(Token = "0x6000571")]
		public AddDouble() { }

		[Address(RVA = "0x13DB9B8", Offset = "0x13DB9B8", Length = "0x128")]
		[Token(Token = "0x6000570")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000C5")]
	private sealed class AddInt16 : AddInstruction
	{

		[Address(RVA = "0x13DB15C", Offset = "0x13DB15C", Length = "0x8")]
		[Token(Token = "0x6000563")]
		public AddInt16() { }

		[Address(RVA = "0x13DB19C", Offset = "0x13DB19C", Length = "0x12C")]
		[Token(Token = "0x6000562")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000C6")]
	private sealed class AddInt32 : AddInstruction
	{

		[Address(RVA = "0x13DB164", Offset = "0x13DB164", Length = "0x8")]
		[Token(Token = "0x6000565")]
		public AddInt32() { }

		[Address(RVA = "0x13DB2C8", Offset = "0x13DB2C8", Length = "0x118")]
		[Token(Token = "0x6000564")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000C7")]
	private sealed class AddInt64 : AddInstruction
	{

		[Address(RVA = "0x13DB16C", Offset = "0x13DB16C", Length = "0x8")]
		[Token(Token = "0x6000567")]
		public AddInt64() { }

		[Address(RVA = "0x13DB3E0", Offset = "0x13DB3E0", Length = "0x12C")]
		[Token(Token = "0x6000566")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000CB")]
	private sealed class AddSingle : AddInstruction
	{

		[Address(RVA = "0x13DB18C", Offset = "0x13DB18C", Length = "0x8")]
		[Token(Token = "0x600056F")]
		public AddSingle() { }

		[Address(RVA = "0x13DB890", Offset = "0x13DB890", Length = "0x128")]
		[Token(Token = "0x600056E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000C8")]
	private sealed class AddUInt16 : AddInstruction
	{

		[Address(RVA = "0x13DB174", Offset = "0x13DB174", Length = "0x8")]
		[Token(Token = "0x6000569")]
		public AddUInt16() { }

		[Address(RVA = "0x13DB50C", Offset = "0x13DB50C", Length = "0x12C")]
		[Token(Token = "0x6000568")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000C9")]
	private sealed class AddUInt32 : AddInstruction
	{

		[Address(RVA = "0x13DB17C", Offset = "0x13DB17C", Length = "0x8")]
		[Token(Token = "0x600056B")]
		public AddUInt32() { }

		[Address(RVA = "0x13DB638", Offset = "0x13DB638", Length = "0x12C")]
		[Token(Token = "0x600056A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000CA")]
	private sealed class AddUInt64 : AddInstruction
	{

		[Address(RVA = "0x13DB184", Offset = "0x13DB184", Length = "0x8")]
		[Token(Token = "0x600056D")]
		public AddUInt64() { }

		[Address(RVA = "0x13DB764", Offset = "0x13DB764", Length = "0x12C")]
		[Token(Token = "0x600056C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40001F3")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40001F4")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40001F5")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x40001F6")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x40001F7")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x40001F8")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x40001F9")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x40001FA")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x17000134")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DAD68", Offset = "0x13DAD68", Length = "0x8")]
		[Token(Token = "0x600055D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000136")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DAD78", Offset = "0x13DAD78", Length = "0x40")]
		[Token(Token = "0x600055F")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000135")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DAD70", Offset = "0x13DAD70", Length = "0x8")]
		[Token(Token = "0x600055E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DADB8", Offset = "0x13DADB8", Length = "0x8")]
	[Token(Token = "0x6000560")]
	private AddInstruction() { }

	[Address(RVA = "0x13DADC0", Offset = "0x13DADC0", Length = "0x39C")]
	[Token(Token = "0x6000561")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13DAD68", Offset = "0x13DAD68", Length = "0x8")]
	[Token(Token = "0x600055D")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DAD78", Offset = "0x13DAD78", Length = "0x40")]
	[Token(Token = "0x600055F")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DAD70", Offset = "0x13DAD70", Length = "0x8")]
	[Token(Token = "0x600055E")]
	public virtual int get_ProducedStack() { }

}

