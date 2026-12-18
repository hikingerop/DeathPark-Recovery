namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000199")]
internal sealed class IndexMethodByRefUpdater : ByRefUpdater
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000362")]
	private readonly MethodInfo _indexer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000363")]
	private readonly Nullable<LocalDefinition> _obj; //Field offset: 0x20
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000364")]
	private readonly LocalDefinition[] _args; //Field offset: 0x38

	[Address(RVA = "0x140158C", Offset = "0x140158C", Length = "0x50")]
	[Token(Token = "0x60008C6")]
	public IndexMethodByRefUpdater(Nullable<LocalDefinition> obj, LocalDefinition[] args, MethodInfo indexer, int argumentIndex) { }

	[Address(RVA = "0x14018F4", Offset = "0x14018F4", Length = "0x1B4")]
	[Token(Token = "0x60008C8")]
	public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	[Address(RVA = "0x14015DC", Offset = "0x14015DC", Length = "0x318")]
	[Token(Token = "0x60008C7")]
	public virtual void Update(InterpretedFrame frame, object value) { }

}

