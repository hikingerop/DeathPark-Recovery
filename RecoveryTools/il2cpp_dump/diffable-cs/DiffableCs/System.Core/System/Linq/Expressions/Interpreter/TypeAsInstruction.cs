namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200022F")]
internal sealed class TypeAsInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003F2")]
	private readonly Type _type; //Field offset: 0x10

	[Token(Token = "0x17000234")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1412E64", Offset = "0x1412E64", Length = "0x8")]
		[Token(Token = "0x6000AC8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000236")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1412E74", Offset = "0x1412E74", Length = "0x40")]
		[Token(Token = "0x6000ACA")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000235")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1412E6C", Offset = "0x1412E6C", Length = "0x8")]
		[Token(Token = "0x6000AC9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1412E3C", Offset = "0x1412E3C", Length = "0x28")]
	[Token(Token = "0x6000AC7")]
	internal TypeAsInstruction(Type type) { }

	[Address(RVA = "0x1412E64", Offset = "0x1412E64", Length = "0x8")]
	[Token(Token = "0x6000AC8")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1412E74", Offset = "0x1412E74", Length = "0x40")]
	[Token(Token = "0x6000ACA")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1412E6C", Offset = "0x1412E6C", Length = "0x8")]
	[Token(Token = "0x6000AC9")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1412EB4", Offset = "0x1412EB4", Length = "0x6C")]
	[Token(Token = "0x6000ACB")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x1412F20", Offset = "0x1412F20", Length = "0x68")]
	[Token(Token = "0x6000ACC")]
	public virtual string ToString() { }

}

