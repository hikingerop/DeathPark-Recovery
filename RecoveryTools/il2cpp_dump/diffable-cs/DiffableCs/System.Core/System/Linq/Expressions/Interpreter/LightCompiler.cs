namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000191")]
internal sealed class LightCompiler
{
	[CompilerGenerated]
	[Token(Token = "0x2000193")]
	private sealed class <>c
	{
		[Token(Token = "0x4000356")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000357")]
		public static Func<Expression, Boolean> <>9__56_1; //Field offset: 0x8
		[Token(Token = "0x4000358")]
		public static Func<SwitchCase, Boolean> <>9__56_0; //Field offset: 0x10
		[Token(Token = "0x4000359")]
		public static Action<LightCompiler, Expression> <>9__101_0; //Field offset: 0x18

		[Address(RVA = "0x1400820", Offset = "0x1400820", Length = "0x5C")]
		[Token(Token = "0x60008B3")]
		private static <>c() { }

		[Address(RVA = "0x140087C", Offset = "0x140087C", Length = "0x8")]
		[Token(Token = "0x60008B4")]
		public <>c() { }

		[Address(RVA = "0x14009F8", Offset = "0x14009F8", Length = "0x1C")]
		[Token(Token = "0x60008B7")]
		internal void <CompileNoLabelPush>b__101_0(LightCompiler this, Expression e) { }

		[Address(RVA = "0x1400884", Offset = "0x1400884", Length = "0xFC")]
		[Token(Token = "0x60008B5")]
		internal bool <CompileSwitchExpression>b__56_0(SwitchCase c) { }

		[Address(RVA = "0x1400980", Offset = "0x1400980", Length = "0x78")]
		[Token(Token = "0x60008B6")]
		internal bool <CompileSwitchExpression>b__56_1(Expression t) { }

	}

	[Token(Token = "0x2000192")]
	private sealed class QuoteVisitor : ExpressionVisitor
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000354")]
		private readonly Dictionary<ParameterExpression, Int32> _definedParameters; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000355")]
		public readonly HashSet<ParameterExpression> _hoistedParameters; //Field offset: 0x18

		[Address(RVA = "0x140075C", Offset = "0x140075C", Length = "0xC4")]
		[Token(Token = "0x60008B2")]
		public QuoteVisitor() { }

		[Address(RVA = "0x14002D8", Offset = "0x14002D8", Length = "0x354")]
		[Token(Token = "0x60008B1")]
		private void PopParameters(IEnumerable<ParameterExpression> parameters) { }

		[Address(RVA = "0x13FFF84", Offset = "0x13FFF84", Length = "0x354")]
		[Token(Token = "0x60008B0")]
		private void PushParameters(IEnumerable<ParameterExpression> parameters) { }

		[Address(RVA = "0x13FFF1C", Offset = "0x13FFF1C", Length = "0x68")]
		[Token(Token = "0x60008AD")]
		protected private virtual Expression VisitBlock(BlockExpression node) { }

		[Address(RVA = "0x140062C", Offset = "0x140062C", Length = "0x130")]
		[Token(Token = "0x60008AE")]
		protected virtual CatchBlock VisitCatchBlock(CatchBlock node) { }

		[Address(RVA = "0xF62278", Offset = "0xF62278", Length = "0x1A8")]
		[Token(Token = "0x60008AF")]
		protected private virtual Expression VisitLambda(Expression<T> node) { }

		[Address(RVA = "0x13FFE90", Offset = "0x13FFE90", Length = "0x8C")]
		[Token(Token = "0x60008AC")]
		protected private virtual Expression VisitParameter(ParameterExpression node) { }

	}

	[Token(Token = "0x4000353")]
	private static readonly LocalDefinition[] s_emptyLocals; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400034B")]
	private readonly InstructionList _instructions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400034C")]
	private readonly LocalVariables _locals; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400034D")]
	private readonly List<DebugInfo> _debugInfos; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400034E")]
	private readonly HybridReferenceDictionary<LabelTarget, LabelInfo> _treeLabels; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400034F")]
	private LabelScopeInfo _labelBlock; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000350")]
	private readonly Stack<ParameterExpression> _exceptionForRethrowStack; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000351")]
	private readonly LightCompiler _parent; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000352")]
	private readonly StackGuard _guard; //Field offset: 0x48

