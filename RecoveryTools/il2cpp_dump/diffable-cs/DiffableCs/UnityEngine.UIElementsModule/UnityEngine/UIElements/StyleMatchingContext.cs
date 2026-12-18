namespace UnityEngine.UIElements;

[Token(Token = "0x2000501")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleMatchingContext
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400106F")]
	private List<StyleSheet> m_StyleSheetStack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001070")]
	public StyleVariableContext variableContext; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001071")]
	public VisualElement currentElement; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001072")]
	public Action<VisualElement, MatchResultInfo> processResult; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001073")]
	public AncestorFilter ancestorFilter; //Field offset: 0x30

	[Token(Token = "0x1700096A")]
	public int styleSheetCount
	{
		[Address(RVA = "0x1BC02E4", Offset = "0x1BC02E4", Length = "0x48")]
		[Token(Token = "0x6002400")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1BC032C", Offset = "0x1BC032C", Length = "0xF0")]
	[Token(Token = "0x6002401")]
	public StyleMatchingContext(Action<VisualElement, MatchResultInfo> processResult) { }

	[Address(RVA = "0x1BC041C", Offset = "0x1BC041C", Length = "0xA8")]
	[Token(Token = "0x6002402")]
	public void AddStyleSheet(StyleSheet sheet) { }

	[Address(RVA = "0x1BC02E4", Offset = "0x1BC02E4", Length = "0x48")]
	[Token(Token = "0x6002400")]
	public int get_styleSheetCount() { }

	[Address(RVA = "0x1BC052C", Offset = "0x1BC052C", Length = "0x6C")]
	[Token(Token = "0x6002404")]
	public StyleSheet GetStyleSheetAt(int index) { }

	[Address(RVA = "0x1BC04C4", Offset = "0x1BC04C4", Length = "0x68")]
	[Token(Token = "0x6002403")]
	public void RemoveStyleSheetRange(int index, int count) { }

}

