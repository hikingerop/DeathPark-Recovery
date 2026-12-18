namespace System.Linq.Expressions.Interpreter;

[DebuggerTypeProxy(typeof(DebugView))]
[Token(Token = "0x200015E")]
internal sealed class InstructionList
{
	[Token(Token = "0x200015F")]
	public sealed class DebugView
	{
		[DebuggerDisplay("{GetValue(),nq}", Name = "{GetName(),nq}", Type = "{GetDisplayType(), nq}")]
		[IsReadOnly]
		[Token(Token = "0x2000160")]
		public struct InstructionView
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40002CA")]
			private readonly int _index; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40002CB")]
			private readonly int _stackDepth; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002CC")]
			private readonly int _continuationsDepth; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40002CD")]
			private readonly string _name; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40002CE")]
			private readonly Instruction _instruction; //Field offset: 0x18

			[Address(RVA = "0x13EF6DC", Offset = "0x13EF6DC", Length = "0x10")]
			[Token(Token = "0x60007AE")]
			public InstructionView(Instruction instruction, string name, int index, int stackDepth, int continuationsDepth) { }

			[Address(RVA = "0x13EF6EC", Offset = "0x13EF6EC", Length = "0x8")]
			[Token(Token = "0x60007AD")]
			internal string GetValue() { }

		}


