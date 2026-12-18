namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000197")]
internal sealed class FieldByRefUpdater : ByRefUpdater
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035E")]
	private readonly Nullable<LocalDefinition> _object; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400035F")]
	private readonly FieldInfo _field; //Field offset: 0x30

	[Address(RVA = "0x1400EE8", Offset = "0x1400EE8", Length = "0x48")]
	[Token(Token = "0x60008C0")]
	public FieldByRefUpdater(Nullable<LocalDefinition> obj, FieldInfo field, int argumentIndex) { }

	[Address(RVA = "0x1401088", Offset = "0x1401088", Length = "0x154")]
	[Token(Token = "0x60008C2")]
	public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	[Address(RVA = "0x1400F30", Offset = "0x1400F30", Length = "0x158")]
	[Token(Token = "0x60008C1")]
	public virtual void Update(InterpretedFrame frame, object value) { }

}

