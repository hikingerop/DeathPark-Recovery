namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001DD")]
internal abstract class NotEqualInstruction : Instruction
{
	[Token(Token = "0x20001DE")]
	private sealed class NotEqualBoolean : NotEqualInstruction
	{

		[Address(RVA = "0x140B21C", Offset = "0x140B21C", Length = "0x8")]
		[Token(Token = "0x60009EF")]
		public NotEqualBoolean() { }

		[Address(RVA = "0x140B284", Offset = "0x140B284", Length = "0xC4")]
		[Token(Token = "0x60009EE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E4")]
	private sealed class NotEqualByte : NotEqualInstruction
	{

		[Address(RVA = "0x140B24C", Offset = "0x140B24C", Length = "0x8")]
		[Token(Token = "0x60009FB")]
		public NotEqualByte() { }

		[Address(RVA = "0x140B71C", Offset = "0x140B71C", Length = "0xC4")]
		[Token(Token = "0x60009FA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F0")]
	private sealed class NotEqualByteLiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1EC", Offset = "0x140B1EC", Length = "0x8")]
		[Token(Token = "0x6000A13")]
		public NotEqualByteLiftedToNull() { }

		[Address(RVA = "0x140C000", Offset = "0x140C000", Length = "0xC8")]
		[Token(Token = "0x6000A12")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E1")]
	private sealed class NotEqualChar : NotEqualInstruction
	{

		[Address(RVA = "0x140B234", Offset = "0x140B234", Length = "0x8")]
		[Token(Token = "0x60009F5")]
		public NotEqualChar() { }

		[Address(RVA = "0x140B4D0", Offset = "0x140B4D0", Length = "0xC4")]
		[Token(Token = "0x60009F4")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001ED")]
	private sealed class NotEqualCharLiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1D4", Offset = "0x140B1D4", Length = "0x8")]
		[Token(Token = "0x6000A0D")]
		public NotEqualCharLiftedToNull() { }

		[Address(RVA = "0x140BDA8", Offset = "0x140BDA8", Length = "0xC8")]
		[Token(Token = "0x6000A0C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E9")]
	private sealed class NotEqualDouble : NotEqualInstruction
	{

		[Address(RVA = "0x140B274", Offset = "0x140B274", Length = "0x8")]
		[Token(Token = "0x6000A05")]
		public NotEqualDouble() { }

		[Address(RVA = "0x140BAF8", Offset = "0x140BAF8", Length = "0xCC")]
		[Token(Token = "0x6000A04")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F5")]
	private sealed class NotEqualDoubleLiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B214", Offset = "0x140B214", Length = "0x8")]
		[Token(Token = "0x6000A1D")]
		public NotEqualDoubleLiftedToNull() { }

		[Address(RVA = "0x140C3F0", Offset = "0x140C3F0", Length = "0xD0")]
		[Token(Token = "0x6000A1C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E0")]
	private sealed class NotEqualInt16 : NotEqualInstruction
	{

		[Address(RVA = "0x140B22C", Offset = "0x140B22C", Length = "0x8")]
		[Token(Token = "0x60009F3")]
		public NotEqualInt16() { }

		[Address(RVA = "0x140B40C", Offset = "0x140B40C", Length = "0xC4")]
		[Token(Token = "0x60009F2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001EC")]
	private sealed class NotEqualInt16LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1CC", Offset = "0x140B1CC", Length = "0x8")]
		[Token(Token = "0x6000A0B")]
		public NotEqualInt16LiftedToNull() { }

		[Address(RVA = "0x140BCE0", Offset = "0x140BCE0", Length = "0xC8")]
		[Token(Token = "0x6000A0A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E2")]
	private sealed class NotEqualInt32 : NotEqualInstruction
	{

		[Address(RVA = "0x140B23C", Offset = "0x140B23C", Length = "0x8")]
		[Token(Token = "0x60009F7")]
		public NotEqualInt32() { }

		[Address(RVA = "0x140B594", Offset = "0x140B594", Length = "0xC4")]
		[Token(Token = "0x60009F6")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001EE")]
	private sealed class NotEqualInt32LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1DC", Offset = "0x140B1DC", Length = "0x8")]
		[Token(Token = "0x6000A0F")]
		public NotEqualInt32LiftedToNull() { }

		[Address(RVA = "0x140BE70", Offset = "0x140BE70", Length = "0xC8")]
		[Token(Token = "0x6000A0E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E3")]
	private sealed class NotEqualInt64 : NotEqualInstruction
	{

		[Address(RVA = "0x140B244", Offset = "0x140B244", Length = "0x8")]
		[Token(Token = "0x60009F9")]
		public NotEqualInt64() { }

		[Address(RVA = "0x140B658", Offset = "0x140B658", Length = "0xC4")]
		[Token(Token = "0x60009F8")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001EF")]
	private sealed class NotEqualInt64LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1E4", Offset = "0x140B1E4", Length = "0x8")]
		[Token(Token = "0x6000A11")]
		public NotEqualInt64LiftedToNull() { }

		[Address(RVA = "0x140BF38", Offset = "0x140BF38", Length = "0xC8")]
		[Token(Token = "0x6000A10")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001EA")]
	private sealed class NotEqualReference : NotEqualInstruction
	{

		[Address(RVA = "0x140B27C", Offset = "0x140B27C", Length = "0x8")]
		[Token(Token = "0x6000A07")]
		public NotEqualReference() { }

		[Address(RVA = "0x140BBC4", Offset = "0x140BBC4", Length = "0x54")]
		[Token(Token = "0x6000A06")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001DF")]
	private sealed class NotEqualSByte : NotEqualInstruction
	{

		[Address(RVA = "0x140B224", Offset = "0x140B224", Length = "0x8")]
		[Token(Token = "0x60009F1")]
		public NotEqualSByte() { }

		[Address(RVA = "0x140B348", Offset = "0x140B348", Length = "0xC4")]
		[Token(Token = "0x60009F0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001EB")]
	private sealed class NotEqualSByteLiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1C4", Offset = "0x140B1C4", Length = "0x8")]
		[Token(Token = "0x6000A09")]
		public NotEqualSByteLiftedToNull() { }

		[Address(RVA = "0x140BC18", Offset = "0x140BC18", Length = "0xC8")]
		[Token(Token = "0x6000A08")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E8")]
	private sealed class NotEqualSingle : NotEqualInstruction
	{

		[Address(RVA = "0x140B26C", Offset = "0x140B26C", Length = "0x8")]
		[Token(Token = "0x6000A03")]
		public NotEqualSingle() { }

		[Address(RVA = "0x140BA2C", Offset = "0x140BA2C", Length = "0xCC")]
		[Token(Token = "0x6000A02")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F4")]
	private sealed class NotEqualSingleLiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B20C", Offset = "0x140B20C", Length = "0x8")]
		[Token(Token = "0x6000A1B")]
		public NotEqualSingleLiftedToNull() { }

		[Address(RVA = "0x140C320", Offset = "0x140C320", Length = "0xD0")]
		[Token(Token = "0x6000A1A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E5")]
	private sealed class NotEqualUInt16 : NotEqualInstruction
	{

		[Address(RVA = "0x140B254", Offset = "0x140B254", Length = "0x8")]
		[Token(Token = "0x60009FD")]
		public NotEqualUInt16() { }

		[Address(RVA = "0x140B7E0", Offset = "0x140B7E0", Length = "0xC4")]
		[Token(Token = "0x60009FC")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F1")]
	private sealed class NotEqualUInt16LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1F4", Offset = "0x140B1F4", Length = "0x8")]
		[Token(Token = "0x6000A15")]
		public NotEqualUInt16LiftedToNull() { }

		[Address(RVA = "0x140C0C8", Offset = "0x140C0C8", Length = "0xC8")]
		[Token(Token = "0x6000A14")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E6")]
	private sealed class NotEqualUInt32 : NotEqualInstruction
	{

		[Address(RVA = "0x140B25C", Offset = "0x140B25C", Length = "0x8")]
		[Token(Token = "0x60009FF")]
		public NotEqualUInt32() { }

		[Address(RVA = "0x140B8A4", Offset = "0x140B8A4", Length = "0xC4")]
		[Token(Token = "0x60009FE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F2")]
	private sealed class NotEqualUInt32LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B1FC", Offset = "0x140B1FC", Length = "0x8")]
		[Token(Token = "0x6000A17")]
		public NotEqualUInt32LiftedToNull() { }

		[Address(RVA = "0x140C190", Offset = "0x140C190", Length = "0xC8")]
		[Token(Token = "0x6000A16")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001E7")]
	private sealed class NotEqualUInt64 : NotEqualInstruction
	{

		[Address(RVA = "0x140B264", Offset = "0x140B264", Length = "0x8")]
		[Token(Token = "0x6000A01")]
		public NotEqualUInt64() { }

		[Address(RVA = "0x140B968", Offset = "0x140B968", Length = "0xC4")]
		[Token(Token = "0x6000A00")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001F3")]
	private sealed class NotEqualUInt64LiftedToNull : NotEqualInstruction
	{

		[Address(RVA = "0x140B204", Offset = "0x140B204", Length = "0x8")]
		[Token(Token = "0x6000A19")]
		public NotEqualUInt64LiftedToNull() { }

		[Address(RVA = "0x140C258", Offset = "0x140C258", Length = "0xC8")]
		[Token(Token = "0x6000A18")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003A7")]
	private static Instruction s_reference; //Field offset: 0x0
	[Token(Token = "0x40003A8")]
	private static Instruction s_Boolean; //Field offset: 0x8
	[Token(Token = "0x40003A9")]
	private static Instruction s_SByte; //Field offset: 0x10
	[Token(Token = "0x40003AA")]
	private static Instruction s_Int16; //Field offset: 0x18
	[Token(Token = "0x40003AB")]
	private static Instruction s_Char; //Field offset: 0x20
	[Token(Token = "0x40003AC")]
	private static Instruction s_Int32; //Field offset: 0x28
	[Token(Token = "0x40003AD")]
	private static Instruction s_Int64; //Field offset: 0x30
	[Token(Token = "0x40003AE")]
	private static Instruction s_Byte; //Field offset: 0x38
	[Token(Token = "0x40003AF")]
	private static Instruction s_UInt16; //Field offset: 0x40
	[Token(Token = "0x40003B0")]
	private static Instruction s_UInt32; //Field offset: 0x48
	[Token(Token = "0x40003B1")]
	private static Instruction s_UInt64; //Field offset: 0x50
	[Token(Token = "0x40003B2")]
	private static Instruction s_Single; //Field offset: 0x58
	[Token(Token = "0x40003B3")]
	private static Instruction s_Double; //Field offset: 0x60
	[Token(Token = "0x40003B4")]
	private static Instruction s_SByteLiftedToNull; //Field offset: 0x68
	[Token(Token = "0x40003B5")]
	private static Instruction s_Int16LiftedToNull; //Field offset: 0x70
	[Token(Token = "0x40003B6")]
	private static Instruction s_CharLiftedToNull; //Field offset: 0x78
	[Token(Token = "0x40003B7")]
	private static Instruction s_Int32LiftedToNull; //Field offset: 0x80
	[Token(Token = "0x40003B8")]
	private static Instruction s_Int64LiftedToNull; //Field offset: 0x88
	[Token(Token = "0x40003B9")]
	private static Instruction s_ByteLiftedToNull; //Field offset: 0x90
	[Token(Token = "0x40003BA")]
	private static Instruction s_UInt16LiftedToNull; //Field offset: 0x98
	[Token(Token = "0x40003BB")]
	private static Instruction s_UInt32LiftedToNull; //Field offset: 0xA0
	[Token(Token = "0x40003BC")]
	private static Instruction s_UInt64LiftedToNull; //Field offset: 0xA8
	[Token(Token = "0x40003BD")]
	private static Instruction s_SingleLiftedToNull; //Field offset: 0xB0
	[Token(Token = "0x40003BE")]
	private static Instruction s_DoubleLiftedToNull; //Field offset: 0xB8

	[Token(Token = "0x1700020B")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140A91C", Offset = "0x140A91C", Length = "0x8")]
		[Token(Token = "0x60009E9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020D")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140A92C", Offset = "0x140A92C", Length = "0x40")]
		[Token(Token = "0x60009EB")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700020C")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140A924", Offset = "0x140A924", Length = "0x8")]
		[Token(Token = "0x60009EA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140A96C", Offset = "0x140A96C", Length = "0x8")]
	[Token(Token = "0x60009EC")]
	private NotEqualInstruction() { }

	[Address(RVA = "0x140A974", Offset = "0x140A974", Length = "0x850")]
	[Token(Token = "0x60009ED")]
	public static Instruction Create(Type type, bool liftedToNull) { }

	[Address(RVA = "0x140A91C", Offset = "0x140A91C", Length = "0x8")]
	[Token(Token = "0x60009E9")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140A92C", Offset = "0x140A92C", Length = "0x40")]
	[Token(Token = "0x60009EB")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140A924", Offset = "0x140A924", Length = "0x8")]
	[Token(Token = "0x60009EA")]
	public virtual int get_ProducedStack() { }

}

