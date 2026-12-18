namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001B6")]
internal sealed class LocalVariables
{
	[Token(Token = "0x20001B7")]
	private sealed class VariableScope
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000381")]
		public readonly int Start; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000382")]
		public int Stop; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000383")]
		public readonly LocalVariable Variable; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000384")]
		public readonly VariableScope Parent; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000385")]
		public List<VariableScope> ChildScopes; //Field offset: 0x28

		[Address(RVA = "0x1406744", Offset = "0x1406744", Length = "0x44")]
		[Token(Token = "0x6000989")]
		public VariableScope(LocalVariable variable, int start, VariableScope parent) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400037D")]
	private readonly HybridReferenceDictionary<ParameterExpression, VariableScope> _variables; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400037E")]
	private Dictionary<ParameterExpression, LocalVariable> _closureVariables; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400037F")]
	private int _localCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000380")]
	private int _maxLocalCount; //Field offset: 0x24

	[Token(Token = "0x170001F7")]
	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
	{
		[Address(RVA = "0x14069CC", Offset = "0x14069CC", Length = "0x8")]
		[Token(Token = "0x6000986")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001F6")]
	public int LocalCount
	{
		[Address(RVA = "0x14068F8", Offset = "0x14068F8", Length = "0x8")]
		[Token(Token = "0x6000984")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1406AE4", Offset = "0x1406AE4", Length = "0x7C")]
	[Token(Token = "0x6000988")]
	public LocalVariables() { }

	[Address(RVA = "0x14069D4", Offset = "0x14069D4", Length = "0x110")]
	[Token(Token = "0x6000987")]
	internal LocalVariable AddClosureVariable(ParameterExpression variable) { }

	[Address(RVA = "0x1406788", Offset = "0x1406788", Length = "0x170")]
	[Token(Token = "0x6000983")]
	internal void Box(ParameterExpression variable, InstructionList instructions) { }

	[Address(RVA = "0x1406530", Offset = "0x1406530", Length = "0x214")]
	[Token(Token = "0x6000981")]
	public LocalDefinition DefineLocal(ParameterExpression variable, int start) { }

	[Address(RVA = "0x14069CC", Offset = "0x14069CC", Length = "0x8")]
	[Token(Token = "0x6000986")]
	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	[Address(RVA = "0x14068F8", Offset = "0x14068F8", Length = "0x8")]
	[Token(Token = "0x6000984")]
	public int get_LocalCount() { }

	[Address(RVA = "0x1406900", Offset = "0x1406900", Length = "0xCC")]
	[Token(Token = "0x6000985")]
	public bool TryGetLocalOrClosure(ParameterExpression var, out LocalVariable local) { }

	[Address(RVA = "0x1400E0C", Offset = "0x1400E0C", Length = "0xDC")]
	[Token(Token = "0x6000982")]
	public void UndefineLocal(LocalDefinition definition, int end) { }

}

