namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200017D")]
internal abstract class LessThanOrEqualInstruction : Instruction
{
	[Token(Token = "0x2000183")]
	private sealed class LessThanOrEqualByte : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2658", Offset = "0x13F2658", Length = "0x28")]
		[Token(Token = "0x600082E")]
		public LessThanOrEqualByte(object nullValue) { }

		[Address(RVA = "0x13F2AF4", Offset = "0x13F2AF4", Length = "0xBC")]
		[Token(Token = "0x600082F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000180")]
	private sealed class LessThanOrEqualChar : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F25E0", Offset = "0x13F25E0", Length = "0x28")]
		[Token(Token = "0x6000828")]
		public LessThanOrEqualChar(object nullValue) { }

		[Address(RVA = "0x13F28C0", Offset = "0x13F28C0", Length = "0xBC")]
		[Token(Token = "0x6000829")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000188")]
	private sealed class LessThanOrEqualDouble : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2720", Offset = "0x13F2720", Length = "0x28")]
		[Token(Token = "0x6000838")]
		public LessThanOrEqualDouble(object nullValue) { }

		[Address(RVA = "0x13F2EA8", Offset = "0x13F2EA8", Length = "0xC4")]
		[Token(Token = "0x6000839")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200017F")]
	private sealed class LessThanOrEqualInt16 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F25B8", Offset = "0x13F25B8", Length = "0x28")]
		[Token(Token = "0x6000826")]
		public LessThanOrEqualInt16(object nullValue) { }

		[Address(RVA = "0x13F2804", Offset = "0x13F2804", Length = "0xBC")]
		[Token(Token = "0x6000827")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000181")]
	private sealed class LessThanOrEqualInt32 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2608", Offset = "0x13F2608", Length = "0x28")]
		[Token(Token = "0x600082A")]
		public LessThanOrEqualInt32(object nullValue) { }

		[Address(RVA = "0x13F297C", Offset = "0x13F297C", Length = "0xBC")]
		[Token(Token = "0x600082B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000182")]
	private sealed class LessThanOrEqualInt64 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2630", Offset = "0x13F2630", Length = "0x28")]
		[Token(Token = "0x600082C")]
		public LessThanOrEqualInt64(object nullValue) { }

		[Address(RVA = "0x13F2A38", Offset = "0x13F2A38", Length = "0xBC")]
		[Token(Token = "0x600082D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200017E")]
	private sealed class LessThanOrEqualSByte : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2590", Offset = "0x13F2590", Length = "0x28")]
		[Token(Token = "0x6000824")]
		public LessThanOrEqualSByte(object nullValue) { }

		[Address(RVA = "0x13F2748", Offset = "0x13F2748", Length = "0xBC")]
		[Token(Token = "0x6000825")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000187")]
	private sealed class LessThanOrEqualSingle : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F26F8", Offset = "0x13F26F8", Length = "0x28")]
		[Token(Token = "0x6000836")]
		public LessThanOrEqualSingle(object nullValue) { }

		[Address(RVA = "0x13F2DE4", Offset = "0x13F2DE4", Length = "0xC4")]
		[Token(Token = "0x6000837")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000184")]
	private sealed class LessThanOrEqualUInt16 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F2680", Offset = "0x13F2680", Length = "0x28")]
		[Token(Token = "0x6000830")]
		public LessThanOrEqualUInt16(object nullValue) { }

		[Address(RVA = "0x13F2BB0", Offset = "0x13F2BB0", Length = "0xBC")]
		[Token(Token = "0x6000831")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000185")]
	private sealed class LessThanOrEqualUInt32 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F26A8", Offset = "0x13F26A8", Length = "0x28")]
		[Token(Token = "0x6000832")]
		public LessThanOrEqualUInt32(object nullValue) { }

		[Address(RVA = "0x13F2C6C", Offset = "0x13F2C6C", Length = "0xBC")]
		[Token(Token = "0x6000833")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000186")]
	private sealed class LessThanOrEqualUInt64 : LessThanOrEqualInstruction
	{

		[Address(RVA = "0x13F26D0", Offset = "0x13F26D0", Length = "0x28")]
		[Token(Token = "0x6000834")]
		public LessThanOrEqualUInt64(object nullValue) { }

		[Address(RVA = "0x13F2D28", Offset = "0x13F2D28", Length = "0xBC")]
		[Token(Token = "0x6000835")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x400031B")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x400031C")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x400031D")]
	private static Instruction s_Char; //Field offset: 0x10
	[Token(Token = "0x400031E")]
	private static Instruction s_Int32; //Field offset: 0x18
	[Token(Token = "0x400031F")]
	private static Instruction s_Int64; //Field offset: 0x20
	[Token(Token = "0x4000320")]
	private static Instruction s_Byte; //Field offset: 0x28
	[Token(Token = "0x4000321")]
	private static Instruction s_UInt16; //Field offset: 0x30
	[Token(Token = "0x4000322")]
	private static Instruction s_UInt32; //Field offset: 0x38
	[Token(Token = "0x4000323")]
	private static Instruction s_UInt64; //Field offset: 0x40
	[Token(Token = "0x4000324")]
	private static Instruction s_Single; //Field offset: 0x48
	[Token(Token = "0x4000325")]
	private static Instruction s_Double; //Field offset: 0x50
	[Token(Token = "0x4000326")]
	private static Instruction s_liftedToNullSByte; //Field offset: 0x58
	[Token(Token = "0x4000327")]
	private static Instruction s_liftedToNullInt16; //Field offset: 0x60
	[Token(Token = "0x4000328")]
	private static Instruction s_liftedToNullChar; //Field offset: 0x68
	[Token(Token = "0x4000329")]
	private static Instruction s_liftedToNullInt32; //Field offset: 0x70
	[Token(Token = "0x400032A")]
	private static Instruction s_liftedToNullInt64; //Field offset: 0x78
	[Token(Token = "0x400032B")]
	private static Instruction s_liftedToNullByte; //Field offset: 0x80
	[Token(Token = "0x400032C")]
	private static Instruction s_liftedToNullUInt16; //Field offset: 0x88
	[Token(Token = "0x400032D")]
	private static Instruction s_liftedToNullUInt32; //Field offset: 0x90
	[Token(Token = "0x400032E")]
	private static Instruction s_liftedToNullUInt64; //Field offset: 0x98
	[Token(Token = "0x400032F")]
	private static Instruction s_liftedToNullSingle; //Field offset: 0xA0
	[Token(Token = "0x4000330")]
	private static Instruction s_liftedToNullDouble; //Field offset: 0xA8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400031A")]
	private readonly object _nullValue; //Field offset: 0x10

	[Token(Token = "0x170001C6")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13F2518", Offset = "0x13F2518", Length = "0x8")]
		[Token(Token = "0x600081F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C8")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13F2528", Offset = "0x13F2528", Length = "0x40")]
		[Token(Token = "0x6000821")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001C7")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13F2520", Offset = "0x13F2520", Length = "0x8")]
		[Token(Token = "0x6000820")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13F2568", Offset = "0x13F2568", Length = "0x28")]
	[Token(Token = "0x6000822")]
	private LessThanOrEqualInstruction(object nullValue) { }

	[Address(RVA = "0x13ED398", Offset = "0x13ED398", Length = "0xA38")]
	[Token(Token = "0x6000823")]
	public static Instruction Create(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13F2518", Offset = "0x13F2518", Length = "0x8")]
	[Token(Token = "0x600081F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13F2528", Offset = "0x13F2528", Length = "0x40")]
	[Token(Token = "0x6000821")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13F2520", Offset = "0x13F2520", Length = "0x8")]
	[Token(Token = "0x6000820")]
	public virtual int get_ProducedStack() { }

}

