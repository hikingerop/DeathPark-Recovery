namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200015B")]
internal abstract class Instruction
{

	[Token(Token = "0x170001AC")]
	public override int ConsumedContinuations
	{
		[Address(RVA = "0x13E94BC", Offset = "0x13E94BC", Length = "0x8")]
		[Token(Token = "0x600072C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AA")]
	public override int ConsumedStack
	{
		[Address(RVA = "0x13E94AC", Offset = "0x13E94AC", Length = "0x8")]
		[Token(Token = "0x600072A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AF")]
	public int ContinuationsBalance
	{
		[Address(RVA = "0x13E9508", Offset = "0x13E9508", Length = "0x3C")]
		[Token(Token = "0x600072F")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001B0")]
	public abstract string InstructionName
	{
		[Token(Token = "0x6000731")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170001AD")]
	public override int ProducedContinuations
	{
		[Address(RVA = "0x13E94C4", Offset = "0x13E94C4", Length = "0x8")]
		[Token(Token = "0x600072D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AB")]
	public override int ProducedStack
	{
		[Address(RVA = "0x13E94B4", Offset = "0x13E94B4", Length = "0x8")]
		[Token(Token = "0x600072B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AE")]
	public int StackBalance
	{
		[Address(RVA = "0x13E94CC", Offset = "0x13E94CC", Length = "0x3C")]
		[Token(Token = "0x600072E")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x13E5E94", Offset = "0x13E5E94", Length = "0x8")]
	[Token(Token = "0x6000735")]
	protected Instruction() { }

	[Address(RVA = "0x13E94BC", Offset = "0x13E94BC", Length = "0x8")]
	[Token(Token = "0x600072C")]
	public override int get_ConsumedContinuations() { }

	[Address(RVA = "0x13E94AC", Offset = "0x13E94AC", Length = "0x8")]
	[Token(Token = "0x600072A")]
	public override int get_ConsumedStack() { }

	[Address(RVA = "0x13E9508", Offset = "0x13E9508", Length = "0x3C")]
	[Token(Token = "0x600072F")]
	public int get_ContinuationsBalance() { }

	[Token(Token = "0x6000731")]
	public abstract string get_InstructionName() { }

	[Address(RVA = "0x13E94C4", Offset = "0x13E94C4", Length = "0x8")]
	[Token(Token = "0x600072D")]
	public override int get_ProducedContinuations() { }

	[Address(RVA = "0x13E94B4", Offset = "0x13E94B4", Length = "0x8")]
	[Token(Token = "0x600072B")]
	public override int get_ProducedStack() { }

	[Address(RVA = "0x13E94CC", Offset = "0x13E94CC", Length = "0x3C")]
	[Token(Token = "0x600072E")]
	public int get_StackBalance() { }

	[Address(RVA = "0x13E60C4", Offset = "0x13E60C4", Length = "0x10")]
	[Token(Token = "0x6000734")]
	protected static void NullCheck(object o) { }

	[Token(Token = "0x6000730")]
	public abstract int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x13E959C", Offset = "0x13E959C", Length = "0xC")]
	[Token(Token = "0x6000733")]
	public override string ToDebugString(int instructionIndex, object cookie, Func<Int32, Int32> labelIndexer, IReadOnlyList<Object> objects) { }

	[Address(RVA = "0x13E9544", Offset = "0x13E9544", Length = "0x58")]
	[Token(Token = "0x6000732")]
	public virtual string ToString() { }

}

