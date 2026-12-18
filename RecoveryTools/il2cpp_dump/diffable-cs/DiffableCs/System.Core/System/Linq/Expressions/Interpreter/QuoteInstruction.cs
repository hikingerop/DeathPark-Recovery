namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000240")]
internal sealed class QuoteInstruction : Instruction
{
	[Token(Token = "0x2000241")]
	private sealed class ExpressionQuoter : ExpressionVisitor
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400040F")]
		private readonly Dictionary<ParameterExpression, LocalVariable> _variables; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000410")]
		private readonly InterpretedFrame _frame; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000411")]
		private readonly Stack<HashSet`1<ParameterExpression>> _shadowedVars; //Field offset: 0x20

		[Address(RVA = "0x14147F4", Offset = "0x14147F4", Length = "0x94")]
		[Token(Token = "0x6000B00")]
		internal ExpressionQuoter(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame) { }

		[Address(RVA = "0x1414C80", Offset = "0x1414C80", Length = "0x110")]
		[Token(Token = "0x6000B05")]
		private IStrongBox GetBox(ParameterExpression variable) { }

		[Address(RVA = "0x1414888", Offset = "0x1414888", Length = "0x194")]
		[Token(Token = "0x6000B02")]
		protected private virtual Expression VisitBlock(BlockExpression node) { }

		[Address(RVA = "0x1414A1C", Offset = "0x1414A1C", Length = "0x198")]
		[Token(Token = "0x6000B03")]
		protected virtual CatchBlock VisitCatchBlock(CatchBlock node) { }

		[Address(RVA = "0xF62564", Offset = "0xF62564", Length = "0x1CC")]
		[Token(Token = "0x6000B01")]
		protected private virtual Expression VisitLambda(Expression<T> node) { }

		[Address(RVA = "0x1414BB4", Offset = "0x1414BB4", Length = "0xCC")]
		[Token(Token = "0x6000B04")]
		protected private virtual Expression VisitParameter(ParameterExpression node) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400040D")]
	private readonly Expression _operand; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400040E")]
	private readonly Dictionary<ParameterExpression, LocalVariable> _hoistedVariables; //Field offset: 0x18

	[Token(Token = "0x17000243")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x1414710", Offset = "0x1414710", Length = "0x40")]
		[Token(Token = "0x6000AFE")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000242")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x1414708", Offset = "0x1414708", Length = "0x8")]
		[Token(Token = "0x6000AFD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14146DC", Offset = "0x14146DC", Length = "0x2C")]
	[Token(Token = "0x6000AFC")]
	public QuoteInstruction(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables) { }

	[Address(RVA = "0x1414710", Offset = "0x1414710", Length = "0x40")]
	[Token(Token = "0x6000AFE")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x1414708", Offset = "0x1414708", Length = "0x8")]
	[Token(Token = "0x6000AFD")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x1414750", Offset = "0x1414750", Length = "0xA4")]
	[Token(Token = "0x6000AFF")]
	public virtual int Run(InterpretedFrame frame) { }

}

