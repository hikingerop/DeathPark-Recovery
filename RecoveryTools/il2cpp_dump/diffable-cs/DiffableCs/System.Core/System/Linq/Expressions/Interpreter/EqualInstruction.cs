namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000111")]
internal abstract class EqualInstruction : Instruction
{
	[Token(Token = "0x2000112")]
	private sealed class EqualBoolean : EqualInstruction
	{

		[Address(RVA = "0x13E3C9C", Offset = "0x13E3C9C", Length = "0x8")]
		[Token(Token = "0x6000684")]
		public EqualBoolean() { }

		[Address(RVA = "0x13E3D04", Offset = "0x13E3D04", Length = "0xC0")]
		[Token(Token = "0x6000683")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011F")]
	private sealed class EqualBooleanLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C3C", Offset = "0x13E3C3C", Length = "0x8")]
		[Token(Token = "0x600069E")]
		public EqualBooleanLiftedToNull() { }

		[Address(RVA = "0x13E4668", Offset = "0x13E4668", Length = "0xC8")]
		[Token(Token = "0x600069D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000118")]
	private sealed class EqualByte : EqualInstruction
	{

		[Address(RVA = "0x13E3CCC", Offset = "0x13E3CCC", Length = "0x8")]
		[Token(Token = "0x6000690")]
		public EqualByte() { }

		[Address(RVA = "0x13E4184", Offset = "0x13E4184", Length = "0xC0")]
		[Token(Token = "0x600068F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000125")]
	private sealed class EqualByteLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C6C", Offset = "0x13E3C6C", Length = "0x8")]
		[Token(Token = "0x60006AA")]
		public EqualByteLiftedToNull() { }

		[Address(RVA = "0x13E4B18", Offset = "0x13E4B18", Length = "0xC8")]
		[Token(Token = "0x60006A9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000115")]
	private sealed class EqualChar : EqualInstruction
	{

		[Address(RVA = "0x13E3CB4", Offset = "0x13E3CB4", Length = "0x8")]
		[Token(Token = "0x600068A")]
		public EqualChar() { }

		[Address(RVA = "0x13E3F44", Offset = "0x13E3F44", Length = "0xC0")]
		[Token(Token = "0x6000689")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000122")]
	private sealed class EqualCharLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C54", Offset = "0x13E3C54", Length = "0x8")]
		[Token(Token = "0x60006A4")]
		public EqualCharLiftedToNull() { }

		[Address(RVA = "0x13E48C0", Offset = "0x13E48C0", Length = "0xC8")]
		[Token(Token = "0x60006A3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011D")]
	private sealed class EqualDouble : EqualInstruction
	{

		[Address(RVA = "0x13E3CF4", Offset = "0x13E3CF4", Length = "0x8")]
		[Token(Token = "0x600069A")]
		public EqualDouble() { }

		[Address(RVA = "0x13E454C", Offset = "0x13E454C", Length = "0xC8")]
		[Token(Token = "0x6000699")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200012A")]
	private sealed class EqualDoubleLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C94", Offset = "0x13E3C94", Length = "0x8")]
		[Token(Token = "0x60006B4")]
		public EqualDoubleLiftedToNull() { }

		[Address(RVA = "0x13E4F08", Offset = "0x13E4F08", Length = "0xD0")]
		[Token(Token = "0x60006B3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000114")]
	private sealed class EqualInt16 : EqualInstruction
	{

		[Address(RVA = "0x13E3CAC", Offset = "0x13E3CAC", Length = "0x8")]
		[Token(Token = "0x6000688")]
		public EqualInt16() { }

		[Address(RVA = "0x13E3E84", Offset = "0x13E3E84", Length = "0xC0")]
		[Token(Token = "0x6000687")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000121")]
	private sealed class EqualInt16LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C4C", Offset = "0x13E3C4C", Length = "0x8")]
		[Token(Token = "0x60006A2")]
		public EqualInt16LiftedToNull() { }

		[Address(RVA = "0x13E47F8", Offset = "0x13E47F8", Length = "0xC8")]
		[Token(Token = "0x60006A1")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000116")]
	private sealed class EqualInt32 : EqualInstruction
	{

		[Address(RVA = "0x13E3CBC", Offset = "0x13E3CBC", Length = "0x8")]
		[Token(Token = "0x600068C")]
		public EqualInt32() { }

		[Address(RVA = "0x13E4004", Offset = "0x13E4004", Length = "0xC0")]
		[Token(Token = "0x600068B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000123")]
	private sealed class EqualInt32LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C5C", Offset = "0x13E3C5C", Length = "0x8")]
		[Token(Token = "0x60006A6")]
		public EqualInt32LiftedToNull() { }

		[Address(RVA = "0x13E4988", Offset = "0x13E4988", Length = "0xC8")]
		[Token(Token = "0x60006A5")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000117")]
	private sealed class EqualInt64 : EqualInstruction
	{

		[Address(RVA = "0x13E3CC4", Offset = "0x13E3CC4", Length = "0x8")]
		[Token(Token = "0x600068E")]
		public EqualInt64() { }

		[Address(RVA = "0x13E40C4", Offset = "0x13E40C4", Length = "0xC0")]
		[Token(Token = "0x600068D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000124")]
	private sealed class EqualInt64LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C64", Offset = "0x13E3C64", Length = "0x8")]
		[Token(Token = "0x60006A8")]
		public EqualInt64LiftedToNull() { }

		[Address(RVA = "0x13E4A50", Offset = "0x13E4A50", Length = "0xC8")]
		[Token(Token = "0x60006A7")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011E")]
	private sealed class EqualReference : EqualInstruction
	{

		[Address(RVA = "0x13E3CFC", Offset = "0x13E3CFC", Length = "0x8")]
		[Token(Token = "0x600069C")]
		public EqualReference() { }

		[Address(RVA = "0x13E4614", Offset = "0x13E4614", Length = "0x54")]
		[Token(Token = "0x600069B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000113")]
	private sealed class EqualSByte : EqualInstruction
	{

		[Address(RVA = "0x13E3CA4", Offset = "0x13E3CA4", Length = "0x8")]
		[Token(Token = "0x6000686")]
		public EqualSByte() { }

		[Address(RVA = "0x13E3DC4", Offset = "0x13E3DC4", Length = "0xC0")]
		[Token(Token = "0x6000685")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000120")]
	private sealed class EqualSByteLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C44", Offset = "0x13E3C44", Length = "0x8")]
		[Token(Token = "0x60006A0")]
		public EqualSByteLiftedToNull() { }

		[Address(RVA = "0x13E4730", Offset = "0x13E4730", Length = "0xC8")]
		[Token(Token = "0x600069F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011C")]
	private sealed class EqualSingle : EqualInstruction
	{

		[Address(RVA = "0x13E3CEC", Offset = "0x13E3CEC", Length = "0x8")]
		[Token(Token = "0x6000698")]
		public EqualSingle() { }

		[Address(RVA = "0x13E4484", Offset = "0x13E4484", Length = "0xC8")]
		[Token(Token = "0x6000697")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000129")]
	private sealed class EqualSingleLiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C8C", Offset = "0x13E3C8C", Length = "0x8")]
		[Token(Token = "0x60006B2")]
		public EqualSingleLiftedToNull() { }

		[Address(RVA = "0x13E4E38", Offset = "0x13E4E38", Length = "0xD0")]
		[Token(Token = "0x60006B1")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000119")]
	private sealed class EqualUInt16 : EqualInstruction
	{

		[Address(RVA = "0x13E3CD4", Offset = "0x13E3CD4", Length = "0x8")]
		[Token(Token = "0x6000692")]
		public EqualUInt16() { }

		[Address(RVA = "0x13E4244", Offset = "0x13E4244", Length = "0xC0")]
		[Token(Token = "0x6000691")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000126")]
	private sealed class EqualUInt16LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C74", Offset = "0x13E3C74", Length = "0x8")]
		[Token(Token = "0x60006AC")]
		public EqualUInt16LiftedToNull() { }

		[Address(RVA = "0x13E4BE0", Offset = "0x13E4BE0", Length = "0xC8")]
		[Token(Token = "0x60006AB")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011A")]
	private sealed class EqualUInt32 : EqualInstruction
	{

		[Address(RVA = "0x13E3CDC", Offset = "0x13E3CDC", Length = "0x8")]
		[Token(Token = "0x6000694")]
		public EqualUInt32() { }

		[Address(RVA = "0x13E4304", Offset = "0x13E4304", Length = "0xC0")]
		[Token(Token = "0x6000693")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000127")]
	private sealed class EqualUInt32LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C7C", Offset = "0x13E3C7C", Length = "0x8")]
		[Token(Token = "0x60006AE")]
		public EqualUInt32LiftedToNull() { }

		[Address(RVA = "0x13E4CA8", Offset = "0x13E4CA8", Length = "0xC8")]
		[Token(Token = "0x60006AD")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200011B")]
	private sealed class EqualUInt64 : EqualInstruction
	{

		[Address(RVA = "0x13E3CE4", Offset = "0x13E3CE4", Length = "0x8")]
		[Token(Token = "0x6000696")]
		public EqualUInt64() { }

		[Address(RVA = "0x13E43C4", Offset = "0x13E43C4", Length = "0xC0")]
		[Token(Token = "0x6000695")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000128")]
	private sealed class EqualUInt64LiftedToNull : EqualInstruction
	{

		[Address(RVA = "0x13E3C84", Offset = "0x13E3C84", Length = "0x8")]
		[Token(Token = "0x60006B0")]
		public EqualUInt64LiftedToNull() { }

		[Address(RVA = "0x13E4D70", Offset = "0x13E4D70", Length = "0xC8")]
		[Token(Token = "0x60006AF")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000251")]
	private static Instruction s_reference; //Field offset: 0x0
	[Token(Token = "0x4000252")]
	private static Instruction s_Boolean; //Field offset: 0x8
	[Token(Token = "0x4000253")]
	private static Instruction s_SByte; //Field offset: 0x10
	[Token(Token = "0x4000254")]
	private static Instruction s_Int16; //Field offset: 0x18
	[Token(Token = "0x4000255")]
	private static Instruction s_Char; //Field offset: 0x20
	[Token(Token = "0x4000256")]
	private static Instruction s_Int32; //Field offset: 0x28
	[Token(Token = "0x4000257")]
	private static Instruction s_Int64; //Field offset: 0x30
	[Token(Token = "0x4000258")]
	private static Instruction s_Byte; //Field offset: 0x38
	[Token(Token = "0x4000259")]
	private static Instruction s_UInt16; //Field offset: 0x40
	[Token(Token = "0x400025A")]
	private static Instruction s_UInt32; //Field offset: 0x48
	[Token(Token = "0x400025B")]
	private static Instruction s_UInt64; //Field offset: 0x50
	[Token(Token = "0x400025C")]
	private static Instruction s_Single; //Field offset: 0x58
	[Token(Token = "0x400025D")]
	private static Instruction s_Double; //Field offset: 0x60
	[Token(Token = "0x400025E")]
	private static Instruction s_BooleanLiftedToNull; //Field offset: 0x68
	[Token(Token = "0x400025F")]
	private static Instruction s_SByteLiftedToNull; //Field offset: 0x70
	[Token(Token = "0x4000260")]
	private static Instruction s_Int16LiftedToNull; //Field offset: 0x78
	[Token(Token = "0x4000261")]
	private static Instruction s_CharLiftedToNull; //Field offset: 0x80
	[Token(Token = "0x4000262")]
	private static Instruction s_Int32LiftedToNull; //Field offset: 0x88
	[Token(Token = "0x4000263")]
	private static Instruction s_Int64LiftedToNull; //Field offset: 0x90
	[Token(Token = "0x4000264")]
	private static Instruction s_ByteLiftedToNull; //Field offset: 0x98
	[Token(Token = "0x4000265")]
	private static Instruction s_UInt16LiftedToNull; //Field offset: 0xA0
	[Token(Token = "0x4000266")]
	private static Instruction s_UInt32LiftedToNull; //Field offset: 0xA8
	[Token(Token = "0x4000267")]
	private static Instruction s_UInt64LiftedToNull; //Field offset: 0xB0
	[Token(Token = "0x4000268")]
	private static Instruction s_SingleLiftedToNull; //Field offset: 0xB8
	[Token(Token = "0x4000269")]
	private static Instruction s_DoubleLiftedToNull; //Field offset: 0xC0

	[Token(Token = "0x17000192")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E33BC", Offset = "0x13E33BC", Length = "0x8")]
		[Token(Token = "0x600067E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000194")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E33CC", Offset = "0x13E33CC", Length = "0x40")]
		[Token(Token = "0x6000680")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000193")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E33C4", Offset = "0x13E33C4", Length = "0x8")]
		[Token(Token = "0x600067F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E340C", Offset = "0x13E340C", Length = "0x8")]
	[Token(Token = "0x6000681")]
	private EqualInstruction() { }

	[Address(RVA = "0x13E3414", Offset = "0x13E3414", Length = "0x828")]
	[Token(Token = "0x6000682")]
	public static Instruction Create(Type type, bool liftedToNull) { }

	[Address(RVA = "0x13E33BC", Offset = "0x13E33BC", Length = "0x8")]
	[Token(Token = "0x600067E")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E33CC", Offset = "0x13E33CC", Length = "0x40")]
	[Token(Token = "0x6000680")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E33C4", Offset = "0x13E33C4", Length = "0x8")]
	[Token(Token = "0x600067F")]
	public virtual int get_ProducedStack() { }

}

