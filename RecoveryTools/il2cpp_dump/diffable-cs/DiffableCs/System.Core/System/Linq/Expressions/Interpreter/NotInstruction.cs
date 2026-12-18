namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001F6")]
internal abstract class NotInstruction : Instruction
{
	[Token(Token = "0x20001F7")]
	private sealed class NotBoolean : NotInstruction
	{

		[Address(RVA = "0x140C90C", Offset = "0x140C90C", Length = "0x8")]
		[Token(Token = "0x6000A24")]
		public NotBoolean() { }

		[Address(RVA = "0x140C954", Offset = "0x140C954", Length = "0x80")]
		[Token(Token = "0x6000A23")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FE")]
	private sealed class NotByte : NotInstruction
	{

		[Address(RVA = "0x140C944", Offset = "0x140C944", Length = "0x8")]
		[Token(Token = "0x6000A32")]
		public NotByte() { }

		[Address(RVA = "0x140CD04", Offset = "0x140CD04", Length = "0x7C")]
		[Token(Token = "0x6000A31")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FA")]
	private sealed class NotInt16 : NotInstruction
	{

		[Address(RVA = "0x140C924", Offset = "0x140C924", Length = "0x8")]
		[Token(Token = "0x6000A2A")]
		public NotInt16() { }

		[Address(RVA = "0x140CAE4", Offset = "0x140CAE4", Length = "0x7C")]
		[Token(Token = "0x6000A29")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F9")]
	private sealed class NotInt32 : NotInstruction
	{

		[Address(RVA = "0x140C91C", Offset = "0x140C91C", Length = "0x8")]
		[Token(Token = "0x6000A28")]
		public NotInt32() { }

		[Address(RVA = "0x140CA68", Offset = "0x140CA68", Length = "0x7C")]
		[Token(Token = "0x6000A27")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F8")]
	private sealed class NotInt64 : NotInstruction
	{

		[Address(RVA = "0x140C914", Offset = "0x140C914", Length = "0x8")]
		[Token(Token = "0x6000A26")]
		public NotInt64() { }

		[Address(RVA = "0x140C9D4", Offset = "0x140C9D4", Length = "0x94")]
		[Token(Token = "0x6000A25")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FF")]
	private sealed class NotSByte : NotInstruction
	{

		[Address(RVA = "0x140C94C", Offset = "0x140C94C", Length = "0x8")]
		[Token(Token = "0x6000A34")]
		public NotSByte() { }

		[Address(RVA = "0x140CD80", Offset = "0x140CD80", Length = "0x7C")]
		[Token(Token = "0x6000A33")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FD")]
	private sealed class NotUInt16 : NotInstruction
	{

		[Address(RVA = "0x140C93C", Offset = "0x140C93C", Length = "0x8")]
		[Token(Token = "0x6000A30")]
		public NotUInt16() { }

		[Address(RVA = "0x140CC88", Offset = "0x140CC88", Length = "0x7C")]
		[Token(Token = "0x6000A2F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FC")]
	private sealed class NotUInt32 : NotInstruction
	{

		[Address(RVA = "0x140C934", Offset = "0x140C934", Length = "0x8")]
		[Token(Token = "0x6000A2E")]
		public NotUInt32() { }

		[Address(RVA = "0x140CBF4", Offset = "0x140CBF4", Length = "0x94")]
		[Token(Token = "0x6000A2D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001FB")]
	private sealed class NotUInt64 : NotInstruction
	{

		[Address(RVA = "0x140C92C", Offset = "0x140C92C", Length = "0x8")]
		[Token(Token = "0x6000A2C")]
		public NotUInt64() { }

		[Address(RVA = "0x140CB60", Offset = "0x140CB60", Length = "0x94")]
		[Token(Token = "0x6000A2B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003BF")]
	public static Instruction s_Boolean; //Field offset: 0x0
	[Token(Token = "0x40003C0")]
	public static Instruction s_Int64; //Field offset: 0x8
	[Token(Token = "0x40003C1")]
	public static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x40003C2")]
	public static Instruction s_Int16; //Field offset: 0x18
	[Token(Token = "0x40003C3")]
	public static Instruction s_UInt64; //Field offset: 0x20
	[Token(Token = "0x40003C4")]
	public static Instruction s_UInt32; //Field offset: 0x28
	[Token(Token = "0x40003C5")]
	public static Instruction s_UInt16; //Field offset: 0x30
	[Token(Token = "0x40003C6")]
	public static Instruction s_Byte; //Field offset: 0x38
	[Token(Token = "0x40003C7")]
	public static Instruction s_SByte; //Field offset: 0x40

	[Token(Token = "0x1700020E")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140C4C8", Offset = "0x140C4C8", Length = "0x8")]
		[Token(Token = "0x6000A1F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000210")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140C4D8", Offset = "0x140C4D8", Length = "0x40")]
		[Token(Token = "0x6000A21")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700020F")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140C4D0", Offset = "0x140C4D0", Length = "0x8")]
		[Token(Token = "0x6000A20")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140C4C0", Offset = "0x140C4C0", Length = "0x8")]
	[Token(Token = "0x6000A1E")]
	private NotInstruction() { }

	[Address(RVA = "0x140C518", Offset = "0x140C518", Length = "0x3F4")]
	[Token(Token = "0x6000A22")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x140C4C8", Offset = "0x140C4C8", Length = "0x8")]
	[Token(Token = "0x6000A1F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140C4D8", Offset = "0x140C4D8", Length = "0x40")]
	[Token(Token = "0x6000A21")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140C4D0", Offset = "0x140C4D0", Length = "0x8")]
	[Token(Token = "0x6000A20")]
	public virtual int get_ProducedStack() { }

}

