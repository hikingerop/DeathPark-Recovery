namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001A2")]
internal sealed class LoadLocalFromClosureInstruction : LocalAccessInstruction
{

	[Token(Token = "0x170001D4")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1404AF0", Offset = "0x1404AF0", Length = "0x40")]
		[Token(Token = "0x6000930")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001D3")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1404AE8", Offset = "0x1404AE8", Length = "0x8")]
		[Token(Token = "0x600092F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1404AC0", Offset = "0x1404AC0", Length = "0x28")]
	[Token(Token = "0x600092E")]
	internal LoadLocalFromClosureInstruction(int index) { }

	[Address(RVA = "0x1404AF0", Offset = "0x1404AF0", Length = "0x40")]
	[Token(Token = "0x6000930")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1404AE8", Offset = "0x1404AE8", Length = "0x8")]
	[Token(Token = "0x600092F")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1404B30", Offset = "0x1404B30", Length = "0x128")]
	[Token(Token = "0x6000931")]
	public virtual int Run(InterpretedFrame frame) { }

}

