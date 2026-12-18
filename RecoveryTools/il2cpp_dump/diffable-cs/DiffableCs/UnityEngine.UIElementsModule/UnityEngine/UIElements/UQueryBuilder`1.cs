namespace UnityEngine.UIElements;

[Token(Token = "0x2000481")]
public struct UQueryBuilder : IEquatable<UQueryBuilder`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F12")]
	private List<StyleSelector> m_StyleSelectors; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F13")]
	private List<StyleSelectorPart> m_Parts; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F14")]
	private VisualElement m_Element; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F15")]
	private List<RuleMatcher> m_Matchers; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F16")]
	private StyleSelectorRelationship m_Relationship; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F17")]
	private int pseudoStatesMask; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F18")]
	private int negatedPseudoStatesMask; //Field offset: 0x0

	[Token(Token = "0x17000912")]
	private List<StyleSelectorPart> parts
	{
		[Address(RVA = "0x107C530", Offset = "0x107C530", Length = "0x78")]
		[Token(Token = "0x600220B")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000911")]
	private List<StyleSelector> styleSelectors
	{
		[Address(RVA = "0x107C4B8", Offset = "0x107C4B8", Length = "0x78")]
		[Token(Token = "0x600220A")]
		private get { } //Length: 120
	}

	[Address(RVA = "0x107C5A8", Offset = "0x107C5A8", Length = "0x94")]
	[Token(Token = "0x600220C")]
	public UQueryBuilder`1(VisualElement visualElement) { }

	[Address(RVA = "0x107C81C", Offset = "0x107C81C", Length = "0xB4")]
	[Token(Token = "0x6002212")]
	private void AddClass(string c) { }

	[Address(RVA = "0x107C8D0", Offset = "0x107C8D0", Length = "0x94")]
	[Token(Token = "0x6002213")]
	private void AddClasses(String[] classes) { }

	[Address(RVA = "0x107C964", Offset = "0x107C964", Length = "0xB4")]
	[Token(Token = "0x6002214")]
	private void AddName(string id) { }

	[Address(RVA = "0x107CA18", Offset = "0x107CA18", Length = "0xC4")]
	[Token(Token = "0x6002217")]
	private void AddPseudoStatesRuleIfNecessasy() { }

	[Address(RVA = "0xEEF894", Offset = "0xEEF894", Length = "0x98")]
	[Token(Token = "0x6002216")]
	private UQueryBuilder<T2> AddRelationship(StyleSelectorRelationship relationship) { }

	[Address(RVA = "0xEEF92C", Offset = "0xEEF92C", Length = "0x164")]
	[Token(Token = "0x6002215")]
	private void AddType() { }

	[Address(RVA = "0x107CECC", Offset = "0x107CECC", Length = "0x138")]
	[Token(Token = "0x600221B")]
	public UQueryState<T> Build() { }

	[Address(RVA = "0x107C63C", Offset = "0x107C63C", Length = "0x58")]
	[Token(Token = "0x600220D")]
	public UQueryBuilder<T> Class(string classname) { }

	[Address(RVA = "0x107CC9C", Offset = "0x107CC9C", Length = "0x8C")]
	[Token(Token = "0x6002219")]
	private bool CurrentSelectorEmpty() { }

	[Address(RVA = "0x107D15C", Offset = "0x107D15C", Length = "0x210")]
	[Token(Token = "0x600221E")]
	public override bool Equals(UQueryBuilder<T> other) { }

	[Address(RVA = "0x107D36C", Offset = "0x107D36C", Length = "0x104")]
	[Token(Token = "0x600221F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x107CD28", Offset = "0x107CD28", Length = "0x1A4")]
	[Token(Token = "0x600221A")]
	private void FinishCurrentSelector() { }

	[Address(RVA = "0x107CADC", Offset = "0x107CADC", Length = "0x1C0")]
	[Token(Token = "0x6002218")]
	private void FinishSelector() { }

	[Address(RVA = "0x107D0AC", Offset = "0x107D0AC", Length = "0xB0")]
	[Token(Token = "0x600221D")]
	public void ForEach(Action<T> funcCall) { }

	[Address(RVA = "0x107C530", Offset = "0x107C530", Length = "0x78")]
	[Token(Token = "0x600220B")]
	private List<StyleSelectorPart> get_parts() { }

	[Address(RVA = "0x107C4B8", Offset = "0x107C4B8", Length = "0x78")]
	[Token(Token = "0x600220A")]
	private List<StyleSelector> get_styleSelectors() { }

	[Address(RVA = "0x107D470", Offset = "0x107D470", Length = "0x210")]
	[Token(Token = "0x6002220")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x107C694", Offset = "0x107C694", Length = "0x58")]
	[Token(Token = "0x600220E")]
	public UQueryBuilder<T> Name(string id) { }

	[Address(RVA = "0xEEFB6C", Offset = "0xEEFB6C", Length = "0xDC")]
	[Token(Token = "0x6002210")]
	public UQueryBuilder<T2> OfType(string name = null, string className = null) { }

	[Address(RVA = "0xEEFA90", Offset = "0xEEFA90", Length = "0xDC")]
	[Token(Token = "0x600220F")]
	public UQueryBuilder<T2> OfType(string name = null, String[] classes) { }

	[Address(RVA = "0x107C6EC", Offset = "0x107C6EC", Length = "0x130")]
	[Token(Token = "0x6002211")]
	internal UQueryBuilder<T> SingleBaseType() { }

	[Address(RVA = "0x107D004", Offset = "0x107D004", Length = "0xA8")]
	[Token(Token = "0x600221C")]
	public List<T> ToList() { }

}

