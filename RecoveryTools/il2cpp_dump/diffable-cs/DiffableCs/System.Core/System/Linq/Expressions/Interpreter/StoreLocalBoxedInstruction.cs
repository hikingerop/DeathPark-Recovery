namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A7")]
internal sealed class StoreLocalBoxedInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001DF")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x14051F4", Offset = "0x14051F4", Length = "0x8")]
		[Token(Token = "0x6000947")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E0")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14051FC", Offset = "0x14051FC", Length = "0x40")]
		[Token(Token = "0x6000948")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x14051CC", Offset = "0x14051CC", Length = "0x28")]
	[Token(Token = "0x6000946")]
	internal StoreLocalBoxedInstruction(int index) { }

	[Address(RVA = "0x14051F4", Offset = "0x14051F4", Length = "0x8")]
	[Token(Token = "0x6000947")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x14051FC", Offset = "0x14051FC", Length = "0x40")]
	[Token(Token = "0x6000948")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140523C", Offset = "0x140523C", Length = "0x140")]
	[Token(Token = "0x6000949")]
	public virtual int Run(InterpretedFrame frame) { }

}

