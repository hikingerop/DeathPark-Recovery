namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A3")]
internal sealed class LoadLocalFromClosureBoxedInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001D6")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1404C88", Offset = "0x1404C88", Length = "0x40")]
		[Token(Token = "0x6000934")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001D5")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1404C80", Offset = "0x1404C80", Length = "0x8")]
		[Token(Token = "0x6000933")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1404C58", Offset = "0x1404C58", Length = "0x28")]
	[Token(Token = "0x6000932")]
	internal LoadLocalFromClosureBoxedInstruction(int index) { }

	[Address(RVA = "0x1404C88", Offset = "0x1404C88", Length = "0x40")]
	[Token(Token = "0x6000934")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1404C80", Offset = "0x1404C80", Length = "0x8")]
	[Token(Token = "0x6000933")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1404CC8", Offset = "0x1404CC8", Length = "0x90")]
	[Token(Token = "0x6000935")]
	public virtual int Run(InterpretedFrame frame) { }

}

