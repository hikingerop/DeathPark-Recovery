namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000168")]
internal abstract class LeftShiftInstruction : Instruction
{
	[Token(Token = "0x200016D")]
	private sealed class LeftShiftByte : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14BC", Offset = "0x13F14BC", Length = "0x8")]
		[Token(Token = "0x60007FD")]
		public LeftShiftByte() { }

		[Address(RVA = "0x13F17C4", Offset = "0x13F17C4", Length = "0xB4")]
		[Token(Token = "0x60007FC")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200016A")]
	private sealed class LeftShiftInt16 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14A4", Offset = "0x13F14A4", Length = "0x8")]
		[Token(Token = "0x60007F7")]
		public LeftShiftInt16() { }

		[Address(RVA = "0x13F1590", Offset = "0x13F1590", Length = "0xB4")]
		[Token(Token = "0x60007F6")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200016B")]
	private sealed class LeftShiftInt32 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14AC", Offset = "0x13F14AC", Length = "0x8")]
		[Token(Token = "0x60007F9")]
		public LeftShiftInt32() { }

		[Address(RVA = "0x13F1644", Offset = "0x13F1644", Length = "0xB4")]
		[Token(Token = "0x60007F8")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200016C")]
	private sealed class LeftShiftInt64 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14B4", Offset = "0x13F14B4", Length = "0x8")]
		[Token(Token = "0x60007FB")]
		public LeftShiftInt64() { }

		[Address(RVA = "0x13F16F8", Offset = "0x13F16F8", Length = "0xCC")]
		[Token(Token = "0x60007FA")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000169")]
	private sealed class LeftShiftSByte : LeftShiftInstruction
	{

		[Address(RVA = "0x13F149C", Offset = "0x13F149C", Length = "0x8")]
		[Token(Token = "0x60007F5")]
		public LeftShiftSByte() { }

		[Address(RVA = "0x13F14DC", Offset = "0x13F14DC", Length = "0xB4")]
		[Token(Token = "0x60007F4")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200016E")]
	private sealed class LeftShiftUInt16 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14C4", Offset = "0x13F14C4", Length = "0x8")]
		[Token(Token = "0x60007FF")]
		public LeftShiftUInt16() { }

		[Address(RVA = "0x13F1878", Offset = "0x13F1878", Length = "0xB4")]
		[Token(Token = "0x60007FE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200016F")]
	private sealed class LeftShiftUInt32 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14CC", Offset = "0x13F14CC", Length = "0x8")]
		[Token(Token = "0x6000801")]
		public LeftShiftUInt32() { }

		[Address(RVA = "0x13F192C", Offset = "0x13F192C", Length = "0xCC")]
		[Token(Token = "0x6000800")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000170")]
	private sealed class LeftShiftUInt64 : LeftShiftInstruction
	{

		[Address(RVA = "0x13F14D4", Offset = "0x13F14D4", Length = "0x8")]
		[Token(Token = "0x6000803")]
		public LeftShiftUInt64() { }

		[Address(RVA = "0x13F19F8", Offset = "0x13F19F8", Length = "0xCC")]
		[Token(Token = "0x6000802")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40002FB")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x40002FC")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x40002FD")]
	private static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x40002FE")]
	private static Instruction s_Int64; //Field offset: 0x18
	[Token(Token = "0x40002FF")]
	private static Instruction s_Byte; //Field offset: 0x20
	[Token(Token = "0x4000300")]
	private static Instruction s_UInt16; //Field offset: 0x28
	[Token(Token = "0x4000301")]
	private static Instruction s_UInt32; //Field offset: 0x30
	[Token(Token = "0x4000302")]
	private static Instruction s_UInt64; //Field offset: 0x38

	[Token(Token = "0x170001C0")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13F1444", Offset = "0x13F1444", Length = "0x8")]
		[Token(Token = "0x60007EF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C2")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13F1454", Offset = "0x13F1454", Length = "0x40")]
		[Token(Token = "0x60007F1")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001C1")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13F144C", Offset = "0x13F144C", Length = "0x8")]
		[Token(Token = "0x60007F0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13F1494", Offset = "0x13F1494", Length = "0x8")]
	[Token(Token = "0x60007F2")]
	private LeftShiftInstruction() { }

	[Address(RVA = "0x13EC508", Offset = "0x13EC508", Length = "0x39C")]
	[Token(Token = "0x60007F3")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x13F1444", Offset = "0x13F1444", Length = "0x8")]
	[Token(Token = "0x60007EF")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13F1454", Offset = "0x13F1454", Length = "0x40")]
	[Token(Token = "0x60007F1")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13F144C", Offset = "0x13F144C", Length = "0x8")]
	[Token(Token = "0x60007F0")]
	public virtual int get_ProducedStack() { }

}

