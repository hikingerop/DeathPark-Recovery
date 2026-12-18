namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000146")]
internal abstract class GreaterThanOrEqualInstruction : Instruction
{
	[Token(Token = "0x200014C")]
	private sealed class GreaterThanOrEqualByte : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8250", Offset = "0x13E8250", Length = "0x28")]
		[Token(Token = "0x6000709")]
		public GreaterThanOrEqualByte(object nullValue) { }

		[Address(RVA = "0x13E86EC", Offset = "0x13E86EC", Length = "0xBC")]
		[Token(Token = "0x600070A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000149")]
	private sealed class GreaterThanOrEqualChar : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E81D8", Offset = "0x13E81D8", Length = "0x28")]
		[Token(Token = "0x6000703")]
		public GreaterThanOrEqualChar(object nullValue) { }

		[Address(RVA = "0x13E84B8", Offset = "0x13E84B8", Length = "0xBC")]
		[Token(Token = "0x6000704")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000151")]
	private sealed class GreaterThanOrEqualDouble : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8318", Offset = "0x13E8318", Length = "0x28")]
		[Token(Token = "0x6000713")]
		public GreaterThanOrEqualDouble(object nullValue) { }

		[Address(RVA = "0x13E8AA0", Offset = "0x13E8AA0", Length = "0xC4")]
		[Token(Token = "0x6000714")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000148")]
	private sealed class GreaterThanOrEqualInt16 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E81B0", Offset = "0x13E81B0", Length = "0x28")]
		[Token(Token = "0x6000701")]
		public GreaterThanOrEqualInt16(object nullValue) { }

		[Address(RVA = "0x13E83FC", Offset = "0x13E83FC", Length = "0xBC")]
		[Token(Token = "0x6000702")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200014A")]
	private sealed class GreaterThanOrEqualInt32 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8200", Offset = "0x13E8200", Length = "0x28")]
		[Token(Token = "0x6000705")]
		public GreaterThanOrEqualInt32(object nullValue) { }

		[Address(RVA = "0x13E8574", Offset = "0x13E8574", Length = "0xBC")]
		[Token(Token = "0x6000706")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200014B")]
	private sealed class GreaterThanOrEqualInt64 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8228", Offset = "0x13E8228", Length = "0x28")]
		[Token(Token = "0x6000707")]
		public GreaterThanOrEqualInt64(object nullValue) { }

		[Address(RVA = "0x13E8630", Offset = "0x13E8630", Length = "0xBC")]
		[Token(Token = "0x6000708")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000147")]
	private sealed class GreaterThanOrEqualSByte : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8188", Offset = "0x13E8188", Length = "0x28")]
		[Token(Token = "0x60006FF")]
		public GreaterThanOrEqualSByte(object nullValue) { }

		[Address(RVA = "0x13E8340", Offset = "0x13E8340", Length = "0xBC")]
		[Token(Token = "0x6000700")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000150")]
	private sealed class GreaterThanOrEqualSingle : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E82F0", Offset = "0x13E82F0", Length = "0x28")]
		[Token(Token = "0x6000711")]
		public GreaterThanOrEqualSingle(object nullValue) { }

		[Address(RVA = "0x13E89DC", Offset = "0x13E89DC", Length = "0xC4")]
		[Token(Token = "0x6000712")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200014D")]
	private sealed class GreaterThanOrEqualUInt16 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E8278", Offset = "0x13E8278", Length = "0x28")]
		[Token(Token = "0x600070B")]
		public GreaterThanOrEqualUInt16(object nullValue) { }

		[Address(RVA = "0x13E87A8", Offset = "0x13E87A8", Length = "0xBC")]
		[Token(Token = "0x600070C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200014E")]
	private sealed class GreaterThanOrEqualUInt32 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E82A0", Offset = "0x13E82A0", Length = "0x28")]
		[Token(Token = "0x600070D")]
		public GreaterThanOrEqualUInt32(object nullValue) { }

		[Address(RVA = "0x13E8864", Offset = "0x13E8864", Length = "0xBC")]
		[Token(Token = "0x600070E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200014F")]
	private sealed class GreaterThanOrEqualUInt64 : GreaterThanOrEqualInstruction
	{

		[Address(RVA = "0x13E82C8", Offset = "0x13E82C8", Length = "0x28")]
		[Token(Token = "0x600070F")]
		public GreaterThanOrEqualUInt64(object nullValue) { }

		[Address(RVA = "0x13E8920", Offset = "0x13E8920", Length = "0xBC")]
		[Token(Token = "0x6000710")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x400028C")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x400028D")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x400028E")]
	private static Instruction s_Char; //Field offset: 0x10
	[Token(Token = "0x400028F")]
	private static Instruction s_Int32; //Field offset: 0x18
	[Token(Token = "0x4000290")]
	private static Instruction s_Int64; //Field offset: 0x20
	[Token(Token = "0x4000291")]
	private static Instruction s_Byte; //Field offset: 0x28
	[Token(Token = "0x4000292")]
	private static Instruction s_UInt16; //Field offset: 0x30
	[Token(Token = "0x4000293")]
	private static Instruction s_UInt32; //Field offset: 0x38
	[Token(Token = "0x4000294")]
	private static Instruction s_UInt64; //Field offset: 0x40
	[Token(Token = "0x4000295")]
	private static Instruction s_Single; //Field offset: 0x48
	[Token(Token = "0x4000296")]
	private static Instruction s_Double; //Field offset: 0x50
	[Token(Token = "0x4000297")]
	private static Instruction s_liftedToNullSByte; //Field offset: 0x58
	[Token(Token = "0x4000298")]
	private static Instruction s_liftedToNullInt16; //Field offset: 0x60
	[Token(Token = "0x4000299")]
	private static Instruction s_liftedToNullChar; //Field offset: 0x68
	[Token(Token = "0x400029A")]
	private static Instruction s_liftedToNullInt32; //Field offset: 0x70
	[Token(Token = "0x400029B")]
	private static Instruction s_liftedToNullInt64; //Field offset: 0x78
	[Token(Token = "0x400029C")]
	private static Instruction s_liftedToNullByte; //Field offset: 0x80
	[Token(Token = "0x400029D")]
	private static Instruction s_liftedToNullUInt16; //Field offset: 0x88
	[Token(Token = "0x400029E")]
	private static Instruction s_liftedToNullUInt32; //Field offset: 0x90
	[Token(Token = "0x400029F")]
	private static Instruction s_liftedToNullUInt64; //Field offset: 0x98
	[Token(Token = "0x40002A0")]
	private static Instruction s_liftedToNullSingle; //Field offset: 0xA0
	[Token(Token = "0x40002A1")]
	private static Instruction s_liftedToNullDouble; //Field offset: 0xA8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028B")]
	private readonly object _nullValue; //Field offset: 0x10

	[Token(Token = "0x170001A4")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E76D8", Offset = "0x13E76D8", Length = "0x8")]
		[Token(Token = "0x60006FA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A6")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E76E8", Offset = "0x13E76E8", Length = "0x40")]
		[Token(Token = "0x60006FC")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001A5")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E76E0", Offset = "0x13E76E0", Length = "0x8")]
		[Token(Token = "0x60006FB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E7728", Offset = "0x13E7728", Length = "0x28")]
	[Token(Token = "0x60006FD")]
	private GreaterThanOrEqualInstruction(object nullValue) { }

	[Address(RVA = "0x13E7750", Offset = "0x13E7750", Length = "0xA38")]
	[Token(Token = "0x60006FE")]
	public static Instruction Create(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13E76D8", Offset = "0x13E76D8", Length = "0x8")]
	[Token(Token = "0x60006FA")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E76E8", Offset = "0x13E76E8", Length = "0x40")]
	[Token(Token = "0x60006FC")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E76E0", Offset = "0x13E76E0", Length = "0x8")]
	[Token(Token = "0x60006FB")]
	public virtual int get_ProducedStack() { }

}

