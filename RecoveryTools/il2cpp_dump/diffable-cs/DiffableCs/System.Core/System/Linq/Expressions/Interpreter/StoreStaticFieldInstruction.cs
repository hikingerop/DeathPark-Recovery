namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000139")]
internal sealed class StoreStaticFieldInstruction : FieldInstruction
{

	[Token(Token = "0x170001A0")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x13E6204", Offset = "0x13E6204", Length = "0x8")]
		[Token(Token = "0x60006DD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019F")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x13E61C4", Offset = "0x13E61C4", Length = "0x40")]
		[Token(Token = "0x60006DC")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13E619C", Offset = "0x13E619C", Length = "0x28")]
	[Token(Token = "0x60006DB")]
	public StoreStaticFieldInstruction(FieldInfo field) { }

	[Address(RVA = "0x13E6204", Offset = "0x13E6204", Length = "0x8")]
	[Token(Token = "0x60006DD")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x13E61C4", Offset = "0x13E61C4", Length = "0x40")]
	[Token(Token = "0x60006DC")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x13E620C", Offset = "0x13E620C", Length = "0x40")]
	[Token(Token = "0x60006DE")]
	public virtual int Run(InterpretedFrame frame) { }

}

