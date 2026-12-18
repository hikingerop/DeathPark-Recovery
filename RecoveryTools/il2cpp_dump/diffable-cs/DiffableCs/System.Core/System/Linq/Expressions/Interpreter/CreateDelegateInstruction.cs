namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200022D")]
internal sealed class CreateDelegateInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003F0")]
	private readonly LightDelegateCreator _creator; //Field offset: 0x10

	[Token(Token = "0x1700022E")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1412B20", Offset = "0x1412B20", Length = "0x24")]
		[Token(Token = "0x6000ABD")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000230")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1412B4C", Offset = "0x1412B4C", Length = "0x40")]
		[Token(Token = "0x6000ABF")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700022F")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1412B44", Offset = "0x1412B44", Length = "0x8")]
		[Token(Token = "0x6000ABE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1412AF8", Offset = "0x1412AF8", Length = "0x28")]
	[Token(Token = "0x6000ABC")]
	internal CreateDelegateInstruction(LightDelegateCreator delegateCreator) { }

	[Address(RVA = "0x1412B20", Offset = "0x1412B20", Length = "0x24")]
	[Token(Token = "0x6000ABD")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1412B4C", Offset = "0x1412B4C", Length = "0x40")]
	[Token(Token = "0x6000ABF")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1412B44", Offset = "0x1412B44", Length = "0x8")]
	[Token(Token = "0x6000ABE")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1412B8C", Offset = "0x1412B8C", Length = "0x170")]
	[Token(Token = "0x6000AC0")]
	public virtual int Run(InterpretedFrame frame) { }

}

