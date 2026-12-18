namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000239")]
internal abstract class CastInstruction : Instruction
{
	[Token(Token = "0x200023B")]
	private abstract class CastInstructionNoT : CastInstruction
	{
		[Token(Token = "0x200023C")]
		private sealed class Ref : CastInstructionNoT
		{

			[Address(RVA = "0x141402C", Offset = "0x141402C", Length = "0x28")]
			[Token(Token = "0x6000AF4")]
			public Ref(Type t) { }

			[Address(RVA = "0x14141A4", Offset = "0x14141A4", Length = "0x1C")]
			[Token(Token = "0x6000AF5")]
			protected virtual void ConvertNull(InterpretedFrame frame) { }

		}

		[Token(Token = "0x200023D")]
		private sealed class Value : CastInstructionNoT
		{

			[Address(RVA = "0x1414004", Offset = "0x1414004", Length = "0x28")]
			[Token(Token = "0x6000AF6")]
			public Value(Type t) { }

			[Address(RVA = "0x14141C0", Offset = "0x14141C0", Length = "0x38")]
			[Token(Token = "0x6000AF7")]
			protected virtual void ConvertNull(InterpretedFrame frame) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400040A")]
		private readonly Type _t; //Field offset: 0x10

		[Address(RVA = "0x1413FDC", Offset = "0x1413FDC", Length = "0x28")]
		[Token(Token = "0x6000AF0")]
		protected CastInstructionNoT(Type t) { }

		[Token(Token = "0x6000AF3")]
		protected abstract void ConvertNull(InterpretedFrame frame) { }

		[Address(RVA = "0x1413F14", Offset = "0x1413F14", Length = "0xC0")]
		[Token(Token = "0x6000AF1")]
		public static CastInstruction Create(Type t) { }

		[Address(RVA = "0x1414054", Offset = "0x1414054", Length = "0x150")]
		[Token(Token = "0x6000AF2")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x200023A")]
	private sealed class CastInstructionT : CastInstruction
	{

		[Address(RVA = "0xFA3CC4", Offset = "0xFA3CC4", Length = "0x8")]
		[Token(Token = "0x6000AEF")]
		public CastInstructionT`1() { }

		[Address(RVA = "0xFA3BC4", Offset = "0xFA3BC4", Length = "0x100")]
		[Token(Token = "0x6000AEE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003FB")]
	private static CastInstruction s_Boolean; //Field offset: 0x0
	[Token(Token = "0x40003FC")]
	private static CastInstruction s_Byte; //Field offset: 0x8
	[Token(Token = "0x40003FD")]
	private static CastInstruction s_Char; //Field offset: 0x10
	[Token(Token = "0x40003FE")]
	private static CastInstruction s_DateTime; //Field offset: 0x18
	[Token(Token = "0x40003FF")]
	private static CastInstruction s_Decimal; //Field offset: 0x20
	[Token(Token = "0x4000400")]
	private static CastInstruction s_Double; //Field offset: 0x28
	[Token(Token = "0x4000401")]
	private static CastInstruction s_Int16; //Field offset: 0x30
	[Token(Token = "0x4000402")]
	private static CastInstruction s_Int32; //Field offset: 0x38
	[Token(Token = "0x4000403")]
	private static CastInstruction s_Int64; //Field offset: 0x40
	[Token(Token = "0x4000404")]
	private static CastInstruction s_SByte; //Field offset: 0x48
	[Token(Token = "0x4000405")]
	private static CastInstruction s_Single; //Field offset: 0x50
	[Token(Token = "0x4000406")]
	private static CastInstruction s_String; //Field offset: 0x58
	[Token(Token = "0x4000407")]
	private static CastInstruction s_UInt16; //Field offset: 0x60
	[Token(Token = "0x4000408")]
	private static CastInstruction s_UInt32; //Field offset: 0x68
	[Token(Token = "0x4000409")]
	private static CastInstruction s_UInt64; //Field offset: 0x70

	[Token(Token = "0x1700023F")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x141384C", Offset = "0x141384C", Length = "0x8")]
		[Token(Token = "0x6000AE9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000241")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x141385C", Offset = "0x141385C", Length = "0x40")]
		[Token(Token = "0x6000AEB")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000240")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1413854", Offset = "0x1413854", Length = "0x8")]
		[Token(Token = "0x6000AEA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1413FD4", Offset = "0x1413FD4", Length = "0x8")]
	[Token(Token = "0x6000AED")]
	protected CastInstruction() { }

	[Address(RVA = "0x141389C", Offset = "0x141389C", Length = "0x678")]
	[Token(Token = "0x6000AEC")]
	public static Instruction Create(Type t) { }

	[Address(RVA = "0x141384C", Offset = "0x141384C", Length = "0x8")]
	[Token(Token = "0x6000AE9")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x141385C", Offset = "0x141385C", Length = "0x40")]
	[Token(Token = "0x6000AEB")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1413854", Offset = "0x1413854", Length = "0x8")]
	[Token(Token = "0x6000AEA")]
	public virtual int get_ProducedStack() { }

}

