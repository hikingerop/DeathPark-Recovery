namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200019B")]
internal class LightLambda
{
	[CompilerGenerated]
	[Token(Token = "0x200019D")]
	private sealed class <>c__DisplayClass74_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000370")]
		public MethodInfo targetMethod; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000371")]
		public Type delegateType; //Field offset: 0x18

		[Address(RVA = "0x1402930", Offset = "0x1402930", Length = "0x8")]
		[Token(Token = "0x6000920")]
		public <>c__DisplayClass74_0() { }

		[Address(RVA = "0x14045B0", Offset = "0x14045B0", Length = "0x2C")]
		[Token(Token = "0x6000921")]
		internal Delegate <MakeRunDelegateCtor>b__0(LightLambda lambda) { }

	}

	[Token(Token = "0x200019C")]
	private class DebugViewPrinter
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400036B")]
		private readonly Interpreter _interpreter; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400036C")]
		private readonly Dictionary<Int32, Int32> _tryStart; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400036D")]
		private readonly Dictionary<Int32, String> _handlerEnter; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400036E")]
		private readonly Dictionary<Int32, Int32> _handlerExit; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400036F")]
		private string _indent; //Field offset: 0x30

		[Address(RVA = "0x1401E64", Offset = "0x1401E64", Length = "0x10C")]
		[Token(Token = "0x6000918")]
		public DebugViewPrinter(Interpreter interpreter) { }

		[Address(RVA = "0x1403ECC", Offset = "0x1403ECC", Length = "0xB0")]
		[Token(Token = "0x600091B")]
		private void AddHandlerExit(int index) { }

		[Address(RVA = "0x1403DE8", Offset = "0x1403DE8", Length = "0xE4")]
		[Token(Token = "0x600091A")]
		private void AddTryStart(int index) { }

		[Address(RVA = "0x1403B34", Offset = "0x1403B34", Length = "0x2B4")]
		[Token(Token = "0x6000919")]
		private void Analyze() { }

		[Address(RVA = "0x1403FB4", Offset = "0x1403FB4", Length = "0x38")]
		[Token(Token = "0x600091D")]
		private void Dedent() { }

		[Address(RVA = "0x14044D8", Offset = "0x14044D8", Length = "0xD8")]
		[Token(Token = "0x600091F")]
		private void EmitExits(StringBuilder sb, int index) { }

		[Address(RVA = "0x1403F7C", Offset = "0x1403F7C", Length = "0x38")]
		[Token(Token = "0x600091C")]
		private void Indent() { }

		[Address(RVA = "0x1403FEC", Offset = "0x1403FEC", Length = "0x4EC")]
		[Token(Token = "0x600091E")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x4000369")]
	private static readonly CacheDict<Type, Func`2<LightLambda, Delegate>> _runCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000367")]
	private readonly IStrongBox[] _closure; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000368")]
	private readonly Interpreter _interpreter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400036A")]
	private readonly LightDelegateCreator _delegateCreator; //Field offset: 0x20

	[Token(Token = "0x170001CE")]
	internal string DebugView
	{
		[Address(RVA = "0x1401DF8", Offset = "0x1401DF8", Length = "0x6C")]
		[Token(Token = "0x600090E")]
		internal get { } //Length: 108
	}

	[Address(RVA = "0x1403AA4", Offset = "0x1403AA4", Length = "0x90")]
	[Token(Token = "0x6000917")]
	private static LightLambda() { }

	[Address(RVA = "0x1401B6C", Offset = "0x1401B6C", Length = "0x40")]
	[Token(Token = "0x600090D")]
	internal LightLambda(LightDelegateCreator delegateCreator, IStrongBox[] closure) { }

	[Address(RVA = "0x1402F88", Offset = "0x1402F88", Length = "0x848")]
	[Token(Token = "0x6000911")]
	private Delegate CreateCustomDelegate(Type delegateType) { }

	[Address(RVA = "0x1401DF8", Offset = "0x1401DF8", Length = "0x6C")]
	[Token(Token = "0x600090E")]
	internal string get_DebugView() { }

	[Address(RVA = "0x1401F70", Offset = "0x1401F70", Length = "0x188")]
	[Token(Token = "0x600090F")]
	private static Func<LightLambda, Delegate> GetRunDelegateCtor(Type delegateType) { }

	[Address(RVA = "0x1401BAC", Offset = "0x1401BAC", Length = "0x94")]
	[Token(Token = "0x6000912")]
	internal Delegate MakeDelegate(Type delegateType) { }

	[Address(RVA = "0x1401D18", Offset = "0x1401D18", Length = "0x64")]
	[Token(Token = "0x6000913")]
	private InterpretedFrame MakeFrame() { }

	[Address(RVA = "0xF2E280", Offset = "0xF2E280", Length = "0x64")]
	[Token(Token = "0x60008CF")]
	internal static Delegate MakeRun0(LightLambda lambda) { }

	[Address(RVA = "0xF2E2E4", Offset = "0xF2E2E4", Length = "0x64")]
	[Token(Token = "0x60008D3")]
	internal static Delegate MakeRun1(LightLambda lambda) { }

	[Address(RVA = "0xF2E348", Offset = "0xF2E348", Length = "0x64")]
	[Token(Token = "0x60008F7")]
	internal static Delegate MakeRun10(LightLambda lambda) { }

	[Address(RVA = "0xF2E3AC", Offset = "0xF2E3AC", Length = "0x64")]
	[Token(Token = "0x60008FB")]
	internal static Delegate MakeRun11(LightLambda lambda) { }

	[Address(RVA = "0xF2E410", Offset = "0xF2E410", Length = "0x64")]
	[Token(Token = "0x60008FF")]
	internal static Delegate MakeRun12(LightLambda lambda) { }

	[Address(RVA = "0xF2E474", Offset = "0xF2E474", Length = "0x64")]
	[Token(Token = "0x6000903")]
	internal static Delegate MakeRun13(LightLambda lambda) { }

	[Address(RVA = "0xF2E4D8", Offset = "0xF2E4D8", Length = "0x64")]
	[Token(Token = "0x6000907")]
	internal static Delegate MakeRun14(LightLambda lambda) { }

	[Address(RVA = "0xF2E53C", Offset = "0xF2E53C", Length = "0x64")]
	[Token(Token = "0x600090B")]
	internal static Delegate MakeRun15(LightLambda lambda) { }

	[Address(RVA = "0xF2E5A0", Offset = "0xF2E5A0", Length = "0x64")]
	[Token(Token = "0x60008D7")]
	internal static Delegate MakeRun2(LightLambda lambda) { }

	[Address(RVA = "0xF2E604", Offset = "0xF2E604", Length = "0x64")]
	[Token(Token = "0x60008DB")]
	internal static Delegate MakeRun3(LightLambda lambda) { }

	[Address(RVA = "0xF2E668", Offset = "0xF2E668", Length = "0x64")]
	[Token(Token = "0x60008DF")]
	internal static Delegate MakeRun4(LightLambda lambda) { }

	[Address(RVA = "0xF2E6CC", Offset = "0xF2E6CC", Length = "0x64")]
	[Token(Token = "0x60008E3")]
	internal static Delegate MakeRun5(LightLambda lambda) { }

	[Address(RVA = "0xF2E730", Offset = "0xF2E730", Length = "0x64")]
	[Token(Token = "0x60008E7")]
	internal static Delegate MakeRun6(LightLambda lambda) { }

	[Address(RVA = "0xF2E794", Offset = "0xF2E794", Length = "0x64")]
	[Token(Token = "0x60008EB")]
	internal static Delegate MakeRun7(LightLambda lambda) { }

	[Address(RVA = "0xF2E7F8", Offset = "0xF2E7F8", Length = "0x64")]
	[Token(Token = "0x60008EF")]
	internal static Delegate MakeRun8(LightLambda lambda) { }

	[Address(RVA = "0xF2E85C", Offset = "0xF2E85C", Length = "0x64")]
	[Token(Token = "0x60008F3")]
	internal static Delegate MakeRun9(LightLambda lambda) { }

	[Address(RVA = "0x14020F8", Offset = "0x14020F8", Length = "0x838")]
	[Token(Token = "0x6000910")]
	private static Func<LightLambda, Delegate> MakeRunDelegateCtor(Type delegateType) { }

	[Address(RVA = "0x1401D7C", Offset = "0x1401D7C", Length = "0x7C")]
	[Token(Token = "0x60008D0")]
	internal static Delegate MakeRunVoid0(LightLambda lambda) { }

	[Address(RVA = "0xF2E8C0", Offset = "0xF2E8C0", Length = "0x64")]
	[Token(Token = "0x60008D4")]
	internal static Delegate MakeRunVoid1(LightLambda lambda) { }

	[Address(RVA = "0xF2E924", Offset = "0xF2E924", Length = "0x64")]
	[Token(Token = "0x60008F8")]
	internal static Delegate MakeRunVoid10(LightLambda lambda) { }

	[Address(RVA = "0xF2E988", Offset = "0xF2E988", Length = "0x64")]
	[Token(Token = "0x60008FC")]
	internal static Delegate MakeRunVoid11(LightLambda lambda) { }

	[Address(RVA = "0xF2E9EC", Offset = "0xF2E9EC", Length = "0x64")]
	[Token(Token = "0x6000900")]
	internal static Delegate MakeRunVoid12(LightLambda lambda) { }

	[Address(RVA = "0xF2EA50", Offset = "0xF2EA50", Length = "0x64")]
	[Token(Token = "0x6000904")]
	internal static Delegate MakeRunVoid13(LightLambda lambda) { }

	[Address(RVA = "0xF2EAB4", Offset = "0xF2EAB4", Length = "0x64")]
	[Token(Token = "0x6000908")]
	internal static Delegate MakeRunVoid14(LightLambda lambda) { }

	[Address(RVA = "0xF2EB18", Offset = "0xF2EB18", Length = "0x64")]
	[Token(Token = "0x600090C")]
	internal static Delegate MakeRunVoid15(LightLambda lambda) { }

	[Address(RVA = "0xF2EB7C", Offset = "0xF2EB7C", Length = "0x64")]
	[Token(Token = "0x60008D8")]
	internal static Delegate MakeRunVoid2(LightLambda lambda) { }

	[Address(RVA = "0xF2EBE0", Offset = "0xF2EBE0", Length = "0x64")]
	[Token(Token = "0x60008DC")]
	internal static Delegate MakeRunVoid3(LightLambda lambda) { }

	[Address(RVA = "0xF2EC44", Offset = "0xF2EC44", Length = "0x64")]
	[Token(Token = "0x60008E0")]
	internal static Delegate MakeRunVoid4(LightLambda lambda) { }

	[Address(RVA = "0xF2ECA8", Offset = "0xF2ECA8", Length = "0x64")]
	[Token(Token = "0x60008E4")]
	internal static Delegate MakeRunVoid5(LightLambda lambda) { }

	[Address(RVA = "0xF2ED0C", Offset = "0xF2ED0C", Length = "0x64")]
	[Token(Token = "0x60008E8")]
	internal static Delegate MakeRunVoid6(LightLambda lambda) { }

	[Address(RVA = "0xF2ED70", Offset = "0xF2ED70", Length = "0x64")]
	[Token(Token = "0x60008EC")]
	internal static Delegate MakeRunVoid7(LightLambda lambda) { }

	[Address(RVA = "0xF2EDD4", Offset = "0xF2EDD4", Length = "0x64")]
	[Token(Token = "0x60008F0")]
	internal static Delegate MakeRunVoid8(LightLambda lambda) { }

	[Address(RVA = "0xF2EE38", Offset = "0xF2EE38", Length = "0x64")]
	[Token(Token = "0x60008F4")]
	internal static Delegate MakeRunVoid9(LightLambda lambda) { }

	[Address(RVA = "0x14037D0", Offset = "0x14037D0", Length = "0x170")]
	[Token(Token = "0x6000915")]
	public object Run(Object[] arguments) { }

	[Address(RVA = "0xF2EE9C", Offset = "0xF2EE9C", Length = "0x1E4")]
	[Token(Token = "0x60008CD")]
	internal TRet Run0() { }

	[Address(RVA = "0xF2F080", Offset = "0xF2F080", Length = "0x2BC")]
	[Token(Token = "0x60008D1")]
	internal TRet Run1(T0 arg0) { }

	[Address(RVA = "0xF2F33C", Offset = "0xF2F33C", Length = "0x81C")]
	[Token(Token = "0x60008F5")]
	internal TRet Run10(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) { }

	[Address(RVA = "0xF2FB58", Offset = "0xF2FB58", Length = "0x8C8")]
	[Token(Token = "0x60008F9")]
	internal TRet Run11(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) { }

	[Address(RVA = "0xF30420", Offset = "0xF30420", Length = "0x974")]
	[Token(Token = "0x60008FD")]
	internal TRet Run12(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11) { }

	[Address(RVA = "0xF30D94", Offset = "0xF30D94", Length = "0xA20")]
	[Token(Token = "0x6000901")]
	internal TRet Run13(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12) { }

	[Address(RVA = "0xF317B4", Offset = "0xF317B4", Length = "0xAD0")]
	[Token(Token = "0x6000905")]
	internal TRet Run14(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13) { }

	[Address(RVA = "0xF32284", Offset = "0xF32284", Length = "0xB4C")]
	[Token(Token = "0x6000909")]
	internal TRet Run15(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14) { }

	[Address(RVA = "0xF32DD0", Offset = "0xF32DD0", Length = "0x354")]
	[Token(Token = "0x60008D5")]
	internal TRet Run2(T0 arg0, T1 arg1) { }

	[Address(RVA = "0xF33124", Offset = "0xF33124", Length = "0x3D8")]
	[Token(Token = "0x60008D9")]
	internal TRet Run3(T0 arg0, T1 arg1, T2 arg2) { }

	[Address(RVA = "0xF334FC", Offset = "0xF334FC", Length = "0x464")]
	[Token(Token = "0x60008DD")]
	internal TRet Run4(T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[Address(RVA = "0xF33960", Offset = "0xF33960", Length = "0x4F0")]
	[Token(Token = "0x60008E1")]
	internal TRet Run5(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[Address(RVA = "0xF33E50", Offset = "0xF33E50", Length = "0x578")]
	[Token(Token = "0x60008E5")]
	internal TRet Run6(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }

	[Address(RVA = "0xF343C8", Offset = "0xF343C8", Length = "0x614")]
	[Token(Token = "0x60008E9")]
	internal TRet Run7(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }

	[Address(RVA = "0xF349DC", Offset = "0xF349DC", Length = "0x6C0")]
	[Token(Token = "0x60008ED")]
	internal TRet Run8(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) { }

	[Address(RVA = "0xF3509C", Offset = "0xF3509C", Length = "0x76C")]
	[Token(Token = "0x60008F1")]
	internal TRet Run9(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) { }

	[Address(RVA = "0x1403940", Offset = "0x1403940", Length = "0x164")]
	[Token(Token = "0x6000916")]
	public object RunVoid(Object[] arguments) { }

	[Address(RVA = "0x1401C40", Offset = "0x1401C40", Length = "0xD8")]
	[Token(Token = "0x60008CE")]
	internal void RunVoid0() { }

	[Address(RVA = "0xF35808", Offset = "0xF35808", Length = "0x22C")]
	[Token(Token = "0x60008D2")]
	internal void RunVoid1(T0 arg0) { }

	[Address(RVA = "0xF35A34", Offset = "0xF35A34", Length = "0x794")]
	[Token(Token = "0x60008F6")]
	internal void RunVoid10(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) { }

	[Address(RVA = "0xF361C8", Offset = "0xF361C8", Length = "0x844")]
	[Token(Token = "0x60008FA")]
	internal void RunVoid11(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) { }

	[Address(RVA = "0xF36A0C", Offset = "0xF36A0C", Length = "0x8F0")]
	[Token(Token = "0x60008FE")]
	internal void RunVoid12(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11) { }

	[Address(RVA = "0xF372FC", Offset = "0xF372FC", Length = "0x99C")]
	[Token(Token = "0x6000902")]
	internal void RunVoid13(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12) { }

	[Address(RVA = "0xF37C98", Offset = "0xF37C98", Length = "0xA48")]
	[Token(Token = "0x6000906")]
	internal void RunVoid14(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13) { }

	[Address(RVA = "0xF386E0", Offset = "0xF386E0", Length = "0xAF8")]
	[Token(Token = "0x600090A")]
	internal void RunVoid15(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14) { }

	[Address(RVA = "0xF391D8", Offset = "0xF391D8", Length = "0x2DC")]
	[Token(Token = "0x60008D6")]
	internal void RunVoid2(T0 arg0, T1 arg1) { }

	[Address(RVA = "0xF394B4", Offset = "0xF394B4", Length = "0x364")]
	[Token(Token = "0x60008DA")]
	internal void RunVoid3(T0 arg0, T1 arg1, T2 arg2) { }

	[Address(RVA = "0xF39818", Offset = "0xF39818", Length = "0x3F0")]
	[Token(Token = "0x60008DE")]
	internal void RunVoid4(T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[Address(RVA = "0xF39C08", Offset = "0xF39C08", Length = "0x480")]
	[Token(Token = "0x60008E2")]
	internal void RunVoid5(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[Address(RVA = "0xF3A088", Offset = "0xF3A088", Length = "0x508")]
	[Token(Token = "0x60008E6")]
	internal void RunVoid6(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }

	[Address(RVA = "0xF3A590", Offset = "0xF3A590", Length = "0x598")]
	[Token(Token = "0x60008EA")]
	internal void RunVoid7(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }

	[Address(RVA = "0xF3AB28", Offset = "0xF3AB28", Length = "0x638")]
	[Token(Token = "0x60008EE")]
	internal void RunVoid8(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) { }

	[Address(RVA = "0xF3B160", Offset = "0xF3B160", Length = "0x6E8")]
	[Token(Token = "0x60008F2")]
	internal void RunVoid9(T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) { }

	[Address(RVA = "0xF3B848", Offset = "0xF3B848", Length = "0x2B0")]
	[Token(Token = "0x6000914")]
	internal void RunVoidRef2(ref T0 arg0, ref T1 arg1) { }

}

