namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000195")]
internal sealed class ParameterByRefUpdater : ByRefUpdater
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035B")]
	private readonly LocalVariable _parameter; //Field offset: 0x18

	[Address(RVA = "0x1400A40", Offset = "0x1400A40", Length = "0x30")]
	[Token(Token = "0x60008BB")]
	public ParameterByRefUpdater(LocalVariable parameter, int argumentIndex) { }

	[Address(RVA = "0x1400A70", Offset = "0x1400A70", Length = "0x1F4")]
	[Token(Token = "0x60008BC")]
	public virtual void Update(InterpretedFrame frame, object value) { }

}

