namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A1")]
internal sealed class LoadLocalBoxedInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001D2")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1404924", Offset = "0x1404924", Length = "0x40")]
		[Token(Token = "0x600092C")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001D1")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140491C", Offset = "0x140491C", Length = "0x8")]
		[Token(Token = "0x600092B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14048F4", Offset = "0x14048F4", Length = "0x28")]
	[Token(Token = "0x600092A")]
	internal LoadLocalBoxedInstruction(int index) { }

	[Address(RVA = "0x1404924", Offset = "0x1404924", Length = "0x40")]
	[Token(Token = "0x600092C")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140491C", Offset = "0x140491C", Length = "0x8")]
	[Token(Token = "0x600092B")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1404964", Offset = "0x1404964", Length = "0x15C")]
	[Token(Token = "0x600092D")]
	public virtual int Run(InterpretedFrame frame) { }

}

