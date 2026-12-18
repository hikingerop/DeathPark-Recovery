namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000CD")]
internal abstract class AddOvfInstruction : Instruction
{
	[Token(Token = "0x20000CE")]
	private sealed class AddOvfInt16 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE00", Offset = "0x13DBE00", Length = "0x8")]
		[Token(Token = "0x6000578")]
		public AddOvfInt16() { }

		[Address(RVA = "0x13DBE30", Offset = "0x13DBE30", Length = "0x244")]
		[Token(Token = "0x6000577")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000CF")]
	private sealed class AddOvfInt32 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE08", Offset = "0x13DBE08", Length = "0x8")]
		[Token(Token = "0x600057A")]
		public AddOvfInt32() { }

		[Address(RVA = "0x13DC074", Offset = "0x13DC074", Length = "0x20C")]
		[Token(Token = "0x6000579")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D0")]
	private sealed class AddOvfInt64 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE10", Offset = "0x13DBE10", Length = "0x8")]
		[Token(Token = "0x600057C")]
		public AddOvfInt64() { }

		[Address(RVA = "0x13DC280", Offset = "0x13DC280", Length = "0x1DC")]
		[Token(Token = "0x600057B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D1")]
	private sealed class AddOvfUInt16 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE18", Offset = "0x13DBE18", Length = "0x8")]
		[Token(Token = "0x600057E")]
		public AddOvfUInt16() { }

		[Address(RVA = "0x13DC45C", Offset = "0x13DC45C", Length = "0x244")]
		[Token(Token = "0x600057D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D2")]
	private sealed class AddOvfUInt32 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE20", Offset = "0x13DBE20", Length = "0x8")]
		[Token(Token = "0x6000580")]
		public AddOvfUInt32() { }

		[Address(RVA = "0x13DC6A0", Offset = "0x13DC6A0", Length = "0x1C4")]
		[Token(Token = "0x600057F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20000D3")]
	private sealed class AddOvfUInt64 : AddOvfInstruction
	{

		[Address(RVA = "0x13DBE28", Offset = "0x13DBE28", Length = "0x8")]
		[Token(Token = "0x6000582")]
		public AddOvfUInt64() { }

		[Address(RVA = "0x13DC864", Offset = "0x13DC864", Length = "0x1C0")]
		[Token(Token = "0x6000581")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40001FB")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x40001FC")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x40001FD")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x40001FE")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x40001FF")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x4000200")]
	private static Instruction s_UInt64; //Field offset: 0x28

	[Token(Token = "0x17000137")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13DBAE0", Offset = "0x13DBAE0", Length = "0x8")]
		[Token(Token = "0x6000572")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000139")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13DBAF0", Offset = "0x13DBAF0", Length = "0x40")]
		[Token(Token = "0x6000574")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000138")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13DBAE8", Offset = "0x13DBAE8", Length = "0x8")]
		[Token(Token = "0x6000573")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13DBB30", Offset = "0x13DBB30", Length = "0x8")]
	[Token(Token = "0x6000575")]
	private AddOvfInstruction() { }

	[Address(RVA = "0x13DBB38", Offset = "0x13DBB38", Length = "0x2C8")]
	[Token(Token = "0x6000576")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13DBAE0", Offset = "0x13DBAE0", Length = "0x8")]
	[Token(Token = "0x6000572")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13DBAF0", Offset = "0x13DBAF0", Length = "0x40")]
	[Token(Token = "0x6000574")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13DBAE8", Offset = "0x13DBAE8", Length = "0x8")]
	[Token(Token = "0x6000573")]
	public virtual int get_ProducedStack() { }

}

