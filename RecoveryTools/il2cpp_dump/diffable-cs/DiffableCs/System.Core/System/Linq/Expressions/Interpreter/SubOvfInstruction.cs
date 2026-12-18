namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000226")]
internal abstract class SubOvfInstruction : Instruction
{
	[Token(Token = "0x2000227")]
	private sealed class SubOvfInt16 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F08", Offset = "0x1411F08", Length = "0x8")]
		[Token(Token = "0x6000AB1")]
		public SubOvfInt16() { }

		[Address(RVA = "0x1411F38", Offset = "0x1411F38", Length = "0x244")]
		[Token(Token = "0x6000AB0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000228")]
	private sealed class SubOvfInt32 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F10", Offset = "0x1411F10", Length = "0x8")]
		[Token(Token = "0x6000AB3")]
		public SubOvfInt32() { }

		[Address(RVA = "0x141217C", Offset = "0x141217C", Length = "0x208")]
		[Token(Token = "0x6000AB2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000229")]
	private sealed class SubOvfInt64 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F18", Offset = "0x1411F18", Length = "0x8")]
		[Token(Token = "0x6000AB5")]
		public SubOvfInt64() { }

		[Address(RVA = "0x1412384", Offset = "0x1412384", Length = "0x1DC")]
		[Token(Token = "0x6000AB4")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200022A")]
	private sealed class SubOvfUInt16 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F20", Offset = "0x1411F20", Length = "0x8")]
		[Token(Token = "0x6000AB7")]
		public SubOvfUInt16() { }

		[Address(RVA = "0x1412560", Offset = "0x1412560", Length = "0x214")]
		[Token(Token = "0x6000AB6")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200022B")]
	private sealed class SubOvfUInt32 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F28", Offset = "0x1411F28", Length = "0x8")]
		[Token(Token = "0x6000AB9")]
		public SubOvfUInt32() { }

		[Address(RVA = "0x1412774", Offset = "0x1412774", Length = "0x1C4")]
		[Token(Token = "0x6000AB8")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200022C")]
	private sealed class SubOvfUInt64 : SubOvfInstruction
	{

		[Address(RVA = "0x1411F30", Offset = "0x1411F30", Length = "0x8")]
		[Token(Token = "0x6000ABB")]
		public SubOvfUInt64() { }

		[Address(RVA = "0x1412938", Offset = "0x1412938", Length = "0x1C0")]
		[Token(Token = "0x6000ABA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003EA")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40003EB")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40003EC")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x40003ED")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x40003EE")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x40003EF")]
	private static Instruction s_UInt64; //Field offset: 0x28

	[Token(Token = "0x1700022B")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1411BE8", Offset = "0x1411BE8", Length = "0x8")]
		[Token(Token = "0x6000AAB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022D")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1411BF8", Offset = "0x1411BF8", Length = "0x40")]
		[Token(Token = "0x6000AAD")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700022C")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1411BF0", Offset = "0x1411BF0", Length = "0x8")]
		[Token(Token = "0x6000AAC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1411C38", Offset = "0x1411C38", Length = "0x8")]
	[Token(Token = "0x6000AAE")]
	private SubOvfInstruction() { }

	[Address(RVA = "0x1411C40", Offset = "0x1411C40", Length = "0x2C8")]
	[Token(Token = "0x6000AAF")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1411BE8", Offset = "0x1411BE8", Length = "0x8")]
	[Token(Token = "0x6000AAB")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1411BF8", Offset = "0x1411BF8", Length = "0x40")]
	[Token(Token = "0x6000AAD")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1411BF0", Offset = "0x1411BF0", Length = "0x8")]
	[Token(Token = "0x6000AAC")]
	public virtual int get_ProducedStack() { }

}

