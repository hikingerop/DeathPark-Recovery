namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x2000482")]
public static class UQueryExtensions
{
	[Token(Token = "0x4000F19")]
	private static UQueryState<VisualElement> SingleElementEmptyQuery; //Field offset: 0x0
	[Token(Token = "0x4000F1A")]
	private static UQueryState<VisualElement> SingleElementNameQuery; //Field offset: 0x10
	[Token(Token = "0x4000F1B")]
	private static UQueryState<VisualElement> SingleElementClassQuery; //Field offset: 0x20
	[Token(Token = "0x4000F1C")]
	private static UQueryState<VisualElement> SingleElementNameAndClassQuery; //Field offset: 0x30
	[Token(Token = "0x4000F1D")]
	private static UQueryState<VisualElement> SingleElementTypeQuery; //Field offset: 0x40
	[Token(Token = "0x4000F1E")]
	private static UQueryState<VisualElement> SingleElementTypeAndNameQuery; //Field offset: 0x50
	[Token(Token = "0x4000F1F")]
	private static UQueryState<VisualElement> SingleElementTypeAndClassQuery; //Field offset: 0x60
	[Token(Token = "0x4000F20")]
	private static UQueryState<VisualElement> SingleElementTypeAndNameAndClassQuery; //Field offset: 0x70

	[Address(RVA = "0x1BAAE18", Offset = "0x1BAAE18", Length = "0x4CC")]
	[Token(Token = "0x6002226")]
	private static UQueryExtensions() { }

	[Address(RVA = "0x1BAA8BC", Offset = "0x1BAA8BC", Length = "0x128")]
	[Extension]
	[Token(Token = "0x6002221")]
	public static VisualElement Q(VisualElement e, string name = null, String[] classes) { }

	[Address(RVA = "0xF5C5BC", Offset = "0xF5C5BC", Length = "0x828")]
	[Extension]
	[Token(Token = "0x6002222")]
	public static T Q(VisualElement e, string name = null, string className = null) { }

	[Address(RVA = "0x1BAA9E4", Offset = "0x1BAA9E4", Length = "0x434")]
	[Extension]
	[Token(Token = "0x6002223")]
	public static VisualElement Q(VisualElement e, string name = null, string className = null) { }

	[Address(RVA = "0xF5CDE4", Offset = "0xF5CDE4", Length = "0x108")]
	[Extension]
	[Token(Token = "0x6002224")]
	public static UQueryBuilder<T> Query(VisualElement e, string name = null, String[] classes) { }

	[Address(RVA = "0xF5CEEC", Offset = "0xF5CEEC", Length = "0x108")]
	[Extension]
	[Token(Token = "0x6002225")]
	public static UQueryBuilder<T> Query(VisualElement e, string name = null, string className = null) { }

}

