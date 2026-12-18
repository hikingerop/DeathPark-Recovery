namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000196")]
internal sealed class ArrayByRefUpdater : ByRefUpdater
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035C")]
	private readonly LocalDefinition _array; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400035D")]
	private readonly LocalDefinition _index; //Field offset: 0x28

	[Address(RVA = "0x1400C7C", Offset = "0x1400C7C", Length = "0x50")]
	[Token(Token = "0x60008BD")]
	public ArrayByRefUpdater(LocalDefinition array, LocalDefinition index, int argumentIndex) { }

	[Address(RVA = "0x1400D94", Offset = "0x1400D94", Length = "0x78")]
	[Token(Token = "0x60008BF")]
	public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	[Address(RVA = "0x1400CCC", Offset = "0x1400CCC", Length = "0xC8")]
	[Token(Token = "0x60008BE")]
	public virtual void Update(InterpretedFrame frame, object value) { }

}

