namespace UnityEngine.UIElements;

[Token(Token = "0x2000433")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleComplexSelector : ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Token(Token = "0x2000435")]
	private sealed class <>c
	{
		[Token(Token = "0x4000DB1")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000DB2")]
		public static Func<StyleSelector, String> <>9__24_0; //Field offset: 0x8
		[Token(Token = "0x4000DB3")]
		public static Predicate<StyleSelectorPart> <>9__27_0; //Field offset: 0x10

		[Address(RVA = "0x1B8B47C", Offset = "0x1B8B47C", Length = "0x5C")]
		[Token(Token = "0x6001F7A")]
		private static <>c() { }

		[Address(RVA = "0x1B8B4D8", Offset = "0x1B8B4D8", Length = "0x8")]
		[Token(Token = "0x6001F7B")]
		public <>c() { }

		[Address(RVA = "0x1B8B500", Offset = "0x1B8B500", Length = "0x18")]
		[Token(Token = "0x6001F7D")]
		internal bool <CalculateHashes>b__27_0(StyleSelectorPart p) { }

		[Address(RVA = "0x1B8B4E0", Offset = "0x1B8B4E0", Length = "0x20")]
		[Token(Token = "0x6001F7C")]
		internal string <ToString>b__24_0(StyleSelector x) { }

	}

	[Token(Token = "0x2000434")]
	private struct PseudoStateData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DAF")]
		public readonly PseudoStates state; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000DB0")]
		public readonly bool negate; //Field offset: 0x4

		[Address(RVA = "0x1B8ACF8", Offset = "0x1B8ACF8", Length = "0xC")]
		[Token(Token = "0x6001F79")]
		public PseudoStateData(PseudoStates state, bool negate) { }

	}

	[Token(Token = "0x4000DAD")]
	private static Dictionary<String, PseudoStateData> s_PseudoStates; //Field offset: 0x0
	[Token(Token = "0x4000DAE")]
	private static List<StyleSelectorPart> m_HashList; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DA5")]
	public Hashes ancestorHashes; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000DA6")]
	private int m_Specificity; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DA7")]
	private StyleRule <rule>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DA8")]
	private bool m_isSimple; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000DA9")]
	private StyleSelector[] m_Selectors; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000DAA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int ruleIndex; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DAB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleComplexSelector nextInTable; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DAC")]
	internal int orderInStyleSheet; //Field offset: 0x50

	[Token(Token = "0x1700087D")]
	public bool isSimple
	{
		[Address(RVA = "0x1B8A79C", Offset = "0x1B8A79C", Length = "0x8")]
		[Token(Token = "0x6001F6E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700087C")]
	public internal StyleRule rule
	{
		[Address(RVA = "0x1B8A78C", Offset = "0x1B8A78C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F6C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8A794", Offset = "0x1B8A794", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F6D")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700087E")]
	public internal StyleSelector[] selectors
	{
		[Address(RVA = "0x1B8A7A4", Offset = "0x1B8A7A4", Length = "0x8")]
		[Token(Token = "0x6001F6F")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8A7AC", Offset = "0x1B8A7AC", Length = "0x24")]
		[Token(Token = "0x6001F70")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 36
	}

	[Token(Token = "0x1700087B")]
	public int specificity
	{
		[Address(RVA = "0x1B8A784", Offset = "0x1B8A784", Length = "0x8")]
		[Token(Token = "0x6001F6B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B8B3F0", Offset = "0x1B8B3F0", Length = "0x8C")]
	[Token(Token = "0x6001F78")]
	private static StyleComplexSelector() { }

	[Address(RVA = "0x1B8B3E8", Offset = "0x1B8B3E8", Length = "0x8")]
	[Token(Token = "0x6001F77")]
	public StyleComplexSelector() { }

	[Address(RVA = "0x1B8A7F8", Offset = "0x1B8A7F8", Length = "0x500")]
	[Token(Token = "0x6001F73")]
	internal void CachePseudoStateMasks() { }

	[Address(RVA = "0x1B8AED0", Offset = "0x1B8AED0", Length = "0x518")]
	[Token(Token = "0x6001F76")]
	internal void CalculateHashes() { }

	[Address(RVA = "0x1B8A79C", Offset = "0x1B8A79C", Length = "0x8")]
	[Token(Token = "0x6001F6E")]
	public bool get_isSimple() { }

	[Address(RVA = "0x1B8A78C", Offset = "0x1B8A78C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001F6C")]
	public StyleRule get_rule() { }

	[Address(RVA = "0x1B8A7A4", Offset = "0x1B8A7A4", Length = "0x8")]
	[Token(Token = "0x6001F6F")]
	public StyleSelector[] get_selectors() { }

	[Address(RVA = "0x1B8A784", Offset = "0x1B8A784", Length = "0x8")]
	[Token(Token = "0x6001F6B")]
	public int get_specificity() { }

	[Address(RVA = "0x1B8A7D4", Offset = "0x1B8A7D4", Length = "0x24")]
	[Token(Token = "0x6001F72")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1B8A7D0", Offset = "0x1B8A7D0", Length = "0x4")]
	[Token(Token = "0x6001F71")]
	public override void OnBeforeSerialize() { }

	[Address(RVA = "0x1B8A794", Offset = "0x1B8A794", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001F6D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_rule(StyleRule value) { }

	[Address(RVA = "0x1B8A7AC", Offset = "0x1B8A7AC", Length = "0x24")]
	[Token(Token = "0x6001F70")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_selectors(StyleSelector[] value) { }

	[Address(RVA = "0x1B8AE8C", Offset = "0x1B8AE8C", Length = "0x44")]
	[Token(Token = "0x6001F75")]
	private static int StyleSelectorPartCompare(StyleSelectorPart x, StyleSelectorPart y) { }

	[Address(RVA = "0x1B8AD1C", Offset = "0x1B8AD1C", Length = "0x170")]
	[Token(Token = "0x6001F74")]
	public virtual string ToString() { }

}

