namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200020F")]
internal abstract class RightShiftInstruction : Instruction
{
	[Token(Token = "0x2000214")]
	private sealed class RightShiftByte : RightShiftInstruction
	{

		[Address(RVA = "0x14101E4", Offset = "0x14101E4", Length = "0x8")]
		[Token(Token = "0x6000A78")]
		public RightShiftByte() { }

		[Address(RVA = "0x1410528", Offset = "0x1410528", Length = "0xC4")]
		[Token(Token = "0x6000A77")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000211")]
	private sealed class RightShiftInt16 : RightShiftInstruction
	{

		[Address(RVA = "0x14101CC", Offset = "0x14101CC", Length = "0x8")]
		[Token(Token = "0x6000A72")]
		public RightShiftInt16() { }

		[Address(RVA = "0x14102C8", Offset = "0x14102C8", Length = "0xC4")]
		[Token(Token = "0x6000A71")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000212")]
	private sealed class RightShiftInt32 : RightShiftInstruction
	{

		[Address(RVA = "0x14101D4", Offset = "0x14101D4", Length = "0x8")]
		[Token(Token = "0x6000A74")]
		public RightShiftInt32() { }

		[Address(RVA = "0x141038C", Offset = "0x141038C", Length = "0xC4")]
		[Token(Token = "0x6000A73")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000213")]
	private sealed class RightShiftInt64 : RightShiftInstruction
	{

		[Address(RVA = "0x14101DC", Offset = "0x14101DC", Length = "0x8")]
		[Token(Token = "0x6000A76")]
		public RightShiftInt64() { }

		[Address(RVA = "0x1410450", Offset = "0x1410450", Length = "0xD8")]
		[Token(Token = "0x6000A75")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000210")]
	private sealed class RightShiftSByte : RightShiftInstruction
	{

		[Address(RVA = "0x14101C4", Offset = "0x14101C4", Length = "0x8")]
		[Token(Token = "0x6000A70")]
		public RightShiftSByte() { }

		[Address(RVA = "0x1410204", Offset = "0x1410204", Length = "0xC4")]
		[Token(Token = "0x6000A6F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000215")]
	private sealed class RightShiftUInt16 : RightShiftInstruction
	{

		[Address(RVA = "0x14101EC", Offset = "0x14101EC", Length = "0x8")]
		[Token(Token = "0x6000A7A")]
		public RightShiftUInt16() { }

		[Address(RVA = "0x14105EC", Offset = "0x14105EC", Length = "0xC4")]
		[Token(Token = "0x6000A79")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000216")]
	private sealed class RightShiftUInt32 : RightShiftInstruction
	{

		[Address(RVA = "0x14101F4", Offset = "0x14101F4", Length = "0x8")]
		[Token(Token = "0x6000A7C")]
		public RightShiftUInt32() { }

		[Address(RVA = "0x14106B0", Offset = "0x14106B0", Length = "0xD8")]
		[Token(Token = "0x6000A7B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000217")]
	private sealed class RightShiftUInt64 : RightShiftInstruction
	{

		[Address(RVA = "0x14101FC", Offset = "0x14101FC", Length = "0x8")]
		[Token(Token = "0x6000A7E")]
		public RightShiftUInt64() { }

		[Address(RVA = "0x1410788", Offset = "0x1410788", Length = "0xD8")]
		[Token(Token = "0x6000A7D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003D5")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x40003D6")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x40003D7")]
	private static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x40003D8")]
	private static Instruction s_Int64; //Field offset: 0x18
	[Token(Token = "0x40003D9")]
	private static Instruction s_Byte; //Field offset: 0x20
	[Token(Token = "0x40003DA")]
	private static Instruction s_UInt16; //Field offset: 0x28
	[Token(Token = "0x40003DB")]
	private static Instruction s_UInt32; //Field offset: 0x30
	[Token(Token = "0x40003DC")]
	private static Instruction s_UInt64; //Field offset: 0x38

	[Token(Token = "0x1700021D")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140FDD0", Offset = "0x140FDD0", Length = "0x8")]
		[Token(Token = "0x6000A6A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021F")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140FDE0", Offset = "0x140FDE0", Length = "0x40")]
		[Token(Token = "0x6000A6C")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700021E")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140FDD8", Offset = "0x140FDD8", Length = "0x8")]
		[Token(Token = "0x6000A6B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140FE20", Offset = "0x140FE20", Length = "0x8")]
	[Token(Token = "0x6000A6D")]
	private RightShiftInstruction() { }

	[Address(RVA = "0x140FE28", Offset = "0x140FE28", Length = "0x39C")]
	[Token(Token = "0x6000A6E")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x140FDD0", Offset = "0x140FDD0", Length = "0x8")]
	[Token(Token = "0x6000A6A")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140FDE0", Offset = "0x140FDE0", Length = "0x40")]
	[Token(Token = "0x6000A6C")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140FDD8", Offset = "0x140FDD8", Length = "0x8")]
	[Token(Token = "0x6000A6B")]
	public virtual int get_ProducedStack() { }

}

