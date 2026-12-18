namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200021D")]
internal abstract class SubInstruction : Instruction
{
	[Token(Token = "0x2000225")]
	private sealed class SubDouble : SubInstruction
	{

		[Address(RVA = "0x14112A0", Offset = "0x14112A0", Length = "0x8")]
		[Token(Token = "0x6000AAA")]
		public SubDouble() { }

		[Address(RVA = "0x1411AC0", Offset = "0x1411AC0", Length = "0x128")]
		[Token(Token = "0x6000AA9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200021E")]
	private sealed class SubInt16 : SubInstruction
	{

		[Address(RVA = "0x1411268", Offset = "0x1411268", Length = "0x8")]
		[Token(Token = "0x6000A9C")]
		public SubInt16() { }

		[Address(RVA = "0x14112A8", Offset = "0x14112A8", Length = "0x12C")]
		[Token(Token = "0x6000A9B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200021F")]
	private sealed class SubInt32 : SubInstruction
	{

		[Address(RVA = "0x1411270", Offset = "0x1411270", Length = "0x8")]
		[Token(Token = "0x6000A9E")]
		public SubInt32() { }

		[Address(RVA = "0x14113D4", Offset = "0x14113D4", Length = "0x114")]
		[Token(Token = "0x6000A9D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000220")]
	private sealed class SubInt64 : SubInstruction
	{

		[Address(RVA = "0x1411278", Offset = "0x1411278", Length = "0x8")]
		[Token(Token = "0x6000AA0")]
		public SubInt64() { }

		[Address(RVA = "0x14114E8", Offset = "0x14114E8", Length = "0x12C")]
		[Token(Token = "0x6000A9F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000224")]
	private sealed class SubSingle : SubInstruction
	{

		[Address(RVA = "0x1411298", Offset = "0x1411298", Length = "0x8")]
		[Token(Token = "0x6000AA8")]
		public SubSingle() { }

		[Address(RVA = "0x1411998", Offset = "0x1411998", Length = "0x128")]
		[Token(Token = "0x6000AA7")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000221")]
	private sealed class SubUInt16 : SubInstruction
	{

		[Address(RVA = "0x1411280", Offset = "0x1411280", Length = "0x8")]
		[Token(Token = "0x6000AA2")]
		public SubUInt16() { }

		[Address(RVA = "0x1411614", Offset = "0x1411614", Length = "0x12C")]
		[Token(Token = "0x6000AA1")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000222")]
	private sealed class SubUInt32 : SubInstruction
	{

		[Address(RVA = "0x1411288", Offset = "0x1411288", Length = "0x8")]
		[Token(Token = "0x6000AA4")]
		public SubUInt32() { }

		[Address(RVA = "0x1411740", Offset = "0x1411740", Length = "0x12C")]
		[Token(Token = "0x6000AA3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000223")]
	private sealed class SubUInt64 : SubInstruction
	{

		[Address(RVA = "0x1411290", Offset = "0x1411290", Length = "0x8")]
		[Token(Token = "0x6000AA6")]
		public SubUInt64() { }

		[Address(RVA = "0x141186C", Offset = "0x141186C", Length = "0x12C")]
		[Token(Token = "0x6000AA5")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003E2")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40003E3")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40003E4")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x40003E5")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x40003E6")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x40003E7")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x40003E8")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x40003E9")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x17000228")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1410E74", Offset = "0x1410E74", Length = "0x8")]
		[Token(Token = "0x6000A96")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022A")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1410E84", Offset = "0x1410E84", Length = "0x40")]
		[Token(Token = "0x6000A98")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000229")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1410E7C", Offset = "0x1410E7C", Length = "0x8")]
		[Token(Token = "0x6000A97")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1410EC4", Offset = "0x1410EC4", Length = "0x8")]
	[Token(Token = "0x6000A99")]
	private SubInstruction() { }

	[Address(RVA = "0x1410ECC", Offset = "0x1410ECC", Length = "0x39C")]
	[Token(Token = "0x6000A9A")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1410E74", Offset = "0x1410E74", Length = "0x8")]
	[Token(Token = "0x6000A96")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1410E84", Offset = "0x1410E84", Length = "0x40")]
	[Token(Token = "0x6000A98")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1410E7C", Offset = "0x1410E7C", Length = "0x8")]
	[Token(Token = "0x6000A97")]
	public virtual int get_ProducedStack() { }

}

