namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000205")]
internal abstract class OrInstruction : Instruction
{
	[Token(Token = "0x200020E")]
	private sealed class OrBoolean : OrInstruction
	{

		[Address(RVA = "0x140F5A8", Offset = "0x140F5A8", Length = "0x8")]
		[Token(Token = "0x6000A69")]
		public OrBoolean() { }

		[Address(RVA = "0x140FC80", Offset = "0x140FC80", Length = "0x150")]
		[Token(Token = "0x6000A68")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200020A")]
	private sealed class OrByte : OrInstruction
	{

		[Address(RVA = "0x140F588", Offset = "0x140F588", Length = "0x8")]
		[Token(Token = "0x6000A61")]
		public OrByte() { }

		[Address(RVA = "0x140F910", Offset = "0x140F910", Length = "0xD4")]
		[Token(Token = "0x6000A60")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000207")]
	private sealed class OrInt16 : OrInstruction
	{

		[Address(RVA = "0x140F570", Offset = "0x140F570", Length = "0x8")]
		[Token(Token = "0x6000A5B")]
		public OrInt16() { }

		[Address(RVA = "0x140F684", Offset = "0x140F684", Length = "0xD4")]
		[Token(Token = "0x6000A5A")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000208")]
	private sealed class OrInt32 : OrInstruction
	{

		[Address(RVA = "0x140F578", Offset = "0x140F578", Length = "0x8")]
		[Token(Token = "0x6000A5D")]
		public OrInt32() { }

		[Address(RVA = "0x140F758", Offset = "0x140F758", Length = "0xD4")]
		[Token(Token = "0x6000A5C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000209")]
	private sealed class OrInt64 : OrInstruction
	{

		[Address(RVA = "0x140F580", Offset = "0x140F580", Length = "0x8")]
		[Token(Token = "0x6000A5F")]
		public OrInt64() { }

		[Address(RVA = "0x140F82C", Offset = "0x140F82C", Length = "0xE4")]
		[Token(Token = "0x6000A5E")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000206")]
	private sealed class OrSByte : OrInstruction
	{

		[Address(RVA = "0x140F568", Offset = "0x140F568", Length = "0x8")]
		[Token(Token = "0x6000A59")]
		public OrSByte() { }

		[Address(RVA = "0x140F5B0", Offset = "0x140F5B0", Length = "0xD4")]
		[Token(Token = "0x6000A58")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200020B")]
	private sealed class OrUInt16 : OrInstruction
	{

		[Address(RVA = "0x140F590", Offset = "0x140F590", Length = "0x8")]
		[Token(Token = "0x6000A63")]
		public OrUInt16() { }

		[Address(RVA = "0x140F9E4", Offset = "0x140F9E4", Length = "0xD4")]
		[Token(Token = "0x6000A62")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200020C")]
	private sealed class OrUInt32 : OrInstruction
	{

		[Address(RVA = "0x140F598", Offset = "0x140F598", Length = "0x8")]
		[Token(Token = "0x6000A65")]
		public OrUInt32() { }

		[Address(RVA = "0x140FAB8", Offset = "0x140FAB8", Length = "0xE4")]
		[Token(Token = "0x6000A64")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200020D")]
	private sealed class OrUInt64 : OrInstruction
	{

		[Address(RVA = "0x140F5A0", Offset = "0x140F5A0", Length = "0x8")]
		[Token(Token = "0x6000A67")]
		public OrUInt64() { }

		[Address(RVA = "0x140FB9C", Offset = "0x140FB9C", Length = "0xE4")]
		[Token(Token = "0x6000A66")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003CC")]
	private static Instruction s_SByte; //Field offset: 0x0
	[Token(Token = "0x40003CD")]
	private static Instruction s_Int16; //Field offset: 0x8
	[Token(Token = "0x40003CE")]
	private static Instruction s_Int32; //Field offset: 0x10
	[Token(Token = "0x40003CF")]
	private static Instruction s_Int64; //Field offset: 0x18
	[Token(Token = "0x40003D0")]
	private static Instruction s_Byte; //Field offset: 0x20
	[Token(Token = "0x40003D1")]
	private static Instruction s_UInt16; //Field offset: 0x28
	[Token(Token = "0x40003D2")]
	private static Instruction s_UInt32; //Field offset: 0x30
	[Token(Token = "0x40003D3")]
	private static Instruction s_UInt64; //Field offset: 0x38
	[Token(Token = "0x40003D4")]
	private static Instruction s_Boolean; //Field offset: 0x40

	[Token(Token = "0x1700021A")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140F11C", Offset = "0x140F11C", Length = "0x8")]
		[Token(Token = "0x6000A53")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140F12C", Offset = "0x140F12C", Length = "0x40")]
		[Token(Token = "0x6000A55")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700021B")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140F124", Offset = "0x140F124", Length = "0x8")]
		[Token(Token = "0x6000A54")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140F16C", Offset = "0x140F16C", Length = "0x8")]
	[Token(Token = "0x6000A56")]
	private OrInstruction() { }

	[Address(RVA = "0x140F174", Offset = "0x140F174", Length = "0x3F4")]
	[Token(Token = "0x6000A57")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x140F11C", Offset = "0x140F11C", Length = "0x8")]
	[Token(Token = "0x6000A53")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140F12C", Offset = "0x140F12C", Length = "0x40")]
	[Token(Token = "0x6000A55")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140F124", Offset = "0x140F124", Length = "0x8")]
	[Token(Token = "0x6000A54")]
	public virtual int get_ProducedStack() { }

}

