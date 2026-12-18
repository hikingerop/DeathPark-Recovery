namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(TryExpressionProxy))]
[Token(Token = "0x20000C0")]
public sealed class TryExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001CB")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001CC")]
	private readonly Expression <Body>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001CD")]
	private readonly ReadOnlyCollection<CatchBlock> <Handlers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001CE")]
	private readonly Expression <Finally>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001CF")]
	private readonly Expression <Fault>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000124")]
	public Expression Body
	{
		[Address(RVA = "0x13D9358", Offset = "0x13D9358", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600053D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000127")]
	public Expression Fault
	{
		[Address(RVA = "0x13D9370", Offset = "0x13D9370", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000540")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000126")]
	public Expression Finally
	{
		[Address(RVA = "0x13D9368", Offset = "0x13D9368", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600053F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000125")]
	public ReadOnlyCollection<CatchBlock> Handlers
	{
		[Address(RVA = "0x13D9360", Offset = "0x13D9360", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600053E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000123")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D9350", Offset = "0x13D9350", Length = "0x8")]
		[Token(Token = "0x600053C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000122")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D9348", Offset = "0x13D9348", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600053B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D92B4", Offset = "0x13D92B4", Length = "0x94")]
	[Token(Token = "0x600053A")]
	internal TryExpression(Type type, Expression body, Expression finally, Expression fault, ReadOnlyCollection<CatchBlock> handlers) { }

	[Address(RVA = "0x13D9378", Offset = "0x13D9378", Length = "0x28")]
	[Token(Token = "0x6000541")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D9358", Offset = "0x13D9358", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600053D")]
	public Expression get_Body() { }

	[Address(RVA = "0x13D9370", Offset = "0x13D9370", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000540")]
	public Expression get_Fault() { }

	[Address(RVA = "0x13D9368", Offset = "0x13D9368", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600053F")]
	public Expression get_Finally() { }

	[Address(RVA = "0x13D9360", Offset = "0x13D9360", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600053E")]
	public ReadOnlyCollection<CatchBlock> get_Handlers() { }

	[Address(RVA = "0x13D9350", Offset = "0x13D9350", Length = "0x8")]
	[Token(Token = "0x600053C")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D9348", Offset = "0x13D9348", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600053B")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D5124", Offset = "0x13D5124", Length = "0xFC")]
	[Token(Token = "0x6000542")]
	public TryExpression Update(Expression body, IEnumerable<CatchBlock> handlers, Expression finally, Expression fault) { }

}