	[Token(Token = "0x170001CC")]
	public InstructionList Instructions
	{
		[Address(RVA = "0x13F3AEC", Offset = "0x13F3AEC", Length = "0x8")]
		[Token(Token = "0x6000851")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13FFDDC", Offset = "0x13FFDDC", Length = "0xB4")]
	[Token(Token = "0x60008AB")]
	private static LightCompiler() { }

	[Address(RVA = "0x13F38F8", Offset = "0x13F38F8", Length = "0x1D0")]
	[Token(Token = "0x600084F")]
	public LightCompiler() { }

	[Address(RVA = "0x13F3AC8", Offset = "0x13F3AC8", Length = "0x24")]
	[Token(Token = "0x6000850")]
	private LightCompiler(LightCompiler parent) { }

	[Address(RVA = "0x13FAF90", Offset = "0x13FAF90", Length = "0x54")]
	[Token(Token = "0x6000889")]
	private void CheckRethrow() { }

	[Address(RVA = "0x13F4C9C", Offset = "0x13F4C9C", Length = "0xC")]
	[Token(Token = "0x60008A7")]
	private void Compile(Expression expr, bool asVoid) { }

	[Address(RVA = "0x13F3CC4", Offset = "0x13F3CC4", Length = "0x48")]
	[Token(Token = "0x60008AA")]
	private void Compile(Expression expr) { }

	[Address(RVA = "0x13F705C", Offset = "0x13F705C", Length = "0xA68")]
	[Token(Token = "0x6000892")]
	private ByRefUpdater CompileAddress(Expression node, int index) { }

	[Address(RVA = "0x13F8600", Offset = "0x13F8600", Length = "0x88")]
	[Token(Token = "0x6000875")]
	private void CompileAndAlsoBinaryExpression(Expression expr) { }

	[Address(RVA = "0x13F65E0", Offset = "0x13F65E0", Length = "0x1F8")]
	[Token(Token = "0x600086E")]
	private void CompileArithmetic(ExpressionType nodeType, Expression left, Expression right) { }

	[Address(RVA = "0x13FC340", Offset = "0x13FC340", Length = "0x200")]
	[Token(Token = "0x600088F")]
	private ByRefUpdater CompileArrayIndexAddress(Expression array, Expression index, int argumentIndex) { }

	[Address(RVA = "0x13F57EC", Offset = "0x13F57EC", Length = "0x14C")]
	[Token(Token = "0x6000869")]
	private void CompileAssignBinaryExpression(Expression expr, bool asVoid) { }

	[Address(RVA = "0x13F4D44", Offset = "0x13F4D44", Length = "0x14C")]
	[Token(Token = "0x60008A8")]
	private void CompileAsVoid(Expression expr) { }

	[Address(RVA = "0x13F5938", Offset = "0x13F5938", Length = "0xCA8")]
	[Token(Token = "0x600086A")]
	private void CompileBinaryExpression(Expression expr) { }

	[Address(RVA = "0x13F4CA8", Offset = "0x13F4CA8", Length = "0x9C")]
	[Token(Token = "0x6000862")]
	private void CompileBlockEnd(LocalDefinition[] locals) { }

	[Address(RVA = "0x13F4718", Offset = "0x13F4718", Length = "0x140")]
	[Token(Token = "0x6000860")]
	private void CompileBlockExpression(Expression expr, bool asVoid) { }

	[Address(RVA = "0x13F4858", Offset = "0x13F4858", Length = "0x444")]
	[Token(Token = "0x6000861")]
	private LocalDefinition[] CompileBlockStart(BlockExpression node) { }

	[Address(RVA = "0x13FDC38", Offset = "0x13FDC38", Length = "0x5AC")]
	[Token(Token = "0x600089B")]
	private void CompileCoalesceBinaryExpression(Expression expr) { }

	[Address(RVA = "0x13F68B8", Offset = "0x13F68B8", Length = "0x194")]
	[Token(Token = "0x600086D")]
	private void CompileComparison(BinaryExpression node) { }

	[Address(RVA = "0x13F9198", Offset = "0x13F9198", Length = "0x234")]
	[Token(Token = "0x600087B")]
	private void CompileConditionalExpression(Expression expr, bool asVoid) { }

	[Address(RVA = "0x13F407C", Offset = "0x13F407C", Length = "0xA4")]
	[Token(Token = "0x6000854")]
	private void CompileConstantExpression(Expression expr) { }

	[Address(RVA = "0x13F7AC4", Offset = "0x13F7AC4", Length = "0x538")]
	[Token(Token = "0x6000870")]
	private void CompileConvertToType(Type typeFrom, Type typeTo, bool isChecked, bool isLiftedToNull) { }

	[Address(RVA = "0x13F6A4C", Offset = "0x13F6A4C", Length = "0x610")]
	[Token(Token = "0x600086F")]
	private void CompileConvertUnaryExpression(Expression expr) { }

	[Address(RVA = "0x13FD598", Offset = "0x13FD598", Length = "0x148")]
	[Token(Token = "0x6000898")]
	private void CompileDebugInfoExpression(Expression expr) { }

	[Address(RVA = "0x13F4154", Offset = "0x13F4154", Length = "0xF4")]
	[Token(Token = "0x6000856")]
	private void CompileDefaultExpression(Type type) { }

	[Address(RVA = "0x13F4120", Offset = "0x13F4120", Length = "0x34")]
	[Token(Token = "0x6000855")]
	private void CompileDefaultExpression(Expression expr) { }

	[Address(RVA = "0x13F67D8", Offset = "0x13F67D8", Length = "0x70")]
	[Token(Token = "0x600086B")]
	private void CompileEqual(Expression left, Expression right, bool liftedToNull) { }

	[Address(RVA = "0x13F4560", Offset = "0x13F4560", Length = "0x58")]
	[Token(Token = "0x600085D")]
	private void CompileGetBoxedVariable(ParameterExpression variable) { }

	[Address(RVA = "0x13F43BC", Offset = "0x13F43BC", Length = "0x40")]
	[Token(Token = "0x6000859")]
	private void CompileGetVariable(ParameterExpression variable) { }

	[Address(RVA = "0x13FA768", Offset = "0x13FA768", Length = "0x1B0")]
	[Token(Token = "0x6000881")]
	private void CompileGotoExpression(Expression expr) { }

	[Address(RVA = "0x13F5054", Offset = "0x13F5054", Length = "0x29C")]
	[Token(Token = "0x6000865")]
	private void CompileIndexAssignment(BinaryExpression node, bool asVoid) { }

	[Address(RVA = "0x13F4E90", Offset = "0x13F4E90", Length = "0xCC")]
	[Token(Token = "0x6000863")]
	private void CompileIndexExpression(Expression expr) { }

	[Address(RVA = "0xF2DB8C", Offset = "0xF2DB8C", Length = "0x6F4")]
	[Token(Token = "0x600087E")]
	private void CompileIntSwitchExpression(SwitchExpression node) { }

	[Address(RVA = "0x13FE1E4", Offset = "0x13FE1E4", Length = "0x268")]
	[Token(Token = "0x600089C")]
	private void CompileInvocationExpression(Expression expr) { }

	[Address(RVA = "0x13FA5E8", Offset = "0x13FA5E8", Length = "0x180")]
	[Token(Token = "0x6000880")]
	private void CompileLabelExpression(Expression expr) { }

	[Address(RVA = "0x13FD9B8", Offset = "0x13FD9B8", Length = "0x280")]
	[Token(Token = "0x600089A")]
	private void CompileLambdaExpression(Expression expr) { }

	[Address(RVA = "0x13F89C8", Offset = "0x13F89C8", Length = "0x6E8")]
	[Token(Token = "0x6000879")]
	private void CompileLiftedLogicalBinaryExpression(BinaryExpression node, bool andAlso) { }

	[Address(RVA = "0x13FE4C8", Offset = "0x13FE4C8", Length = "0x390")]
	[Token(Token = "0x600089E")]
	private void CompileListInit(ReadOnlyCollection<ElementInit> initializers) { }

	[Address(RVA = "0x13FE44C", Offset = "0x13FE44C", Length = "0x7C")]
	[Token(Token = "0x600089D")]
	private void CompileListInitExpression(Expression expr) { }

	[Address(RVA = "0x13F8688", Offset = "0x13F8688", Length = "0x154")]
	[Token(Token = "0x6000877")]
	private void CompileLogicalBinaryExpression(BinaryExpression b, bool andAlso) { }

	[Address(RVA = "0x13F93CC", Offset = "0x13F93CC", Length = "0x19C")]
	[Token(Token = "0x600087C")]
	private void CompileLoopExpression(Expression expr) { }

	[Address(RVA = "0x13FCEB8", Offset = "0x13FCEB8", Length = "0x388")]
	[Token(Token = "0x6000896")]
	private void CompileMember(Expression from, MemberInfo member, bool forBinding) { }

	[Address(RVA = "0x13F52F0", Offset = "0x13F52F0", Length = "0xC8")]
	[Token(Token = "0x6000866")]
	private void CompileMemberAssignment(BinaryExpression node, bool asVoid) { }

	[Address(RVA = "0x13F53B8", Offset = "0x13F53B8", Length = "0x388")]
	[Token(Token = "0x6000867")]
	private void CompileMemberAssignment(bool asVoid, MemberInfo refMember, Expression value, bool forBinding) { }

	[Address(RVA = "0x13FCE18", Offset = "0x13FCE18", Length = "0xA0")]
	[Token(Token = "0x6000895")]
	private void CompileMemberExpression(Expression expr) { }

	[Address(RVA = "0x13FE8D4", Offset = "0x13FE8D4", Length = "0x4C8")]
	[Token(Token = "0x60008A0")]
	private void CompileMemberInit(ReadOnlyCollection<MemberBinding> bindings) { }

	[Address(RVA = "0x13FE858", Offset = "0x13FE858", Length = "0x7C")]
	[Token(Token = "0x600089F")]
	private void CompileMemberInitExpression(Expression expr) { }

	[Address(RVA = "0x13FBDF4", Offset = "0x13FBDF4", Length = "0x54C")]
	[Token(Token = "0x600088E")]
	private void CompileMethodCallExpression(Expression object, MethodInfo method, IArgumentProvider arguments) { }

	[Address(RVA = "0x13FBD58", Offset = "0x13FBD58", Length = "0x9C")]
	[Token(Token = "0x600088D")]
	private void CompileMethodCallExpression(Expression expr) { }

	[Address(RVA = "0x13F8864", Offset = "0x13F8864", Length = "0x164")]
	[Token(Token = "0x6000878")]
	private void CompileMethodLogicalBinaryExpression(BinaryExpression expr, bool andAlso) { }

	[Address(RVA = "0x13FC6C4", Offset = "0x13FC6C4", Length = "0x3F4")]
	[Token(Token = "0x6000893")]
	private ByRefUpdater CompileMultiDimArrayAccess(Expression array, IArgumentProvider arguments, int index) { }

	[Address(RVA = "0x13FD240", Offset = "0x13FD240", Length = "0x358")]
	[Token(Token = "0x6000897")]
	private void CompileNewArrayExpression(Expression expr) { }

	[Address(RVA = "0x13FCAB8", Offset = "0x13FCAB8", Length = "0x360")]
	[Token(Token = "0x6000894")]
	private void CompileNewExpression(Expression expr) { }

	[Address(RVA = "0x13FF744", Offset = "0x13FF744", Length = "0x698")]
	[Token(Token = "0x60008A9")]
	private void CompileNoLabelPush(Expression expr) { }

	[Address(RVA = "0x13F6848", Offset = "0x13F6848", Length = "0x70")]
	[Token(Token = "0x600086C")]
	private void CompileNotEqual(Expression left, Expression right, bool liftedToNull) { }

	[Address(RVA = "0x13F7FFC", Offset = "0x13F7FFC", Length = "0x58")]
	[Token(Token = "0x6000871")]
	private void CompileNotExpression(UnaryExpression node) { }

	[Address(RVA = "0x13F87DC", Offset = "0x13F87DC", Length = "0x88")]
	[Token(Token = "0x6000876")]
	private void CompileOrElseBinaryExpression(Expression expr) { }

	[Address(RVA = "0x13F4694", Offset = "0x13F4694", Length = "0x84")]
	[Token(Token = "0x600085F")]
	private void CompileParameterExpression(Expression expr) { }

	[Address(RVA = "0x13FEF24", Offset = "0x13FEF24", Length = "0x338")]
	[Token(Token = "0x60008A2")]
	private void CompileQuoteUnaryExpression(Expression expr) { }

	[Address(RVA = "0x13FD6E0", Offset = "0x13FD6E0", Length = "0x2D8")]
	[Token(Token = "0x6000899")]
	private void CompileRuntimeVariablesExpression(Expression expr) { }

	[Address(RVA = "0x13F45B8", Offset = "0x13F45B8", Length = "0xDC")]
	[Token(Token = "0x600085E")]
	private void CompileSetVariable(ParameterExpression variable, bool isVoid) { }

	[Address(RVA = "0x13F9FA8", Offset = "0x13F9FA8", Length = "0x640")]
	[Token(Token = "0x600087F")]
	private void CompileStringSwitchExpression(SwitchExpression node) { }

	[Address(RVA = "0x13F9678", Offset = "0x13F9678", Length = "0x930")]
	[Token(Token = "0x600087D")]
	private void CompileSwitchExpression(Expression expr) { }

	[Address(RVA = "0x13FAFE4", Offset = "0x13FAFE4", Length = "0x108")]
	[Token(Token = "0x600088A")]
	private void CompileThrowUnaryExpression(Expression expr, bool asVoid) { }

	[Address(RVA = "0x13F3AF4", Offset = "0x13F3AF4", Length = "0x1D0")]
	[Token(Token = "0x6000852")]
	public LightDelegateCreator CompileTop(LambdaExpression node) { }

	[Address(RVA = "0x13FB0EC", Offset = "0x13FB0EC", Length = "0xA58")]
	[Token(Token = "0x600088B")]
	private void CompileTryExpression(Expression expr) { }

	[Address(RVA = "0x13FBB44", Offset = "0x13FBB44", Length = "0x214")]
	[Token(Token = "0x600088C")]
	private void CompileTryFaultExpression(TryExpression expr) { }

	[Address(RVA = "0x13F8410", Offset = "0x13F8410", Length = "0x4C")]
	[Token(Token = "0x60008A5")]
	private void CompileTypeAsExpression(UnaryExpression node) { }

	[Address(RVA = "0x13FF380", Offset = "0x13FF380", Length = "0x1B0")]
	[Token(Token = "0x60008A4")]
	private void CompileTypeEqualExpression(Expression expr) { }

	[Address(RVA = "0x13FF530", Offset = "0x13FF530", Length = "0x214")]
	[Token(Token = "0x60008A6")]
	private void CompileTypeIsExpression(Expression expr) { }

	[Address(RVA = "0x13F8054", Offset = "0x13F8054", Length = "0x2D8")]
	[Token(Token = "0x6000872")]
	private void CompileUnaryExpression(Expression expr) { }

	[Address(RVA = "0x13FF25C", Offset = "0x13FF25C", Length = "0x124")]
	[Token(Token = "0x60008A3")]
	private void CompileUnboxUnaryExpression(Expression expr) { }

	[Address(RVA = "0x13F90B0", Offset = "0x13F90B0", Length = "0xE8")]
	[Token(Token = "0x600087A")]
	private void CompileUnliftedLogicalBinaryExpression(BinaryExpression expr, bool andAlso) { }

	[Address(RVA = "0x13F5740", Offset = "0x13F5740", Length = "0xAC")]
	[Token(Token = "0x6000868")]
	private void CompileVariableAssignment(BinaryExpression node, bool asVoid) { }

	[Address(RVA = "0x13FAE54", Offset = "0x13FAE54", Length = "0x13C")]
	[Token(Token = "0x6000888")]
	private void DefineBlockLabels(Expression node) { }

	[Address(RVA = "0x13F95D8", Offset = "0x13F95D8", Length = "0x84")]
	[Token(Token = "0x6000886")]
	private LabelInfo DefineLabel(LabelTarget node) { }

	[Address(RVA = "0x13F447C", Offset = "0x13F447C", Length = "0x88")]
	[Token(Token = "0x600085A")]
	private void EmitCopyValueType(Type valueType) { }

	[Address(RVA = "0x13F4F64", Offset = "0x13F4F64", Length = "0xF0")]
	[Token(Token = "0x6000864")]
	private void EmitIndexGet(IndexExpression index) { }

	[Address(RVA = "0x13F4F5C", Offset = "0x13F4F5C", Length = "0x8")]
	[Token(Token = "0x6000890")]
	private void EmitThisForMethodCall(Expression node) { }

	[Address(RVA = "0x13F845C", Offset = "0x13F845C", Length = "0x1A4")]
	[Token(Token = "0x6000874")]
	private void EmitUnaryBoolCheck(UnaryExpression node) { }

	[Address(RVA = "0x13F832C", Offset = "0x13F832C", Length = "0xE4")]
	[Token(Token = "0x6000873")]
	private void EmitUnaryMethodCall(UnaryExpression node) { }

	[Address(RVA = "0x13F4248", Offset = "0x13F4248", Length = "0x120")]
	[Token(Token = "0x6000857")]
	private LocalVariable EnsureAvailableForClosure(ParameterExpression expr) { }

	[Address(RVA = "0x13FA94C", Offset = "0x13FA94C", Length = "0xD0")]
	[Token(Token = "0x6000884")]
	private LabelInfo EnsureLabel(LabelTarget node) { }

	[Address(RVA = "0x13F3AEC", Offset = "0x13F3AEC", Length = "0x8")]
	[Token(Token = "0x6000851")]
	public InstructionList get_Instructions() { }

	[Address(RVA = "0x13FED9C", Offset = "0x13FED9C", Length = "0x188")]
	[Token(Token = "0x60008A1")]
	private static Type GetMemberType(MemberInfo member) { }

	[Address(RVA = "0x13F43FC", Offset = "0x13F43FC", Length = "0x80")]
	[Token(Token = "0x600085B")]
	private void LoadLocalNoValueTypeCopy(ParameterExpression variable) { }

	[Address(RVA = "0x13F3D0C", Offset = "0x13F3D0C", Length = "0x370")]
	[Token(Token = "0x6000853")]
	private Interpreter MakeInterpreter(string lambdaName) { }

	[Address(RVA = "0x13F4504", Offset = "0x13F4504", Length = "0x5C")]
	[Token(Token = "0x600085C")]
	private bool MaybeMutableValueType(Type type) { }

	[Address(RVA = "0x13F965C", Offset = "0x13F965C", Length = "0x1C")]
	[Token(Token = "0x6000883")]
	private void PopLabelBlock(LabelScopeKind kind) { }

	[Address(RVA = "0x13F9568", Offset = "0x13F9568", Length = "0x70")]
	[Token(Token = "0x6000882")]
	private void PushLabelBlock(LabelScopeKind type) { }

	[Address(RVA = "0x13FA918", Offset = "0x13FA918", Length = "0x34")]
	[Token(Token = "0x6000885")]
	private LabelInfo ReferenceLabel(LabelTarget node) { }

	[Address(RVA = "0x13F4368", Offset = "0x13F4368", Length = "0x54")]
	[Token(Token = "0x6000858")]
	private LocalVariable ResolveLocal(ParameterExpression variable) { }

	[Address(RVA = "0x13FC540", Offset = "0x13FC540", Length = "0x184")]
	[Token(Token = "0x6000891")]
	private static bool ShouldWritebackNode(Expression node) { }

	[Address(RVA = "0x13FAA1C", Offset = "0x13FAA1C", Length = "0x438")]
	[Token(Token = "0x6000887")]
	private bool TryPushLabelBlock(Expression node) { }

}

