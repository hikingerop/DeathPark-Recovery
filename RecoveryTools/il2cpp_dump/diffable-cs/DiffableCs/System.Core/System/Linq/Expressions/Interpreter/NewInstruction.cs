namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001DB")]
internal class NewInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A4")]
	protected readonly ConstructorInfo _constructor; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003A5")]
	protected readonly int _argumentCount; //Field offset: 0x18

	[Token(Token = "0x17000207")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140A23C", Offset = "0x140A23C", Length = "0x8")]
		[Token(Token = "0x60009E0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000209")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140A24C", Offset = "0x140A24C", Length = "0x40")]
		[Token(Token = "0x60009E2")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000208")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140A244", Offset = "0x140A244", Length = "0x8")]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140A20C", Offset = "0x140A20C", Length = "0x30")]
	[Token(Token = "0x60009DF")]
	public NewInstruction(ConstructorInfo constructor, int argumentCount) { }

	[Address(RVA = "0x140A23C", Offset = "0x140A23C", Length = "0x8")]
	[Token(Token = "0x60009E0")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140A24C", Offset = "0x140A24C", Length = "0x40")]
	[Token(Token = "0x60009E2")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140A244", Offset = "0x140A244", Length = "0x8")]
	[Token(Token = "0x60009E1")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x140A3DC", Offset = "0x140A3DC", Length = "0x17C")]
	[Token(Token = "0x60009E4")]
	protected Object[] GetArgs(InterpretedFrame frame, int first) { }

	[Address(RVA = "0x140A28C", Offset = "0x140A28C", Length = "0x150")]
	[Token(Token = "0x60009E3")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x140A558", Offset = "0x140A558", Length = "0x128")]
	[Token(Token = "0x60009E5")]
	public virtual string ToString() { }

}

