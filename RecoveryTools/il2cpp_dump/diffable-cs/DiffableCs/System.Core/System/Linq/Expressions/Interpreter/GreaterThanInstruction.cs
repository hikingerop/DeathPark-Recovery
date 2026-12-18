namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200013A")]
internal abstract class GreaterThanInstruction : Instruction
{
	[Token(Token = "0x2000140")]
	private sealed class GreaterThanByte : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6DC4", Offset = "0x13E6DC4", Length = "0x28")]
		[Token(Token = "0x60006EE")]
		public GreaterThanByte(object nullValue) { }

		[Address(RVA = "0x13E7260", Offset = "0x13E7260", Length = "0xBC")]
		[Token(Token = "0x60006EF")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200013D")]
	private sealed class GreaterThanChar : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6D4C", Offset = "0x13E6D4C", Length = "0x28")]
		[Token(Token = "0x60006E8")]
		public GreaterThanChar(object nullValue) { }

		[Address(RVA = "0x13E702C", Offset = "0x13E702C", Length = "0xBC")]
		[Token(Token = "0x60006E9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000145")]
	private sealed class GreaterThanDouble : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6E8C", Offset = "0x13E6E8C", Length = "0x28")]
		[Token(Token = "0x60006F8")]
		public GreaterThanDouble(object nullValue) { }

		[Address(RVA = "0x13E7614", Offset = "0x13E7614", Length = "0xC4")]
		[Token(Token = "0x60006F9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200013C")]
	private sealed class GreaterThanInt16 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6D24", Offset = "0x13E6D24", Length = "0x28")]
		[Token(Token = "0x60006E6")]
		public GreaterThanInt16(object nullValue) { }

		[Address(RVA = "0x13E6F70", Offset = "0x13E6F70", Length = "0xBC")]
		[Token(Token = "0x60006E7")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200013E")]
	private sealed class GreaterThanInt32 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6D74", Offset = "0x13E6D74", Length = "0x28")]
		[Token(Token = "0x60006EA")]
		public GreaterThanInt32(object nullValue) { }

		[Address(RVA = "0x13E70E8", Offset = "0x13E70E8", Length = "0xBC")]
		[Token(Token = "0x60006EB")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200013F")]
	private sealed class GreaterThanInt64 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6D9C", Offset = "0x13E6D9C", Length = "0x28")]
		[Token(Token = "0x60006EC")]
		public GreaterThanInt64(object nullValue) { }

		[Address(RVA = "0x13E71A4", Offset = "0x13E71A4", Length = "0xBC")]
		[Token(Token = "0x60006ED")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200013B")]
	private sealed class GreaterThanSByte : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6CFC", Offset = "0x13E6CFC", Length = "0x28")]
		[Token(Token = "0x60006E4")]
		public GreaterThanSByte(object nullValue) { }

		[Address(RVA = "0x13E6EB4", Offset = "0x13E6EB4", Length = "0xBC")]
		[Token(Token = "0x60006E5")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000144")]
	private sealed class GreaterThanSingle : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6E64", Offset = "0x13E6E64", Length = "0x28")]
		[Token(Token = "0x60006F6")]
		public GreaterThanSingle(object nullValue) { }

		[Address(RVA = "0x13E7550", Offset = "0x13E7550", Length = "0xC4")]
		[Token(Token = "0x60006F7")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000141")]
	private sealed class GreaterThanUInt16 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6DEC", Offset = "0x13E6DEC", Length = "0x28")]
		[Token(Token = "0x60006F0")]
		public GreaterThanUInt16(object nullValue) { }

		[Address(RVA = "0x13E731C", Offset = "0x13E731C", Length = "0xBC")]
		[Token(Token = "0x60006F1")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000142")]
	private sealed class GreaterThanUInt32 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6E14", Offset = "0x13E6E14", Length = "0x28")]
		[Token(Token = "0x60006F2")]
		public GreaterThanUInt32(object nullValue) { }

		[Address(RVA = "0x13E73D8", Offset = "0x13E73D8", Length = "0xBC")]
		[Token(Token = "0x60006F3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000143")]
	private sealed class GreaterThanUInt64 : GreaterThanInstruction
	{

		[Address(RVA = "0x13E6E3C", Offset = "0x13E6E3C", Length = "0x28")]
		[Token(Token = "0x60006F4")]
		public GreaterThanUInt64(object nullValue) { }

		[Address(RVA = "0x13E7494", Offset = "0x13E7494", Length = "0xBC")]
		[Token(Token = "0x60006F5")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000275")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x4000276")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x4000277")]
	private static Instruction s_Char; //Field offset: 0x10
	[Token(Token = "0x4000278")]
	private static Instruction s_Int32; //Field offset: 0x18
	[Token(Token = "0x4000279")]
	private static Instruction s_Int64; //Field offset: 0x20
	[Token(Token = "0x400027A")]
	private static Instruction s_Byte; //Field offset: 0x28
	[Token(Token = "0x400027B")]
	private static Instruction s_UInt16; //Field offset: 0x30
	[Token(Token = "0x400027C")]
	private static Instruction s_UInt32; //Field offset: 0x38
	[Token(Token = "0x400027D")]
	private static Instruction s_UInt64; //Field offset: 0x40
	[Token(Token = "0x400027E")]
	private static Instruction s_Single; //Field offset: 0x48
	[Token(Token = "0x400027F")]
	private static Instruction s_Double; //Field offset: 0x50
	[Token(Token = "0x4000280")]
	private static Instruction s_liftedToNullSByte; //Field offset: 0x58
	[Token(Token = "0x4000281")]
	private static Instruction s_liftedToNullInt16; //Field offset: 0x60
	[Token(Token = "0x4000282")]
	private static Instruction s_liftedToNullChar; //Field offset: 0x68
	[Token(Token = "0x4000283")]
	private static Instruction s_liftedToNullInt32; //Field offset: 0x70
	[Token(Token = "0x4000284")]
	private static Instruction s_liftedToNullInt64; //Field offset: 0x78
	[Token(Token = "0x4000285")]
	private static Instruction s_liftedToNullByte; //Field offset: 0x80
	[Token(Token = "0x4000286")]
	private static Instruction s_liftedToNullUInt16; //Field offset: 0x88
	[Token(Token = "0x4000287")]
	private static Instruction s_liftedToNullUInt32; //Field offset: 0x90
	[Token(Token = "0x4000288")]
	private static Instruction s_liftedToNullUInt64; //Field offset: 0x98
	[Token(Token = "0x4000289")]
	private static Instruction s_liftedToNullSingle; //Field offset: 0xA0
	[Token(Token = "0x400028A")]
	private static Instruction s_liftedToNullDouble; //Field offset: 0xA8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000274")]
	private readonly object _nullValue; //Field offset: 0x10

	[Token(Token = "0x170001A1")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E624C", Offset = "0x13E624C", Length = "0x8")]
		[Token(Token = "0x60006DF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A3")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E625C", Offset = "0x13E625C", Length = "0x40")]
		[Token(Token = "0x60006E1")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001A2")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E6254", Offset = "0x13E6254", Length = "0x8")]
		[Token(Token = "0x60006E0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E629C", Offset = "0x13E629C", Length = "0x28")]
	[Token(Token = "0x60006E2")]
	private GreaterThanInstruction(object nullValue) { }

	[Address(RVA = "0x13E62C4", Offset = "0x13E62C4", Length = "0xA38")]
	[Token(Token = "0x60006E3")]
	public static Instruction Create(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13E624C", Offset = "0x13E624C", Length = "0x8")]
	[Token(Token = "0x60006DF")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E625C", Offset = "0x13E625C", Length = "0x40")]
	[Token(Token = "0x60006E1")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E6254", Offset = "0x13E6254", Length = "0x8")]
	[Token(Token = "0x60006E0")]
	public virtual int get_ProducedStack() { }

}

