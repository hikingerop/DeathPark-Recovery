namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200021A")]
internal sealed class LoadCachedObjectInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003DF")]
	private readonly uint _index; //Field offset: 0x10

	[Token(Token = "0x17000223")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1410A48", Offset = "0x1410A48", Length = "0x40")]
		[Token(Token = "0x6000A88")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000222")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1410A40", Offset = "0x1410A40", Length = "0x8")]
		[Token(Token = "0x6000A87")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1410A18", Offset = "0x1410A18", Length = "0x28")]
	[Token(Token = "0x6000A86")]
	internal LoadCachedObjectInstruction(uint index) { }

	[Address(RVA = "0x1410A48", Offset = "0x1410A48", Length = "0x40")]
	[Token(Token = "0x6000A88")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1410A40", Offset = "0x1410A40", Length = "0x8")]
	[Token(Token = "0x6000A87")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1410A88", Offset = "0x1410A88", Length = "0x98")]
	[Token(Token = "0x6000A89")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x1410B20", Offset = "0x1410B20", Length = "0x138")]
	[Token(Token = "0x6000A8A")]
	public virtual string ToDebugString(int instructionIndex, object cookie, Func<Int32, Int32> labelIndexer, IReadOnlyList<Object> objects) { }

	[Address(RVA = "0x1410C58", Offset = "0x1410C58", Length = "0x7C")]
	[Token(Token = "0x6000A8B")]
	public virtual string ToString() { }

}

