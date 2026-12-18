namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001B8")]
internal abstract class ModuloInstruction : Instruction
{
	[Token(Token = "0x20001C0")]
	private sealed class ModuloDouble : ModuloInstruction
	{

		[Address(RVA = "0x1406F8C", Offset = "0x1406F8C", Length = "0x8")]
		[Token(Token = "0x600099E")]
		public ModuloDouble() { }

		[Address(RVA = "0x14078F8", Offset = "0x14078F8", Length = "0x12C")]
		[Token(Token = "0x600099D")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001B9")]
	private sealed class ModuloInt16 : ModuloInstruction
	{

		[Address(RVA = "0x1406F54", Offset = "0x1406F54", Length = "0x8")]
		[Token(Token = "0x6000990")]
		public ModuloInt16() { }

		[Address(RVA = "0x1406F94", Offset = "0x1406F94", Length = "0x12C")]
		[Token(Token = "0x600098F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BA")]
	private sealed class ModuloInt32 : ModuloInstruction
	{

		[Address(RVA = "0x1406F5C", Offset = "0x1406F5C", Length = "0x8")]
		[Token(Token = "0x6000992")]
		public ModuloInt32() { }

		[Address(RVA = "0x14070C0", Offset = "0x14070C0", Length = "0x118")]
		[Token(Token = "0x6000991")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BB")]
	private sealed class ModuloInt64 : ModuloInstruction
	{

		[Address(RVA = "0x1406F64", Offset = "0x1406F64", Length = "0x8")]
		[Token(Token = "0x6000994")]
		public ModuloInt64() { }

		[Address(RVA = "0x140731C", Offset = "0x140731C", Length = "0x12C")]
		[Token(Token = "0x6000993")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BF")]
	private sealed class ModuloSingle : ModuloInstruction
	{

		[Address(RVA = "0x1406F84", Offset = "0x1406F84", Length = "0x8")]
		[Token(Token = "0x600099C")]
		public ModuloSingle() { }

		[Address(RVA = "0x14077CC", Offset = "0x14077CC", Length = "0x12C")]
		[Token(Token = "0x600099B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BC")]
	private sealed class ModuloUInt16 : ModuloInstruction
	{

		[Address(RVA = "0x1406F6C", Offset = "0x1406F6C", Length = "0x8")]
		[Token(Token = "0x6000996")]
		public ModuloUInt16() { }

		[Address(RVA = "0x1407448", Offset = "0x1407448", Length = "0x12C")]
		[Token(Token = "0x6000995")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BD")]
	private sealed class ModuloUInt32 : ModuloInstruction
	{

		[Address(RVA = "0x1406F74", Offset = "0x1406F74", Length = "0x8")]
		[Token(Token = "0x6000998")]
		public ModuloUInt32() { }

		[Address(RVA = "0x1407574", Offset = "0x1407574", Length = "0x12C")]
		[Token(Token = "0x6000997")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001BE")]
	private sealed class ModuloUInt64 : ModuloInstruction
	{

		[Address(RVA = "0x1406F7C", Offset = "0x1406F7C", Length = "0x8")]
		[Token(Token = "0x600099A")]
		public ModuloUInt64() { }

		[Address(RVA = "0x14076A0", Offset = "0x14076A0", Length = "0x12C")]
		[Token(Token = "0x6000999")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x4000386")]
	private static Instruction s_Int16; //Field offset: 0x0
	[Token(Token = "0x4000387")]
	private static Instruction s_Int32; //Field offset: 0x8
	[Token(Token = "0x4000388")]
	private static Instruction s_Int64; //Field offset: 0x10
	[Token(Token = "0x4000389")]
	private static Instruction s_UInt16; //Field offset: 0x18
	[Token(Token = "0x400038A")]
	private static Instruction s_UInt32; //Field offset: 0x20
	[Token(Token = "0x400038B")]
	private static Instruction s_UInt64; //Field offset: 0x28
	[Token(Token = "0x400038C")]
	private static Instruction s_Single; //Field offset: 0x30
	[Token(Token = "0x400038D")]
	private static Instruction s_Double; //Field offset: 0x38

	[Token(Token = "0x170001F8")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1406B60", Offset = "0x1406B60", Length = "0x8")]
		[Token(Token = "0x600098A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FA")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1406B70", Offset = "0x1406B70", Length = "0x40")]
		[Token(Token = "0x600098C")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001F9")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1406B68", Offset = "0x1406B68", Length = "0x8")]
		[Token(Token = "0x600098B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1406BB0", Offset = "0x1406BB0", Length = "0x8")]
	[Token(Token = "0x600098D")]
	private ModuloInstruction() { }

	[Address(RVA = "0x1406BB8", Offset = "0x1406BB8", Length = "0x39C")]
	[Token(Token = "0x600098E")]
	public static Instruction Create(Type type) { }

	[Address(RVA = "0x1406B60", Offset = "0x1406B60", Length = "0x8")]
	[Token(Token = "0x600098A")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1406B70", Offset = "0x1406B70", Length = "0x40")]
	[Token(Token = "0x600098C")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1406B68", Offset = "0x1406B68", Length = "0x8")]
	[Token(Token = "0x600098B")]
	public virtual int get_ProducedStack() { }

}

