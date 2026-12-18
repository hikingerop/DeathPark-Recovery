namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000137")]
internal sealed class LoadFieldInstruction : FieldInstruction
{

	[Token(Token = "0x1700019B")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E6058", Offset = "0x13E6058", Length = "0x8")]
		[Token(Token = "0x60006D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019A")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E6018", Offset = "0x13E6018", Length = "0x40")]
		[Token(Token = "0x60006D3")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700019C")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x13E6060", Offset = "0x13E6060", Length = "0x8")]
		[Token(Token = "0x60006D5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13E5FF0", Offset = "0x13E5FF0", Length = "0x28")]
	[Token(Token = "0x60006D2")]
	public LoadFieldInstruction(FieldInfo field) { }

	[Address(RVA = "0x13E6058", Offset = "0x13E6058", Length = "0x8")]
	[Token(Token = "0x60006D4")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E6018", Offset = "0x13E6018", Length = "0x40")]
	[Token(Token = "0x60006D3")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E6060", Offset = "0x13E6060", Length = "0x8")]
	[Token(Token = "0x60006D5")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x13E6068", Offset = "0x13E6068", Length = "0x5C")]
	[Token(Token = "0x60006D6")]
	public virtual int Run(InterpretedFrame frame) { }

}

