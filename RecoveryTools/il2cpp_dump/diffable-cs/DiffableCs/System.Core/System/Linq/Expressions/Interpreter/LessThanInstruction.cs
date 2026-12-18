namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000171")]
internal abstract class LessThanInstruction : Instruction
{
	[Token(Token = "0x2000177")]
	private sealed class LessThanByte : LessThanInstruction
	{

		[Address(RVA = "0x13F1C04", Offset = "0x13F1C04", Length = "0x28")]
		[Token(Token = "0x6000813")]
		public LessThanByte(object nullValue) { }

		[Address(RVA = "0x13F20A0", Offset = "0x13F20A0", Length = "0xBC")]
		[Token(Token = "0x6000814")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000174")]
	private sealed class LessThanChar : LessThanInstruction
	{

		[Address(RVA = "0x13F1B8C", Offset = "0x13F1B8C", Length = "0x28")]
		[Token(Token = "0x600080D")]
		public LessThanChar(object nullValue) { }

		[Address(RVA = "0x13F1E6C", Offset = "0x13F1E6C", Length = "0xBC")]
		[Token(Token = "0x600080E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200017C")]
	private sealed class LessThanDouble : LessThanInstruction
	{

		[Address(RVA = "0x13F1CCC", Offset = "0x13F1CCC", Length = "0x28")]
		[Token(Token = "0x600081D")]
		public LessThanDouble(object nullValue) { }

		[Address(RVA = "0x13F2454", Offset = "0x13F2454", Length = "0xC4")]
		[Token(Token = "0x600081E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000173")]
	private sealed class LessThanInt16 : LessThanInstruction
	{

		[Address(RVA = "0x13F1B64", Offset = "0x13F1B64", Length = "0x28")]
		[Token(Token = "0x600080B")]
		public LessThanInt16(object nullValue) { }

		[Address(RVA = "0x13F1DB0", Offset = "0x13F1DB0", Length = "0xBC")]
		[Token(Token = "0x600080C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000175")]
	private sealed class LessThanInt32 : LessThanInstruction
	{

		[Address(RVA = "0x13F1BB4", Offset = "0x13F1BB4", Length = "0x28")]
		[Token(Token = "0x600080F")]
		public LessThanInt32(object nullValue) { }

		[Address(RVA = "0x13F1F28", Offset = "0x13F1F28", Length = "0xBC")]
		[Token(Token = "0x6000810")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000176")]
	private sealed class LessThanInt64 : LessThanInstruction
	{

		[Address(RVA = "0x13F1BDC", Offset = "0x13F1BDC", Length = "0x28")]
		[Token(Token = "0x6000811")]
		public LessThanInt64(object nullValue) { }

		[Address(RVA = "0x13F1FE4", Offset = "0x13F1FE4", Length = "0xBC")]
		[Token(Token = "0x6000812")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000172")]
	private sealed class LessThanSByte : LessThanInstruction
	{

		[Address(RVA = "0x13F1B3C", Offset = "0x13F1B3C", Length = "0x28")]
		[Token(Token = "0x6000809")]
		public LessThanSByte(object nullValue) { }

		[Address(RVA = "0x13F1CF4", Offset = "0x13F1CF4", Length = "0xBC")]
		[Token(Token = "0x600080A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200017B")]
	private sealed class LessThanSingle : LessThanInstruction
	{

		[Address(RVA = "0x13F1CA4", Offset = "0x13F1CA4", Length = "0x28")]
		[Token(Token = "0x600081B")]
		public LessThanSingle(object nullValue) { }

		[Address(RVA = "0x13F2390", Offset = "0x13F2390", Length = "0xC4")]
		[Token(Token = "0x600081C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000178")]
	private sealed class LessThanUInt16 : LessThanInstruction
	{

		[Address(RVA = "0x13F1C2C", Offset = "0x13F1C2C", Length = "0x28")]
		[Token(Token = "0x6000815")]
		public LessThanUInt16(object nullValue) { }

		[Address(RVA = "0x13F215C", Offset = "0x13F215C", Length = "0xBC")]
		[Token(Token = "0x6000816")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000179")]
	private sealed class LessThanUInt32 : LessThanInstruction
	{

		[Address(RVA = "0x13F1C54", Offset = "0x13F1C54", Length = "0x28")]
		[Token(Token = "0x6000817")]
		public LessThanUInt32(object nullValue) { }

		[Address(RVA = "0x13F2218", Offset = "0x13F2218", Length = "0xBC")]
		[Token(Token = "0x6000818")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200017A")]
	private sealed class LessThanUInt64 : LessThanInstruction
	{

		[Address(RVA = "0x13F1C7C", Offset = "0x13F1C7C", Length = "0x28")]
		[Token(Token = "0x6000819")]
		public LessThanUInt64(object nullValue) { }

		[Address(RVA = "0x13F22D4", Offset = "0x13F22D4", Length = "0xBC")]
		[Token(Token = "0x600081A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000304")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x4000305")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x4000306")]
	private static Instruction s_Char; //Field offset: 0x10
	[Token(Token = "0x4000307")]
	private static Instruction s_Int32; //Field offset: 0x18
	[Token(Token = "0x4000308")]
	private static Instruction s_Int64; //Field offset: 0x20
	[Token(Token = "0x4000309")]
	private static Instruction s_Byte; //Field offset: 0x28
	[Token(Token = "0x400030A")]
	private static Instruction s_UInt16; //Field offset: 0x30
	[Token(Token = "0x400030B")]
	private static Instruction s_UInt32; //Field offset: 0x38
	[Token(Token = "0x400030C")]
	private static Instruction s_UInt64; //Field offset: 0x40
	[Token(Token = "0x400030D")]
	private static Instruction s_Single; //Field offset: 0x48
	[Token(Token = "0x400030E")]
	private static Instruction s_Double; //Field offset: 0x50
	[Token(Token = "0x400030F")]
	private static Instruction s_liftedToNullSByte; //Field offset: 0x58
	[Token(Token = "0x4000310")]
	private static Instruction s_liftedToNullInt16; //Field offset: 0x60
	[Token(Token = "0x4000311")]
	private static Instruction s_liftedToNullChar; //Field offset: 0x68
	[Token(Token = "0x4000312")]
	private static Instruction s_liftedToNullInt32; //Field offset: 0x70
	[Token(Token = "0x4000313")]
	private static Instruction s_liftedToNullInt64; //Field offset: 0x78
	[Token(Token = "0x4000314")]
	private static Instruction s_liftedToNullByte; //Field offset: 0x80
	[Token(Token = "0x4000315")]
	private static Instruction s_liftedToNullUInt16; //Field offset: 0x88
	[Token(Token = "0x4000316")]
	private static Instruction s_liftedToNullUInt32; //Field offset: 0x90
	[Token(Token = "0x4000317")]
	private static Instruction s_liftedToNullUInt64; //Field offset: 0x98
	[Token(Token = "0x4000318")]
	private static Instruction s_liftedToNullSingle; //Field offset: 0xA0
	[Token(Token = "0x4000319")]
	private static Instruction s_liftedToNullDouble; //Field offset: 0xA8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000303")]
	private readonly object _nullValue; //Field offset: 0x10

	[Token(Token = "0x170001C3")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13F1AC4", Offset = "0x13F1AC4", Length = "0x8")]
		[Token(Token = "0x6000804")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C5")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13F1AD4", Offset = "0x13F1AD4", Length = "0x40")]
		[Token(Token = "0x6000806")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001C4")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13F1ACC", Offset = "0x13F1ACC", Length = "0x8")]
		[Token(Token = "0x6000805")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13F1B14", Offset = "0x13F1B14", Length = "0x28")]
	[Token(Token = "0x6000807")]
	private LessThanInstruction(object nullValue) { }

	[Address(RVA = "0x13EC93C", Offset = "0x13EC93C", Length = "0xA38")]
	[Token(Token = "0x6000808")]
	public static Instruction Create(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13F1AC4", Offset = "0x13F1AC4", Length = "0x8")]
	[Token(Token = "0x6000804")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13F1AD4", Offset = "0x13F1AD4", Length = "0x40")]
	[Token(Token = "0x6000806")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13F1ACC", Offset = "0x13F1ACC", Length = "0x8")]
	[Token(Token = "0x6000805")]
	public virtual int get_ProducedStack() { }

}

