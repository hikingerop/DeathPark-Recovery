namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A6")]
internal sealed class AssignLocalBoxedInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001DC")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x1405048", Offset = "0x1405048", Length = "0x8")]
		[Token(Token = "0x6000942")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DE")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1405058", Offset = "0x1405058", Length = "0x40")]
		[Token(Token = "0x6000944")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001DD")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1405050", Offset = "0x1405050", Length = "0x8")]
		[Token(Token = "0x6000943")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1405020", Offset = "0x1405020", Length = "0x28")]
	[Token(Token = "0x6000941")]
	internal AssignLocalBoxedInstruction(int index) { }

	[Address(RVA = "0x1405048", Offset = "0x1405048", Length = "0x8")]
	[Token(Token = "0x6000942")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x1405058", Offset = "0x1405058", Length = "0x40")]
	[Token(Token = "0x6000944")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1405050", Offset = "0x1405050", Length = "0x8")]
	[Token(Token = "0x6000943")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1405098", Offset = "0x1405098", Length = "0x134")]
	[Token(Token = "0x6000945")]
	public virtual int Run(InterpretedFrame frame) { }

}

