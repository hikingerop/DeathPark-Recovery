namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200022E")]
internal sealed class TypeIsInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003F1")]
	private readonly Type _type; //Field offset: 0x10

	[Token(Token = "0x17000231")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1412D24", Offset = "0x1412D24", Length = "0x8")]
		[Token(Token = "0x6000AC2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000233")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1412D34", Offset = "0x1412D34", Length = "0x40")]
		[Token(Token = "0x6000AC4")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000232")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1412D2C", Offset = "0x1412D2C", Length = "0x8")]
		[Token(Token = "0x6000AC3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1412CFC", Offset = "0x1412CFC", Length = "0x28")]
	[Token(Token = "0x6000AC1")]
	internal TypeIsInstruction(Type type) { }

	[Address(RVA = "0x1412D24", Offset = "0x1412D24", Length = "0x8")]
	[Token(Token = "0x6000AC2")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1412D34", Offset = "0x1412D34", Length = "0x40")]
	[Token(Token = "0x6000AC4")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1412D2C", Offset = "0x1412D2C", Length = "0x8")]
	[Token(Token = "0x6000AC3")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1412D74", Offset = "0x1412D74", Length = "0x60")]
	[Token(Token = "0x6000AC5")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x1412DD4", Offset = "0x1412DD4", Length = "0x68")]
	[Token(Token = "0x6000AC6")]
	public virtual string ToString() { }

}

