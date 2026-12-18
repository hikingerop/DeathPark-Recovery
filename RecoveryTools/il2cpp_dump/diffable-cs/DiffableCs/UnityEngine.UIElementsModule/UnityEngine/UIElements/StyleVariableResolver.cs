namespace UnityEngine.UIElements;

[Token(Token = "0x2000449")]
internal class StyleVariableResolver
{
	[Token(Token = "0x200044B")]
	private struct ResolveContext
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E23")]
		public StyleSheet sheet; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E24")]
		public StyleValueHandle[] handles; //Field offset: 0x8

	}

	[Token(Token = "0x200044A")]
	private enum Result
	{
		Valid = 0,
		Invalid = 1,
		NotFound = 2,
	}

	[Token(Token = "0x4000E16")]
	internal const int kMaxResolves = 100; //Field offset: 0x0
	[Token(Token = "0x4000E17")]
	private static StyleSyntaxParser s_SyntaxParser; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E18")]
	private StylePropertyValueMatcher m_Matcher; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E19")]
	private List<StylePropertyValue> m_ResolvedValues; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E1A")]
	private Stack<String> m_ResolvedVarStack; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E1B")]
	private StyleProperty m_Property; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E1C")]
	private Stack<ResolveContext> m_ContextStack; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E1D")]
	private ResolveContext m_CurrentContext; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E1E")]
	private StyleVariableContext <variableContext>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x1700088F")]
	private StyleValueHandle[] currentHandles
	{
		[Address(RVA = "0x1B8D8DC", Offset = "0x1B8D8DC", Length = "0x8")]
		[Token(Token = "0x6001FCE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700088E")]
	private StyleSheet currentSheet
	{
		[Address(RVA = "0x1B8D8D4", Offset = "0x1B8D8D4", Length = "0x8")]
		[Token(Token = "0x6001FCD")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000890")]
	public List<StylePropertyValue> resolvedValues
	{
		[Address(RVA = "0x1B8D8E4", Offset = "0x1B8D8E4", Length = "0x8")]
		[Token(Token = "0x6001FCF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000891")]
	public StyleVariableContext variableContext
	{
		[Address(RVA = "0x1B8D8EC", Offset = "0x1B8D8EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001FD0")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8D8F4", Offset = "0x1B8D8F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001FD1")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B8E4F0", Offset = "0x1B8E4F0", Length = "0x70")]
	[Token(Token = "0x6001FDD")]
	private static StyleVariableResolver() { }

	[Address(RVA = "0x1B8E3B8", Offset = "0x1B8E3B8", Length = "0x138")]
	[Token(Token = "0x6001FDC")]
	public StyleVariableResolver() { }

	[Address(RVA = "0x1B8DAE4", Offset = "0x1B8DAE4", Length = "0x6C")]
	[Token(Token = "0x6001FD5")]
	public void AddValue(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8D8DC", Offset = "0x1B8D8DC", Length = "0x8")]
	[Token(Token = "0x6001FCE")]
	private StyleValueHandle[] get_currentHandles() { }

	[Address(RVA = "0x1B8D8D4", Offset = "0x1B8D8D4", Length = "0x8")]
	[Token(Token = "0x6001FCD")]
	private StyleSheet get_currentSheet() { }

	[Address(RVA = "0x1B8D8E4", Offset = "0x1B8D8E4", Length = "0x8")]
	[Token(Token = "0x6001FCF")]
	public List<StylePropertyValue> get_resolvedValues() { }

	[Address(RVA = "0x1B8D8EC", Offset = "0x1B8D8EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001FD0")]
	public StyleVariableContext get_variableContext() { }

	[Address(RVA = "0x1B8D8FC", Offset = "0x1B8D8FC", Length = "0xE0")]
	[Token(Token = "0x6001FD2")]
	public void Init(StyleProperty property, StyleSheet sheet, StyleValueHandle[] handles) { }

	[Address(RVA = "0x1B8DC1C", Offset = "0x1B8DC1C", Length = "0xB0")]
	[Token(Token = "0x6001FDB")]
	private static void ParseVarFunction(StyleSheet sheet, StyleValueHandle[] handles, ref int index, out int argCount, out string variableName) { }

	[Address(RVA = "0x1B8DA54", Offset = "0x1B8DA54", Length = "0x90")]
	[Token(Token = "0x6001FD4")]
	private void PopContext() { }

	[Address(RVA = "0x1B8D9DC", Offset = "0x1B8D9DC", Length = "0x78")]
	[Token(Token = "0x6001FD3")]
	private void PushContext(StyleSheet sheet, StyleValueHandle[] handles) { }

	[Address(RVA = "0x1B8E05C", Offset = "0x1B8E05C", Length = "0x1EC")]
	[Token(Token = "0x6001FDA")]
	private Result ResolveFallback(ref int index, bool appendValues) { }

	[Address(RVA = "0x1B8DB50", Offset = "0x1B8DB50", Length = "0xCC")]
	[Token(Token = "0x6001FD6")]
	public bool ResolveVarFunction(ref int index) { }

	[Address(RVA = "0x1B8DCCC", Offset = "0x1B8DCCC", Length = "0x160")]
	[Token(Token = "0x6001FD7")]
	private Result ResolveVarFunction(ref int index, int argc, string varName) { }

	[Address(RVA = "0x1B8DE2C", Offset = "0x1B8DE2C", Length = "0x230")]
	[Token(Token = "0x6001FD9")]
	private Result ResolveVariable(string variableName) { }

	[Address(RVA = "0x1B8D8F4", Offset = "0x1B8D8F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001FD1")]
	public void set_variableContext(StyleVariableContext value) { }

	[Address(RVA = "0x1B8E248", Offset = "0x1B8E248", Length = "0x170")]
	[Token(Token = "0x6001FD8")]
	public bool ValidateResolvedValues() { }

}