		[Address(RVA = "0x13E9704", Offset = "0x13E9704", Length = "0x678")]
		[Token(Token = "0x60007AC")]
		internal static InstructionView[] GetInstructionViews(IReadOnlyList<Instruction> instructions, IReadOnlyList<Object> objects, Func<Int32, Int32> labelIndexer, IReadOnlyList<KeyValuePair`2<Int32, Object>> debugCookies) { }

	}

	[Token(Token = "0x40002BA")]
	private static Instruction s_null; //Field offset: 0x0
	[Token(Token = "0x40002BB")]
	private static Instruction s_true; //Field offset: 0x8
	[Token(Token = "0x40002BC")]
	private static Instruction s_false; //Field offset: 0x10
	[Token(Token = "0x40002BD")]
	private static Instruction[] s_Ints; //Field offset: 0x18
	[Token(Token = "0x40002BE")]
	private static Instruction[] s_loadObjectCached; //Field offset: 0x20
	[Token(Token = "0x40002BF")]
	private static Instruction[] s_loadLocal; //Field offset: 0x28
	[Token(Token = "0x40002C0")]
	private static Instruction[] s_loadLocalBoxed; //Field offset: 0x30
	[Token(Token = "0x40002C1")]
	private static Instruction[] s_loadLocalFromClosure; //Field offset: 0x38
	[Token(Token = "0x40002C2")]
	private static Instruction[] s_loadLocalFromClosureBoxed; //Field offset: 0x40
	[Token(Token = "0x40002C3")]
	private static Instruction[] s_assignLocal; //Field offset: 0x48
	[Token(Token = "0x40002C4")]
	private static Instruction[] s_storeLocal; //Field offset: 0x50
	[Token(Token = "0x40002C5")]
	private static Instruction[] s_assignLocalBoxed; //Field offset: 0x58
	[Token(Token = "0x40002C6")]
	private static Instruction[] s_storeLocalBoxed; //Field offset: 0x60
	[Token(Token = "0x40002C7")]
	private static Instruction[] s_assignLocalToClosure; //Field offset: 0x68
	[Token(Token = "0x40002C8")]
	private static readonly Dictionary<FieldInfo, Instruction> s_loadFields; //Field offset: 0x70
	[Token(Token = "0x40002C9")]
	private static readonly RuntimeLabel[] s_emptyRuntimeLabels; //Field offset: 0x78
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B1")]
	private readonly List<Instruction> _instructions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002B2")]
	private List<Object> _objects; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002B3")]
	private int _currentStackDepth; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002B4")]
	private int _maxStackDepth; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002B5")]
	private int _currentContinuationsDepth; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40002B6")]
	private int _maxContinuationDepth; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002B7")]
	private int _runtimeLabelCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002B8")]
	private List<BranchLabel> _labels; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002B9")]
	private List<KeyValuePair`2<Int32, Object>> _debugCookies; //Field offset: 0x40

	[Token(Token = "0x170001B1")]
	public int Count
	{
		[Address(RVA = "0x13E9FD0", Offset = "0x13E9FD0", Length = "0x48")]
		[Token(Token = "0x600073D")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170001B3")]
	public int CurrentContinuationsDepth
	{
		[Address(RVA = "0x13EA020", Offset = "0x13EA020", Length = "0x8")]
		[Token(Token = "0x600073F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B2")]
	public int CurrentStackDepth
	{
		[Address(RVA = "0x13EA018", Offset = "0x13EA018", Length = "0x8")]
		[Token(Token = "0x600073E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13EF5D4", Offset = "0x13EF5D4", Length = "0x108")]
	[Token(Token = "0x60007AB")]
	private static InstructionList() { }

	[Address(RVA = "0x13EF558", Offset = "0x13EF558", Length = "0x7C")]
	[Token(Token = "0x60007AA")]
	public InstructionList() { }

	[Address(RVA = "0x13EB830", Offset = "0x13EB830", Length = "0x1CC")]
	[Token(Token = "0x6000750")]
	internal static Instruction AssignLocalBoxed(int index) { }

	[Address(RVA = "0x13EA15C", Offset = "0x13EA15C", Length = "0x2C8")]
	[Token(Token = "0x600078B")]
	private RuntimeLabel[] BuildRuntimeLabels() { }

	[Address(RVA = "0x13E9DB0", Offset = "0x13E9DB0", Length = "0x64")]
	[Token(Token = "0x600073A")]
	public void Emit(Instruction instruction) { }

	[Address(RVA = "0x13EC38C", Offset = "0x13EC38C", Length = "0x38")]
	[Token(Token = "0x6000761")]
	public void EmitAdd(Type type, bool checked) { }

	[Address(RVA = "0x13EC4A0", Offset = "0x13EC4A0", Length = "0x24")]
	[Token(Token = "0x6000767")]
	public void EmitAnd(Type type) { }

	[Address(RVA = "0x13EE2EC", Offset = "0x13EE2EC", Length = "0x60")]
	[Token(Token = "0x600077D")]
	public void EmitArrayLength() { }

	[Address(RVA = "0x13EB40C", Offset = "0x13EB40C", Length = "0x1DC")]
	[Token(Token = "0x600074D")]
	public void EmitAssignLocal(int index) { }

	[Address(RVA = "0x13EB7C4", Offset = "0x13EB7C4", Length = "0x6C")]
	[Token(Token = "0x600074F")]
	public void EmitAssignLocalBoxed(int index) { }

	[Address(RVA = "0x13EBC34", Offset = "0x13EBC34", Length = "0x1DC")]
	[Token(Token = "0x6000753")]
	public void EmitAssignLocalToClosure(int index) { }

	[Address(RVA = "0x13EECFC", Offset = "0x13EECFC", Length = "0x84")]
	[Token(Token = "0x6000794")]
	public void EmitBranch(BranchLabel label, bool hasResult, bool hasValue) { }

	[Address(RVA = "0x13EEC90", Offset = "0x13EEC90", Length = "0x6C")]
	[Token(Token = "0x6000793")]
	public void EmitBranch(BranchLabel label) { }

	[Address(RVA = "0x13EEC50", Offset = "0x13EEC50", Length = "0x40")]
	[Token(Token = "0x6000792")]
	private void EmitBranch(OffsetInstruction instruction, BranchLabel label) { }

	[Address(RVA = "0x13EEE58", Offset = "0x13EEE58", Length = "0x6C")]
	[Token(Token = "0x6000797")]
	public void EmitBranchFalse(BranchLabel elseLabel) { }

	[Address(RVA = "0x13EEDEC", Offset = "0x13EEDEC", Length = "0x6C")]
	[Token(Token = "0x6000796")]
	public void EmitBranchTrue(BranchLabel elseLabel) { }

	[Address(RVA = "0x13EE844", Offset = "0x13EE844", Length = "0xB0")]
	[Token(Token = "0x6000789")]
	public void EmitByRefCall(MethodInfo method, ParameterInfo[] parameters, ByRefUpdater[] byrefArgs) { }

	[Address(RVA = "0x13EE19C", Offset = "0x13EE19C", Length = "0x84")]
	[Token(Token = "0x600077A")]
	public void EmitByRefNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters, ByRefUpdater[] updaters) { }

	[Address(RVA = "0x13EE81C", Offset = "0x13EE81C", Length = "0x28")]
	[Token(Token = "0x6000788")]
	public void EmitCall(MethodInfo method, ParameterInfo[] parameters) { }

	[Address(RVA = "0x13EE79C", Offset = "0x13EE79C", Length = "0x80")]
	[Token(Token = "0x6000787")]
	public void EmitCall(MethodInfo method) { }

	[Address(RVA = "0x13EDF94", Offset = "0x13EDF94", Length = "0x24")]
	[Token(Token = "0x6000774")]
	public void EmitCast(Type toType) { }

	[Address(RVA = "0x13EE024", Offset = "0x13EE024", Length = "0x6C")]
	[Token(Token = "0x6000776")]
	public void EmitCastReferenceToEnum(Type toType) { }

	[Address(RVA = "0x13EDFB8", Offset = "0x13EDFB8", Length = "0x6C")]
	[Token(Token = "0x6000775")]
	public void EmitCastToEnum(Type toType) { }

	[Address(RVA = "0x13EED80", Offset = "0x13EED80", Length = "0x6C")]
	[Token(Token = "0x6000795")]
	public void EmitCoalescingBranch(BranchLabel leftNotNull) { }

	[Address(RVA = "0x13EDF20", Offset = "0x13EDF20", Length = "0x74")]
	[Token(Token = "0x6000773")]
	public void EmitConvertToUnderlying(TypeCode to, bool isLiftedToNull) { }

	[Address(RVA = "0x13EE220", Offset = "0x13EE220", Length = "0x6C")]
	[Token(Token = "0x600077B")]
	internal void EmitCreateDelegate(LightDelegateCreator creator) { }

	[Address(RVA = "0x13EE3B4", Offset = "0x13EE3B4", Length = "0x24")]
	[Token(Token = "0x6000781")]
	public void EmitDecrement(Type type) { }

	[Address(RVA = "0x13EE0B4", Offset = "0x13EE0B4", Length = "0x6C")]
	[Token(Token = "0x6000778")]
	public void EmitDefaultValue(Type type) { }

	[Address(RVA = "0x13EC434", Offset = "0x13EC434", Length = "0x24")]
	[Token(Token = "0x6000764")]
	public void EmitDiv(Type type) { }

	[Address(RVA = "0x13EAA58", Offset = "0x13EAA58", Length = "0x60")]
	[Token(Token = "0x6000745")]
	public void EmitDup() { }

	[Address(RVA = "0x13EF2D8", Offset = "0x13EF2D8", Length = "0x60")]
	[Token(Token = "0x60007A3")]
	public void EmitEnterExceptionFilter() { }

	[Address(RVA = "0x13EF398", Offset = "0x13EF398", Length = "0x60")]
	[Token(Token = "0x60007A5")]
	public void EmitEnterExceptionHandlerNonVoid() { }

	[Address(RVA = "0x13EF3F8", Offset = "0x13EF3F8", Length = "0x60")]
	[Token(Token = "0x60007A6")]
	public void EmitEnterExceptionHandlerVoid() { }

	[Address(RVA = "0x13EF1F4", Offset = "0x13EF1F4", Length = "0x84")]
	[Token(Token = "0x60007A1")]
	public void EmitEnterFault(BranchLabel faultStartLabel) { }

	[Address(RVA = "0x13EF110", Offset = "0x13EF110", Length = "0x84")]
	[Token(Token = "0x600079F")]
	public void EmitEnterFinally(BranchLabel finallyStartLabel) { }

	[Address(RVA = "0x13EF068", Offset = "0x13EF068", Length = "0x20")]
	[Token(Token = "0x600079D")]
	public void EmitEnterTryCatch() { }

	[Address(RVA = "0x13EF088", Offset = "0x13EF088", Length = "0x88")]
	[Token(Token = "0x600079E")]
	public EnterTryFaultInstruction EmitEnterTryFault(BranchLabel tryEnd) { }

	[Address(RVA = "0x13EF044", Offset = "0x13EF044", Length = "0x24")]
	[Token(Token = "0x600079C")]
	public void EmitEnterTryFinally(BranchLabel finallyStartLabel) { }

	[Address(RVA = "0x13EC8C8", Offset = "0x13EC8C8", Length = "0x28")]
	[Token(Token = "0x600076B")]
	public void EmitEqual(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13EC47C", Offset = "0x13EC47C", Length = "0x24")]
	[Token(Token = "0x6000766")]
	public void EmitExclusiveOr(Type type) { }

	[Address(RVA = "0x13EC178", Offset = "0x13EC178", Length = "0x60")]
	[Token(Token = "0x600075C")]
	public void EmitGetArrayItem() { }

	[Address(RVA = "0x13EEBAC", Offset = "0x13EEBAC", Length = "0xA4")]
	[Token(Token = "0x6000791")]
	public void EmitGoto(BranchLabel label, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	[Address(RVA = "0x13EDDD0", Offset = "0x13EDDD0", Length = "0x24")]
	[Token(Token = "0x600076F")]
	public void EmitGreaterThan(Type type, bool liftedToNull) { }

	[Address(RVA = "0x13EDDF4", Offset = "0x13EDDF4", Length = "0x24")]
	[Token(Token = "0x6000770")]
	public void EmitGreaterThanOrEqual(Type type, bool liftedToNull) { }

	[Address(RVA = "0x13EE394", Offset = "0x13EE394", Length = "0x20")]
	[Token(Token = "0x6000780")]
	public void EmitIncrement(Type type) { }

	[Address(RVA = "0x13EBE28", Offset = "0x13EBE28", Length = "0x108")]
	[Token(Token = "0x6000755")]
	public void EmitInitializeLocal(int index, Type type) { }

	[Address(RVA = "0x13EBF8C", Offset = "0x13EBF8C", Length = "0x6C")]
	[Token(Token = "0x6000756")]
	internal void EmitInitializeParameter(int index) { }

	[Address(RVA = "0xF2B260", Offset = "0xF2B260", Length = "0x6C")]
	[Token(Token = "0x60007A8")]
	public void EmitIntSwitch(Dictionary<T, Int32> cases) { }

	[Address(RVA = "0x13EF338", Offset = "0x13EF338", Length = "0x60")]
	[Token(Token = "0x60007A4")]
	public void EmitLeaveExceptionFilter() { }

	[Address(RVA = "0x13EF458", Offset = "0x13EF458", Length = "0x8C")]
	[Token(Token = "0x60007A7")]
	public void EmitLeaveExceptionHandler(bool hasValue, BranchLabel tryExpressionEndLabel) { }

	[Address(RVA = "0x13EF278", Offset = "0x13EF278", Length = "0x60")]
	[Token(Token = "0x60007A2")]
	public void EmitLeaveFault() { }

	[Address(RVA = "0x13EF194", Offset = "0x13EF194", Length = "0x60")]
	[Token(Token = "0x60007A0")]
	public void EmitLeaveFinally() { }

	[Address(RVA = "0x13EC4E8", Offset = "0x13EC4E8", Length = "0x20")]
	[Token(Token = "0x6000769")]
	public void EmitLeftShift(Type type) { }

	[Address(RVA = "0x13EC918", Offset = "0x13EC918", Length = "0x24")]
	[Token(Token = "0x600076D")]
	public void EmitLessThan(Type type, bool liftedToNull) { }

	[Address(RVA = "0x13ED374", Offset = "0x13ED374", Length = "0x24")]
	[Token(Token = "0x600076E")]
	public void EmitLessThanOrEqual(Type type, bool liftedToNull) { }

	[Address(RVA = "0x13EA42C", Offset = "0x13EA42C", Length = "0x4B8")]
	[Token(Token = "0x6000744")]
	public void EmitLoad(object value, Type type) { }

	[Address(RVA = "0x13EA8E4", Offset = "0x13EA8E4", Length = "0x174")]
	[Token(Token = "0x6000743")]
	public void EmitLoad(bool value) { }

	[Address(RVA = "0x13EA424", Offset = "0x13EA424", Length = "0x8")]
	[Token(Token = "0x6000742")]
	public void EmitLoad(object value) { }

	[Address(RVA = "0x13EE4B0", Offset = "0x13EE4B0", Length = "0x1C")]
	[Token(Token = "0x6000784")]
	public void EmitLoadField(FieldInfo field) { }

	[Address(RVA = "0x13EAC40", Offset = "0x13EAC40", Length = "0x1DC")]
	[Token(Token = "0x6000748")]
	public void EmitLoadLocal(int index) { }

	[Address(RVA = "0x13EAE1C", Offset = "0x13EAE1C", Length = "0x6C")]
	[Token(Token = "0x6000749")]
	public void EmitLoadLocalBoxed(int index) { }

	[Address(RVA = "0x13EB054", Offset = "0x13EB054", Length = "0x1DC")]
	[Token(Token = "0x600074B")]
	public void EmitLoadLocalFromClosure(int index) { }

	[Address(RVA = "0x13EB230", Offset = "0x13EB230", Length = "0x1DC")]
	[Token(Token = "0x600074C")]
	public void EmitLoadLocalFromClosureBoxed(int index) { }

	[Address(RVA = "0x13EC458", Offset = "0x13EC458", Length = "0x24")]
	[Token(Token = "0x6000765")]
	public void EmitModulo(Type type) { }

	[Address(RVA = "0x13EC3FC", Offset = "0x13EC3FC", Length = "0x38")]
	[Token(Token = "0x6000763")]
	public void EmitMul(Type type, bool checked) { }

	[Address(RVA = "0x13EE34C", Offset = "0x13EE34C", Length = "0x24")]
	[Token(Token = "0x600077E")]
	public void EmitNegate(Type type) { }

	[Address(RVA = "0x13EE370", Offset = "0x13EE370", Length = "0x24")]
	[Token(Token = "0x600077F")]
	public void EmitNegateChecked(Type type) { }

	[Address(RVA = "0x13EE120", Offset = "0x13EE120", Length = "0x7C")]
	[Token(Token = "0x6000779")]
	public void EmitNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters) { }

	[Address(RVA = "0x13EC238", Offset = "0x13EC238", Length = "0x6C")]
	[Token(Token = "0x600075E")]
	public void EmitNewArray(Type elementType) { }

	[Address(RVA = "0x13EC2A4", Offset = "0x13EC2A4", Length = "0x74")]
	[Token(Token = "0x600075F")]
	public void EmitNewArrayBounds(Type elementType, int rank) { }

	[Address(RVA = "0x13EC318", Offset = "0x13EC318", Length = "0x74")]
	[Token(Token = "0x6000760")]
	public void EmitNewArrayInit(Type elementType, int elementCount) { }

	[Address(RVA = "0x13EC10C", Offset = "0x13EC10C", Length = "0x6C")]
	[Token(Token = "0x600075B")]
	public void EmitNewRuntimeVariables(int count) { }

	[Address(RVA = "0x13EE090", Offset = "0x13EE090", Length = "0x24")]
	[Token(Token = "0x6000777")]
	public void EmitNot(Type type) { }

	[Address(RVA = "0x13EC8F0", Offset = "0x13EC8F0", Length = "0x28")]
	[Token(Token = "0x600076C")]
	public void EmitNotEqual(Type type, bool liftedToNull = false) { }

	[Address(RVA = "0x13EE8F4", Offset = "0x13EE8F4", Length = "0x54")]
	[Token(Token = "0x600078A")]
	public void EmitNullableCall(MethodInfo method, ParameterInfo[] parameters) { }

	[Address(RVA = "0x13EDE18", Offset = "0x13EDE18", Length = "0x84")]
	[Token(Token = "0x6000771")]
	public void EmitNumericConvertChecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	[Address(RVA = "0x13EDE9C", Offset = "0x13EDE9C", Length = "0x84")]
	[Token(Token = "0x6000772")]
	public void EmitNumericConvertUnchecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	[Address(RVA = "0x13EC4C4", Offset = "0x13EC4C4", Length = "0x24")]
	[Token(Token = "0x6000768")]
	public void EmitOr(Type type) { }

	[Address(RVA = "0x13EAAB8", Offset = "0x13EAAB8", Length = "0x60")]
	[Token(Token = "0x6000746")]
	public void EmitPop() { }

	[Address(RVA = "0x13EEF84", Offset = "0x13EEF84", Length = "0x60")]
	[Token(Token = "0x600079A")]
	public void EmitRethrow() { }

	[Address(RVA = "0x13EEFE4", Offset = "0x13EEFE4", Length = "0x60")]
	[Token(Token = "0x600079B")]
	public void EmitRethrowVoid() { }

	[Address(RVA = "0x13EC8A4", Offset = "0x13EC8A4", Length = "0x24")]
	[Token(Token = "0x600076A")]
	public void EmitRightShift(Type type) { }

	[Address(RVA = "0x13EC1D8", Offset = "0x13EC1D8", Length = "0x60")]
	[Token(Token = "0x600075D")]
	public void EmitSetArrayItem() { }

	[Address(RVA = "0x13EE700", Offset = "0x13EE700", Length = "0x9C")]
	[Token(Token = "0x6000786")]
	public void EmitStoreField(FieldInfo field) { }

	[Address(RVA = "0x13EB5E8", Offset = "0x13EB5E8", Length = "0x1DC")]
	[Token(Token = "0x600074E")]
	public void EmitStoreLocal(int index) { }

	[Address(RVA = "0x13EB9FC", Offset = "0x13EB9FC", Length = "0x6C")]
	[Token(Token = "0x6000751")]
	public void EmitStoreLocalBoxed(int index) { }

	[Address(RVA = "0x13EBE10", Offset = "0x13EBE10", Length = "0x18")]
	[Token(Token = "0x6000754")]
	public void EmitStoreLocalToClosure(int index) { }

	[Address(RVA = "0x13EF4E4", Offset = "0x13EF4E4", Length = "0x74")]
	[Token(Token = "0x60007A9")]
	public void EmitStringSwitch(Dictionary<String, Int32> cases, StrongBox<Int32> nullCase) { }

	[Address(RVA = "0x13EC3C4", Offset = "0x13EC3C4", Length = "0x38")]
	[Token(Token = "0x6000762")]
	public void EmitSub(Type type, bool checked) { }

	[Address(RVA = "0x13EEEC4", Offset = "0x13EEEC4", Length = "0x60")]
	[Token(Token = "0x6000798")]
	public void EmitThrow() { }

	[Address(RVA = "0x13EEF24", Offset = "0x13EEF24", Length = "0x60")]
	[Token(Token = "0x6000799")]
	public void EmitThrowVoid() { }

	[Address(RVA = "0x13EE444", Offset = "0x13EE444", Length = "0x6C")]
	[Token(Token = "0x6000783")]
	public void EmitTypeAs(Type type) { }

	[Address(RVA = "0x13EE28C", Offset = "0x13EE28C", Length = "0x60")]
	[Token(Token = "0x600077C")]
	public void EmitTypeEquals() { }

	[Address(RVA = "0x13EE3D8", Offset = "0x13EE3D8", Length = "0x6C")]
	[Token(Token = "0x6000782")]
	public void EmitTypeIs(Type type) { }

	[Address(RVA = "0x13EEB04", Offset = "0x13EEB04", Length = "0x4C")]
	[Token(Token = "0x600078E")]
	private int EnsureLabelIndex(BranchLabel label) { }

	[Address(RVA = "0x13EEA14", Offset = "0x13EEA14", Length = "0xF0")]
	[Token(Token = "0x600078D")]
	internal void FixupBranch(int branchIndex, int offset) { }

	[Address(RVA = "0x13E9FD0", Offset = "0x13E9FD0", Length = "0x48")]
	[Token(Token = "0x600073D")]
	public int get_Count() { }

	[Address(RVA = "0x13EA020", Offset = "0x13EA020", Length = "0x8")]
	[Token(Token = "0x600073F")]
	public int get_CurrentContinuationsDepth() { }

	[Address(RVA = "0x13EA018", Offset = "0x13EA018", Length = "0x8")]
	[Token(Token = "0x600073E")]
	public int get_CurrentStackDepth() { }

	[Address(RVA = "0x13EA028", Offset = "0x13EA028", Length = "0x6C")]
	[Token(Token = "0x6000740")]
	internal Instruction GetInstruction(int index) { }

	[Address(RVA = "0x13EE4CC", Offset = "0x13EE4CC", Length = "0x234")]
	[Token(Token = "0x6000785")]
	private Instruction GetLoadField(FieldInfo field) { }

	[Address(RVA = "0x13EC0B0", Offset = "0x13EC0B0", Length = "0x5C")]
	[Token(Token = "0x600075A")]
	internal static Instruction InitImmutableRefBox(int index) { }

	[Address(RVA = "0x13EBF30", Offset = "0x13EBF30", Length = "0x5C")]
	[Token(Token = "0x6000759")]
	internal static Instruction InitReference(int index) { }

	[Address(RVA = "0x13EAE88", Offset = "0x13EAE88", Length = "0x1CC")]
	[Token(Token = "0x600074A")]
	internal static Instruction LoadLocalBoxed(int index) { }

	[Address(RVA = "0x13EE948", Offset = "0x13EE948", Length = "0xCC")]
	[Token(Token = "0x600078C")]
	public BranchLabel MakeLabel() { }

	[Address(RVA = "0x13EEB8C", Offset = "0x13EEB8C", Length = "0x20")]
	[Token(Token = "0x6000790")]
	public void MarkLabel(BranchLabel label) { }

	[Address(RVA = "0x13EEB50", Offset = "0x13EEB50", Length = "0x3C")]
	[Token(Token = "0x600078F")]
	public int MarkRuntimeLabel() { }

	[Address(RVA = "0x13EBFF8", Offset = "0x13EBFF8", Length = "0x5C")]
	[Token(Token = "0x6000757")]
	internal static Instruction Parameter(int index) { }

	[Address(RVA = "0x13EC054", Offset = "0x13EC054", Length = "0x5C")]
	[Token(Token = "0x6000758")]
	internal static Instruction ParameterBox(int index) { }

	[Address(RVA = "0x13EBA68", Offset = "0x13EBA68", Length = "0x1CC")]
	[Token(Token = "0x6000752")]
	internal static Instruction StoreLocalBoxed(int index) { }

	[Address(RVA = "0x13EAB18", Offset = "0x13EAB18", Length = "0x128")]
	[Token(Token = "0x6000747")]
	internal void SwitchToBoxed(int index, int instructionIndex) { }

	[Address(RVA = "0x13EA094", Offset = "0x13EA094", Length = "0xC8")]
	[Token(Token = "0x6000741")]
	public InstructionArray ToArray() { }

	[Address(RVA = "0x13E9EC0", Offset = "0x13E9EC0", Length = "0x110")]
	[Token(Token = "0x600073C")]
	public void UnEmit() { }

	[Address(RVA = "0x13E9E14", Offset = "0x13E9E14", Length = "0xAC")]
	[Token(Token = "0x600073B")]
	private void UpdateStackDepth(Instruction instruction) { }

}

