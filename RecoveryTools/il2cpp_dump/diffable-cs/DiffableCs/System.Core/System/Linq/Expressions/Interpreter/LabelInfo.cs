namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000164")]
internal sealed class LabelInfo
{
	[CompilerGenerated]
	[Token(Token = "0x2000165")]
	private sealed class <>c
	{
		[Token(Token = "0x40002EC")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002ED")]
		public static Func<LabelScopeInfo, LabelScopeInfo> <>9__9_0; //Field offset: 0x8

		[Address(RVA = "0x13F1324", Offset = "0x13F1324", Length = "0x5C")]
		[Token(Token = "0x60007E7")]
		private static <>c() { }

		[Address(RVA = "0x13F1380", Offset = "0x13F1380", Length = "0x8")]
		[Token(Token = "0x60007E8")]
		public <>c() { }

		[Address(RVA = "0x13F1388", Offset = "0x13F1388", Length = "0x14")]
		[Token(Token = "0x60007E9")]
		internal LabelScopeInfo <ValidateJump>b__9_0(LabelScopeInfo b) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E7")]
	private readonly LabelTarget _node; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002E8")]
	private BranchLabel _label; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002E9")]
	private object _definitions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002EA")]
	private readonly List<LabelScopeInfo> _references; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002EB")]
	private bool _acrossBlockJump; //Field offset: 0x30

	[Token(Token = "0x170001BD")]
	private bool HasDefinitions
	{
		[Address(RVA = "0x13F07E4", Offset = "0x13F07E4", Length = "0x10")]
		[Token(Token = "0x60007E2")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170001BE")]
	private bool HasMultipleDefinitions
	{
		[Address(RVA = "0x13F0F18", Offset = "0x13F0F18", Length = "0x7C")]
		[Token(Token = "0x60007E5")]
		private get { } //Length: 124
	}

	[Address(RVA = "0x13F069C", Offset = "0x13F069C", Length = "0x88")]
	[Token(Token = "0x60007DA")]
	internal LabelInfo(LabelTarget node) { }

	[Address(RVA = "0x13F0D40", Offset = "0x13F0D40", Length = "0x128")]
	[Token(Token = "0x60007E4")]
	private void AddDefinition(LabelScopeInfo scope) { }

	[Address(RVA = "0xF2C740", Offset = "0xF2C740", Length = "0x138")]
	[Token(Token = "0x60007E6")]
	internal static T CommonNode(T first, T second, Func<T, T> parent) { }

	[Address(RVA = "0x13F0A70", Offset = "0x13F0A70", Length = "0x270")]
	[Token(Token = "0x60007DD")]
	internal void Define(LabelScopeInfo block) { }

	[Address(RVA = "0x13F0F94", Offset = "0x13F0F94", Length = "0xB4")]
	[Token(Token = "0x60007E1")]
	private bool DefinedIn(LabelScopeInfo scope) { }

	[Address(RVA = "0x13F073C", Offset = "0x13F073C", Length = "0x30")]
	[Token(Token = "0x60007E0")]
	private void EnsureLabel(LightCompiler compiler) { }

	[Address(RVA = "0x13F1048", Offset = "0x13F1048", Length = "0x240")]
	[Token(Token = "0x60007E3")]
	private LabelScopeInfo FirstDefinition() { }

	[Address(RVA = "0x13F07E4", Offset = "0x13F07E4", Length = "0x10")]
	[Token(Token = "0x60007E2")]
	private bool get_HasDefinitions() { }

	[Address(RVA = "0x13F0F18", Offset = "0x13F0F18", Length = "0x7C")]
	[Token(Token = "0x60007E5")]
	private bool get_HasMultipleDefinitions() { }

	[Address(RVA = "0x13F0724", Offset = "0x13F0724", Length = "0x18")]
	[Token(Token = "0x60007DB")]
	internal BranchLabel GetLabel(LightCompiler compiler) { }

	[Address(RVA = "0x13F076C", Offset = "0x13F076C", Length = "0x78")]
	[Token(Token = "0x60007DC")]
	internal void Reference(LabelScopeInfo block) { }

	[Address(RVA = "0x13F1298", Offset = "0x13F1298", Length = "0x8C")]
	[Token(Token = "0x60007DF")]
	internal void ValidateFinish() { }

	[Address(RVA = "0x13F07F4", Offset = "0x13F07F4", Length = "0x27C")]
	[Token(Token = "0x60007DE")]
	private void ValidateJump(LabelScopeInfo reference) { }

}

